using UnityEngine;

public class BallIdleFix : MonoBehaviour
{
    public Transform spawnPoint;   // BallSpawn
    Rigidbody2D rb;
    bool armed;                    // ilk tıklamaya kadar kilitli

    void Awake() { rb = GetComponent<Rigidbody2D>(); }
    void OnEnable() { armed = false; Snap(); }

    void Update()
    {
        if (!armed) Snap();        // her frame yerine sabitle
    }

    void Snap()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 0f;
        rb.MovePosition(spawnPoint.position);
    }

    void OnMouseDown()  // ilk dokunuşta serbest bırak
    {
        armed = true;
        rb.gravityScale = 1f;
        rb.WakeUp();
    }
}
