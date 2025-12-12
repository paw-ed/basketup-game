using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ScoreZone2D : MonoBehaviour
{
    public GameManager game;           // Inspector'dan Canvas(GameManager) ata
    public bool requireDownward = true;

    void Reset()
    {
        var bc = GetComponent<BoxCollider2D>();
        bc.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;

        var rb = other.attachedRigidbody;
        if (requireDownward && rb != null && rb.linearVelocity.y >= 0f) return; // alttan giri�leri sayma

        if (game) game.AddScore(1);
        if (game) game.OnBallScored();
    }
}
