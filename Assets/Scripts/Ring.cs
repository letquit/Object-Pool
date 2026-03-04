using UnityEngine;

public class Ring : MonoBehaviour
{
    public float speed = 1f;
    public Vector2 pointA, pointB;

    void Update()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);
        transform.position = Vector3.Lerp(pointA, pointB, t);
    }
}