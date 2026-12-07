
using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    public float CenterX { get; private set; }

    public void Tick(float towerCenterX, float width, float speed, float phase)
    {
        float amplitude = 1.2f + 0.6f * width;
        float travel = Mathf.PingPong(phase * speed, 2f * amplitude);
        float x = towerCenterX - amplitude + travel;

        transform.position = new Vector3(x, transform.position.y, 0f);
        CenterX = x;
    }
}
