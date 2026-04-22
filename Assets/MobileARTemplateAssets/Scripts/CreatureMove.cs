using UnityEngine;

public class CreatureMove : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 0.2f;
    public float stoppingDistance = 0.05f;
    public float moveInterval = 2.5f;
    public float moveRange = 0.5f;
    public bool canMove = true;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private float timer = 0f;

    void Update()
    {
        if(!canMove)return;
        // Timer to trigger new movement
        timer += Time.deltaTime;

        if (!isMoving && timer >= moveInterval)
        {
            MoveRandomly();
            timer = 0f;
        }

        if (!isMoving) return;

        Vector3 currentPosition = transform.position;

        // Keep Y fixed (important for AR stability)
        Vector3 flatTarget = new Vector3(
            targetPosition.x,
            currentPosition.y,
            targetPosition.z
        );

        // Move smoothly
        transform.position = Vector3.MoveTowards(
            currentPosition,
            flatTarget,
            speed * Time.deltaTime
        );

        float distance = Vector3.Distance(transform.position, flatTarget);

        if (distance < stoppingDistance)
        {
            transform.position = flatTarget;
            isMoving = false;
        }
    }

    void MoveRandomly()
    {
        Vector3 randomOffset = new Vector3(
            Random.Range(-moveRange, moveRange),
            0,
            Random.Range(-moveRange, moveRange)
        );

        targetPosition = transform.position + randomOffset;
        isMoving = true;
    }

    // Public function if you want external control later
    public void MoveTo(Vector3 target)
    {
        targetPosition = target;
        isMoving = true;
    }

    public bool IsMoving()
    {
        return isMoving;
    }
}