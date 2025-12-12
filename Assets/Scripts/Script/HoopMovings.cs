using System.Collections;
using System.Collections.Generic; // List kullanmak için bu gerekli
using UnityEngine;

public class HoopMovings : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]

    // YENÝ: Inspector'da doldurulacak Vector2 (X, Y) pozisyonlarýnýn listesi
    public List<Vector2> hareketNoktalari = new List<Vector2>();

    public float hareketHizi = 5f;        // Pota'nýn hedefe kayma hýzý
    public float beklemeSuresi = 9f;     // Hedefe vardýktan sonraki bekleme süresi

    private Vector3 hedefPozisyon;         // Pota'nýn gitmekte olduðu yer (Vector3 olarak)
    private bool hareketBasladi = false;   // Ýlk 15 saniye geçti mi?
    private float baslangicZ;              // Pota'nýn Z eksenini sabit tutmak için
    private int guncelHedefIndex = 0;      // Potanýn þu an hangi hedefte/hedefe gittiðini bilmek için

    void Start()
    {
        // Pota'nýn Z pozisyonunu kaydet, X ve Y'yi listeden alacaðýz
        baslangicZ = transform.position.z;

        // YENÝ BAÞLANGIÇ:
        // Liste boþ deðilse, potayý listenin ilk elemanýna ayarla
        if (hareketNoktalari != null && hareketNoktalari.Count > 0)
        {
            guncelHedefIndex = 0; // Ýlk hedef, listenin ilk elemaný

            // Vector2'yi Vector3'e dönüþtürürken Z eksenini koru
            Vector2 ilkPoz = hareketNoktalari[guncelHedefIndex];
            hedefPozisyon = new Vector3(ilkPoz.x, ilkPoz.y, baslangicZ);

            transform.position = hedefPozisyon;
        }
        else
        {
            // Listede eleman yoksa hata ver ve baþlama
            Debug.LogError("HoopMovings: 'hareketNoktalari' listesi boþ! Lütfen Inspector'dan pozisyon ekleyin.");
            hedefPozisyon = transform.position; // Olduðu yerde kalsýn
        }
    }

    void Update()
    {
        // 1. HAREKETÝ TETÝKLEME KONTROLÜ
        if (!hareketBasladi && GameControlManager.Instance != null)
        {
            if (GameControlManager.Instance.KalanZaman <= 60f) // 15 sn geçtiyse
            {
                hareketBasladi = true;

                // Güvenlik kontrolü: Sadece listede 1'den fazla nokta varsa hareket et
                if (hareketNoktalari.Count > 1)
                {
                    StartCoroutine(HareketDongusu());
                }
            }
        }

        // 2. YUMUÞAK HAREKET (LERP)
        // Hedef pozisyona Vector3.Lerp kullanarak yumuþak geçiþ yap
        transform.position = Vector3.Lerp(transform.position, hedefPozisyon, Time.deltaTime * hareketHizi);
    }

    // Coroutine: Rastgele noktalara hareket etme
    IEnumerator HareketDongusu()
    {
        while (true)
        {
            // --- 1. HEDEFE VARMAYI BEKLE ---
            // Vector3.Distance kullanarak hedefe yakýnlaþmayý bekle
            yield return new WaitUntil(() => Vector3.Distance(transform.position, hedefPozisyon) < 0.1f);

            // --- 2. HEDEFTE BEKLE ---
            Debug.Log(beklemeSuresi + " saniye bekleniyor...");
            yield return new WaitForSeconds(beklemeSuresi);

            // --- 3. YENÝ BÝR HEDEF SEÇ ---
            int yeniHedefIndex = guncelHedefIndex;

            // Ayný indeksi tekrar seçmemek için döngü kullan
            while (yeniHedefIndex == guncelHedefIndex)
            {
                yeniHedefIndex = Random.Range(0, hareketNoktalari.Count);
            }

            guncelHedefIndex = yeniHedefIndex; // Yeni hedefimizi kaydet

            // Listeden yeni Vector2 hedefini al
            Vector2 yeniHedefVektor = hareketNoktalari[guncelHedefIndex];

            // Yeni hedef pozisyonunu (Vector3) ayarla, Z'yi koru
            hedefPozisyon = new Vector3(yeniHedefVektor.x, yeniHedefVektor.y, baslangicZ);
        }
    }
}