
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private BlockSpawner blockSpawner;
    [SerializeField] private float followOffset = 2.5f;
    [SerializeField] private float smoothTime = 0.25f;

    private float startY;
    private float velocity;

    private void Start()
    {
        startY = transform.position.y;
    }

    private void LateUpdate()
    {
        if (blockSpawner == null)
            return;

        float targetY = Mathf.Max(
            startY,
            blockSpawner.TowerTopY - followOffset
        );

        Vector3 position = transform.position;

        position.y = Mathf.SmoothDamp(
            position.y,
            targetY,
            ref velocity,
            smoothTime
        );

        transform.position = position;
    }
}

