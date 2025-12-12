using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class DragShoot2D : MonoBehaviour
{
    [Header("Shoot Settings")]
    public float forceMultiplier = 10f;   // How strong the shot is
    public float maxForce = 20f;          // Cap the shot power
    public float minDragDistance = 0.1f;  // Ignore tiny drags

    [Header("Visuals")]
    public LineRenderer lineRenderer;     // Assign a LineRenderer in Inspector
    public Color lineColor = Color.green;

    private Rigidbody2D rb;
    private Camera cam;
    private bool dragging = false;
    private Vector2 dragStart;
    private float savedGravity;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;

        // smoother physics
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        if (lineRenderer == null)
        {
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            lineRenderer.positionCount = 2;
            lineRenderer.startWidth = 0.05f;
            lineRenderer.endWidth = 0.05f;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startColor = lineColor;
            lineRenderer.endColor = lineColor;
            lineRenderer.enabled = false;
        }
    }

    void OnMouseDown()
    {
        Debug.Log("OnMouseDown fired");

        Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        if (Vector2.Distance(mouseWorld, rb.position) <= 1.2f)
        {
            dragging = true;
            dragStart = rb.position;
            savedGravity = rb.gravityScale;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            lineRenderer.enabled = true;
        }
    }

    void OnMouseDrag()
    {
        if (!dragging) return;
        Debug.Log("OnMouseDrag fired");

        Vector2 mouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
        rb.MovePosition(mouseWorld);

        // Update line
        lineRenderer.SetPosition(0, dragStart);
        lineRenderer.SetPosition(1, rb.position);
    }

    void OnMouseUp()
    {
        if (!dragging) return;
        Debug.Log("OnMouseUp fired");

        dragging = false;
        lineRenderer.enabled = false;

        Vector2 dragEnd = rb.position;
        Vector2 pull = dragStart - dragEnd;

        rb.gravityScale = savedGravity;

        if (pull.magnitude < minDragDistance) return;

        Vector2 shotForce = pull * forceMultiplier;
        if (shotForce.magnitude > maxForce)
            shotForce = shotForce.normalized * maxForce;

        rb.AddForce(shotForce, ForceMode2D.Impulse);
    }
}
