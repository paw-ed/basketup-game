using UnityEngine;

public class NetController : MonoBehaviour
{
    [Header("Bones & Colliders")]
    public Transform topBone;               // Anchored to hoop
    public Rigidbody2D[] bottomBones;       // The 2 bones at bottom

    [Header("Jiggle Settings")]
    public float jiggleForce = 5f;          // impulse applied when ball hits
    public float returnSpeed = 5f;          // speed to return to rest
    public float maxDisplacement = 0.5f;    // max vertical stretch from rest

    private Vector3[] restPositions;

    void Start()
    {
        // Save rest positions relative to world
        restPositions = new Vector3[bottomBones.Length];
        for (int i = 0; i < bottomBones.Length; i++)
        {
            restPositions[i] = bottomBones[i].position;
        }
    }

    void FixedUpdate()
    {
        for (int i = 0; i < bottomBones.Length; i++)
        {
            Rigidbody2D bone = bottomBones[i];

            // Clamp vertical position
            float targetY = Mathf.Clamp(bone.position.y,
                restPositions[i].y - maxDisplacement,
                restPositions[i].y + maxDisplacement);

            Vector2 targetPos = new Vector2(bone.position.x, targetY);

            // Smoothly move back to rest
            bone.MovePosition(Vector2.Lerp(bone.position, targetPos, returnSpeed * Time.fixedDeltaTime));

            // Optionally damp rotation to avoid twisting
            bone.MoveRotation(Mathf.LerpAngle(bone.rotation, 0f, returnSpeed * Time.fixedDeltaTime));
        }
    }

    // Jiggle the net when ball hits
    public void Jiggle(float intensity = 1f)
    {
        foreach (Rigidbody2D bone in bottomBones)
        {
            // Apply vertical impulse; zero horizontal to avoid sideways stretching
            bone.linearVelocity = new Vector2(0f, jiggleForce * intensity);
        }
    }

    public void ResetNet()
    {
        for (int i = 0; i < bottomBones.Length; i++)
        {
            Rigidbody2D bone = bottomBones[i];
            bone.linearVelocity = Vector2.zero;
            bone.angularVelocity = 0f;
            bone.position = restPositions[i];
            bone.rotation = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            Jiggle(1f);
        }
    }
}
