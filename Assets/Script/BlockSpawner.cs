
using System.Collections;
using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    [Header("Building Reference")]
    [SerializeField] private MovingBlock movingBlock;
    [SerializeField] private Transform towerBaseBlock;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private GameObject trimPiecePrefab;
    [SerializeField] private ScoreService scoreService;

    [Header("Movement Settings")]
    [SerializeField] private float towerCenterX = 0f;

    private const float SLIDE_SPEED_START = 1.8f;
    private const float SLIDE_SPEED_GAIN = 0.05f;
    private const float SLIDE_SPEED_MAX = 5f;

    private int blocksPlaced = 0;

    private float phase;
    private float currentWidth;

    private bool isDropping;
    private bool gameEnded;

    public bool IsGameEnded => gameEnded;

    public int CurrentScore
    {
        get
        {
            if (scoreService == null)
                return 0;

            return scoreService.CurrentScore;
        }
    }

    public float TowerTopY
    {
        get
        {
            if (towerBaseBlock == null)
                return 0f;

            return towerBaseBlock
                .GetComponent<SpriteRenderer>()
                .bounds.max.y;
        }
    }

    private void Start()
    {
        if (movingBlock == null ||
            towerBaseBlock == null ||
            blockPrefab == null ||
            trimPiecePrefab == null)
        {
            Debug.LogError("Referensi BlockSpawner belum lengkap!");
            enabled = false;
            return;
        }

        currentWidth = towerBaseBlock
            .GetComponent<SpriteRenderer>()
            .bounds.size.x;

        SetBlockWidth(movingBlock.transform, currentWidth);
    }

    private void Update()
    {
        if (isDropping || gameEnded)
            return;

        phase += Time.deltaTime;

        float currentSpeed = Mathf.Min(
            SLIDE_SPEED_START + SLIDE_SPEED_GAIN * blocksPlaced,
            SLIDE_SPEED_MAX
        );

        movingBlock.Tick(
            towerCenterX,
            currentWidth,
            currentSpeed,
            phase
        );
    }

    public void Drop()
    {
        if (isDropping || gameEnded)
            return;

        // Sound ketika pemain menjatuhkan balok
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayBlockDrop();
        }

        StartCoroutine(DropAnimation());
    }

    private IEnumerator DropAnimation()
    {
        isDropping = true;

        SpriteRenderer baseRenderer =
            towerBaseBlock.GetComponent<SpriteRenderer>();

        SpriteRenderer movingRenderer =
            movingBlock.GetComponent<SpriteRenderer>();

        float baseWidth = baseRenderer.bounds.size.x;
        float moveWidth = movingRenderer.bounds.size.x;
        float moveCenterX = movingBlock.transform.position.x;

        PlacementResult result = PlacementResolver.Resolve(
            towerBaseBlock.position.x,
            baseWidth,
            moveCenterX,
            moveWidth,
            PlacementResolver.PERFECT_TOLERANCE,
            PlacementResolver.PERFECT_GROW
        );

        if (!result.Success)
        {
            gameEnded = true;
            Debug.Log("GAME OVER! Balok tidak bertumpuk.");
            yield break;
        }

        int gainedScore = scoreService.AddScore(result.Perfect);

    // Sound ketika mendapatkan Perfect Stack
    if (result.Perfect && AudioManager.Instance != null)
    {
        AudioManager.Instance.PlayStreak();
    }

        float targetY =
            baseRenderer.bounds.max.y +
            movingRenderer.bounds.extents.y;

        Vector3 startPosition = movingBlock.transform.position;

        Vector3 targetPosition = new Vector3(
            result.NewCenterX,
            targetY,
            0f
        );

        float duration = 0.35f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            movingBlock.transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                elapsed / duration
            );

            yield return null;
        }

        movingBlock.transform.position = targetPosition;
        if (AudioManager.Instance != null)
    {
        AudioManager.Instance.PlayBlockLand();
    }

        SpawnTrimPieces(
            result,
            moveCenterX,
            moveWidth,
            targetY,
            towerBaseBlock.position.x,
            baseWidth
        );

        SetBlockWidth(movingBlock.transform, result.NewWidth);

        towerBaseBlock = movingBlock.transform;
        towerCenterX = result.NewCenterX;
        currentWidth = result.NewWidth;

        blocksPlaced++;

        SpawnNextBlock();

        isDropping = false;

        Debug.Log("Balok berhasil ditumpuk!");
    }

    private void SpawnTrimPieces(
        PlacementResult result,
        float moveCenterX,
        float moveWidth,
        float y,
        float baseCenterX,
        float baseWidth)
    {
        if (trimPiecePrefab == null)
        {
            Debug.LogError("Trim Piece Prefab belum diisi!");
            return;
        }

        float movingLeft =
            moveCenterX - moveWidth * 0.5f;

        float baseRight =
            baseCenterX + baseWidth * 0.5f;

        // Potongan sebelah kiri
        if (result.TrimLeft > 0.001f)
        {
            float leftCenter =
                movingLeft + result.TrimLeft * 0.5f;

            CreateTrimPiece(
                result.TrimLeft,
                leftCenter,
                y,
                -1f
            );
        }

        // Potongan sebelah kanan
        if (result.TrimRight > 0.001f)
        {
            float rightCenter =
                baseRight + result.TrimRight * 0.5f;

            CreateTrimPiece(
                result.TrimRight,
                rightCenter,
                y,
                1f
            );
        }
    }

    private void CreateTrimPiece(
        float width,
        float centerX,
        float y,
        float direction)
    {
        GameObject piece = Instantiate(
            trimPiecePrefab,
            new Vector3(centerX, y, 0f),
            Quaternion.identity
        );

        SpriteRenderer renderer =
            piece.GetComponent<SpriteRenderer>();

        float originalWidth = renderer.bounds.size.x;

        Vector3 scale = piece.transform.localScale;
        scale.x *= width / originalWidth;
        piece.transform.localScale = scale;

        TrimPiece trim = piece.GetComponent<TrimPiece>();
        trim.Initialize(direction);
    }

    private void SpawnNextBlock()
    {
        SpriteRenderer topRenderer =
            towerBaseBlock.GetComponent<SpriteRenderer>();

        float spawnY =
            topRenderer.bounds.max.y + 3f;

        Vector3 spawnPosition = new Vector3(
            towerCenterX,
            spawnY,
            0f
        );

        GameObject newBlock = Instantiate(
            blockPrefab,
            spawnPosition,
            Quaternion.identity
        );

        movingBlock = newBlock.GetComponent<MovingBlock>();

        SetBlockWidth(newBlock.transform, currentWidth);
    }

    private void SetBlockWidth(
        Transform block,
        float targetWidth)
    {
        SpriteRenderer renderer =
            block.GetComponent<SpriteRenderer>();

        float currentVisualWidth = renderer.bounds.size.x;

        Vector3 scale = block.localScale;
        scale.x *= targetWidth / currentVisualWidth;

        block.localScale = scale;
    }
}
