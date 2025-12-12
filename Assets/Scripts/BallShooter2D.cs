using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class BallShooter2D : MonoBehaviour
{
    [Header("Movement Area")]
    public BoxCollider2D moveArea;       // The area hoop can move inside
    public float moveSpeed = 2.5f;       // Speed of movement
    public float waitMin = 2f;           // Min wait at target
    public float waitMax = 4f;           // Max wait at target

    [Header("Scoring")]
    public string ballTag = "Ball";      // Tag of the ball
    public int scoreValue = 1;

    private Vector3 targetPos;
    private bool waiting = false;

    void Start()
    {
        if (!moveArea)
            Debug.LogError("Assign a Move Area BoxCollider2D!");
        PickNewTarget();
    }

    void Update()
    {
        if (waiting) return;

        // Move towards target
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        // Reached target
        if (Vector3.Distance(transform.position, targetPos) < 0.01f)
        {
            waiting = true;
            float waitTime = Random.Range(waitMin, waitMax);
            Invoke(nameof(PickNewTarget), waitTime);
        }
    }

    void PickNewTarget()
    {
        if (!moveArea) return;
        Bounds b = moveArea.bounds;

        float x = Random.Range(b.min.x, b.max.x);
        float y = Random.Range(b.min.y, b.max.y);
        targetPos = new Vector3(x, y, transform.position.z);
        waiting = false;
    }

    // void OnTriggerEnter2D(Collider2D other)
    // {
    //     if (other.CompareTag(ballTag))
    //     {
    //         Debug.Log("Score! +" + scoreValue);
    //         // Here you can call a GameManager to increment score
    //     }
    // }
}

