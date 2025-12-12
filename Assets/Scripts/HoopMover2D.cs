using UnityEngine;

public class HoopMover2D : MonoBehaviour
{
    [Header("Movement Area")]
    public BoxCollider2D moveArea;
    public float moveSpeed = 2.5f;
    public float waitMin = 2f;
    public float waitMax = 4f;

    [Header("Scoring & Ball")]
    public string ballTag = "Ball";
    public string groundLayerName = "Ground"; // Layer name for ground
    public int scoreValue = 1;

    public bool startMovingAfterShot = true;
    private bool canMove = false;

    private Vector3 targetPos;
    private bool waiting = false;

    private Rigidbody2D scoredBallRb;
    private bool ballScored = false;

    void Start()
    {
        if (!moveArea)
            Debug.LogError("Assign a Move Area BoxCollider2D!");
        PickNewTarget();
        canMove = !startMovingAfterShot;
    }

    void Update()
    {
        // Wait for the scored ball to hit the ground
        if (ballScored)
        {
            if (scoredBallRb == null) return;

            // Check collision with ground using layer
            if (IsTouchingLayer(scoredBallRb, LayerMask.NameToLayer(groundLayerName)))
            {
                ballScored = false;
                scoredBallRb = null;
                canMove = true;
            }
            else
            {
                return; // Hoop still paused
            }
        }

        if (!canMove || waiting) return;

        // Move hoop
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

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

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(ballTag))
        {
            canMove = false;
            ballScored = true;
            scoredBallRb = collision.attachedRigidbody;
        }
    }

    // Helper: Check if Rigidbody2D is touching ground layer
    bool IsTouchingLayer(Rigidbody2D rb, int layer)
    {
        if (!rb) return false;
        Collider2D col = rb.GetComponent<Collider2D>();
        if (!col) return false;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(1 << layer);
        return col.IsTouching(filter);
    }

    public void EnableMovement() => canMove = true;
}
