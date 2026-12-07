
using UnityEngine;

public class BackgroundFollowCamera : MonoBehaviour
{
    private Transform mainCamera;

    private void Start()
    {
        mainCamera = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
            return;

        transform.position = new Vector3(
            mainCamera.position.x,
            mainCamera.position.y,
            transform.position.z
        );
    }
}
