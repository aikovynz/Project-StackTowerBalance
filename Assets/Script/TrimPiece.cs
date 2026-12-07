
using UnityEngine;

public class TrimPiece : MonoBehaviour
{
    [SerializeField] private float gravity = -22f;
    [SerializeField] private float spinSpeed = 120f;
    [SerializeField] private float lifeTime = 1.4f;

    private float verticalSpeed;

    private void Update()
    {
        verticalSpeed += gravity * Time.deltaTime;

        transform.position += Vector3.up *
            (verticalSpeed * Time.deltaTime);

        transform.Rotate(
            0f,
            0f,
            spinSpeed * Time.deltaTime
        );
    }

    public void Initialize(float direction)
    {
        spinSpeed *= direction;
        Destroy(gameObject, lifeTime);
    }
}

