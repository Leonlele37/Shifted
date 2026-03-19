using UnityEngine;

public class MoveablePlatform : MonoBehaviour
{
    public Transform pointA; // Reference to the starting point
    public Transform pointB; // Reference to the ending point
    public float speed = 2f; // Speed at which the platform moves

    private Vector3 target; // Current target position

    void Start()
    {
        target = pointB.position; // Start moving towards point B
    }

    void Update()
    {
        // Move the platform towards the current target
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        // If the platform reaches the current target, switch to the other target
        if (transform.position == target)
        {
            target = (target == pointA.position) ? pointB.position : pointA.position;
        }
    }
}