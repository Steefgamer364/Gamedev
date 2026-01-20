using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 moveOffset = new Vector3(0, 0, 5f);
    public float speed = 2f;

    private Vector3 startPosition;
    private Vector3 targetPosition;

    void Start()
    {
        startPosition = transform.position;
        targetPosition = startPosition + moveOffset;
    }

    void Update()
    {
        // PingPong value goes 0 → 1 → 0 smoothly
        float t = Mathf.PingPong(Time.time * speed, 1f);

        // Smoothly move between start and target
        transform.position = Vector3.Lerp(startPosition, targetPosition, t);
    }
}
