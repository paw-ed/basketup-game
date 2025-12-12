using System;
using UnityEngine;

public class TopFirlat : MonoBehaviour
{
    // Bu event'ler, topun durumunu GameManager'a bildirmesini sağlar
    public static event Action OnScore;       // Top potadan geçtiğinde
    public static event Action OnBallThrown;  // Top fırlatıldığında
    public static event Action OnBallReady;   // Top atışa hazır olduğunda

    [Header("Referanslar")]
    public Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    private Camera cam;
    public EdgeCollider2D agColliderSol;
    public EdgeCollider2D agColliderSag;

    [Header("Atış Ayarları")]
    public float forceMultiplier = 10f;
    public float maxDragDistance = 3f;
    public float gravityValue = 2.5f;

    // ARTIK GEREK YOK: [Header("Pota Ağı Ayarı")]
    // ARTIK GEREK YOK: public float agAktivasyonYuksekligi = 2.8f;

    [Header("Sahte 3D ölçekleme")]
    public float minScale = 0.5f;
    public float maxScale = 1.0f;
    public float atisNoktasiY = -4.0f;
    public float potaNoktasiY = 3.0f;

    // Durum Değişkenleri
    private bool isThrown = false;
    private bool isDragging = false;
    private Vector3 dragStartPos;
    private Vector3 baslangicPozisyonu;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        cam = Camera.main;

        // Ağ collider'larını başlangıçta devre dışı bırak
        if (agColliderSol != null)
            agColliderSol.enabled = false;
        if (agColliderSag != null)
            agColliderSag.enabled = false;

        baslangicPozisyonu = new Vector3(transform.position.x, atisNoktasiY, 0);
        ResetBall();
    }

    void Update()
    {
        if (!isThrown)
        {
            HandleInput();
        }

        if (isThrown)
        {
            UpdateScale();
            // ARTIK GEREK YOK: CheckNetCollider();
        }
    }

    /* * BU FONKSİYON ARTIK KULLANILMIYOR, SİLEBİLİRSİNİZ.
     * LOGIC'İ ONTRIGGERENTER2D'YE TAŞIDIK.
    private void CheckNetCollider()
    {
        // ... (Bu fonksiyonun tamamı silindi) ...
    }
    */

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouseWorldPos = GetMouseWorldPosition();
            if (GetComponent<CircleCollider2D>().OverlapPoint(mouseWorldPos))
            {
                isDragging = true;
                dragStartPos = mouseWorldPos;
            }
        }

        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
            Vector3 dragEndPos = GetMouseWorldPosition();
            Vector3 forceVector = (dragEndPos - dragStartPos);
            forceVector = Vector3.ClampMagnitude(forceVector, maxDragDistance);
            Vector2 force = new Vector2(forceVector.x, forceVector.y) * forceMultiplier;

            if (force.y > 0)
            {
                Firlat(force);
            }
        }
    }

    void Firlat(Vector2 force)
    {
        isThrown = true;
        rb.gravityScale = gravityValue;
        rb.AddForce(force, ForceMode2D.Impulse);

        // GameManager'a "Top atıldı" haberini gönder
        OnBallThrown?.Invoke();
    }

    void UpdateScale()
    {
        float t = Mathf.InverseLerp(atisNoktasiY, potaNoktasiY, transform.position.y);
        t = Mathf.Clamp01(t);
        float newScale = Mathf.Lerp(maxScale, minScale, t);
        transform.localScale = new Vector3(newScale, newScale, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. ADIM: TEMEL KONTROL
        Debug.Log("Tetikleyiciye girdim! Çarptığım objenin adı: " + other.gameObject.name + ", Etiketi: " + other.tag);

        if (isThrown)
        {
            // --- YENİ LOGIC BURADA ---
            // "NetActivateTrigger" etiketli tetikleyiciye girdiysek
            if (other.CompareTag("NetActivateTrigger"))
            {
                // Sadece top aşağı doğru düşerken collider'ları aç
                // (Yukarı çıkarken girmesini istemeyiz)
                if (rb.linearVelocity.y < 0)
                {
                    if (agColliderSol != null && !agColliderSol.enabled)
                    {
                        agColliderSol.enabled = true;
                    }
                    if (agColliderSag != null && !agColliderSag.enabled)
                    {
                        agColliderSag.enabled = true;
                    }
                }
            }
            // --- YENİ LOGIC SONU ---


            if (other.CompareTag("HoopBackTrigger"))
            {
                spriteRenderer.sortingLayerName = "BallBack";
            }

            if (other.CompareTag("ScoreTrigger"))
            {
                if (rb.linearVelocity.y < 0)
                {
                    OnScore?.Invoke();
                }
            }

            // 2. ADIM: RESET KONTROLÜ
            if (other.CompareTag("ResetTrigger"))
            {
                Debug.Log("RESETLENDİ! 'ResetTrigger' etiketli objeye çarptım.");
                ResetBall();
            }
        }
        else
        {
            Debug.Log("Tetikleyiciye girdim ama 'isThrown' durumu false idi.");
        }
    }

    void ResetBall()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        rb.gravityScale = 0;

        transform.position = baslangicPozisyonu;
        transform.localScale = new Vector3(maxScale, maxScale, 1f);
        spriteRenderer.sortingLayerName = "BallFront";

        isThrown = false;
        isDragging = false;

        // AĞ COLLIDER'LARINI BURADA KAPATIYORUZ
        if (agColliderSol != null)
        {
            agColliderSol.enabled = false;
        }
        if (agColliderSag != null)
        {
            agColliderSag.enabled = false;
        }
        // GameManager'a "Top atışa hazır" haberini gönder
        OnBallReady?.Invoke();
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 pos = cam.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        return pos;
    }
}