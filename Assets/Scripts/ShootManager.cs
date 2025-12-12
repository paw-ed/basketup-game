using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class ShootManager : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Vector2 dragStart;
    private bool isDragging = false;

    [Header("Settings")]
    public float power = 10f;
    public float maxVelocity = 20f;
    public float resetYThreshold = -6f;

    [Header("References")]
    public Transform spawnPoint;
    public GameObject ballPrefab; // assign your ball prefab for respawn

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (!spawnPoint) spawnPoint = transform;
        transform.position = spawnPoint.position;
    }

    void Update()
    {
        // Reset if ball falls too low
        if (transform.position.y < resetYThreshold)
            ResetBallInstant();

        // Drag start
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (Vector2.Distance(mouseWorld, rb.position) <= 1.2f)
            {
                dragStart = mouseWorld;
                isDragging = true;
            }
        }

        // Drag release
        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            Vector2 releasePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = dragStart - releasePos;
            Vector2 velocity = direction * -power;

            // Clamp velocity
            if (velocity.magnitude > maxVelocity)
                velocity = velocity.normalized * maxVelocity;

            rb.linearVelocity = velocity; // apply velocity
            isDragging = false;
        }
    }

    public void SnapToHoop(Vector3 targetPos)
    {
        // Smooth movement to hoop
        StartCoroutine(SmoothSnap(targetPos));
    }

    private IEnumerator SmoothSnap(Vector3 targetPos)
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        float t = 0f;
        float duration = 0.3f;
        Vector3 startPos = transform.position;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        // Fade out and spawn new ball
        StartCoroutine(FadeOutAndRespawn());
    }

    private IEnumerator FadeOutAndRespawn()
    {
        float t = 0f;
        float fadeDuration = 0.5f;
        Color startColor = spriteRenderer.color;

        // Fade out
        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, Mathf.Lerp(1f, 0f, t));
            yield return null;
        }

        // Reset position and velocity
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.position = spawnPoint.position;

        // Reset color
        spriteRenderer.color = startColor;

        // Reset flags if needed
        // e.g. BottomHitHoop = false;

        // Optionally, you can play a fade-in here
    }


    private void ResetBallInstant()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.position = spawnPoint.position;
        spriteRenderer.color = Color.white;
    }
}
