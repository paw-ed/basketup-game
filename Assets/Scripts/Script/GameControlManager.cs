using System.Collections; // TextMeshPro kullanmak için bu satýr gerekli
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControlManager : MonoBehaviour
{

    public static GameControlManager Instance { get; private set; }

    [Header("UI Referanslarý")]
    public TextMeshProUGUI hedefYazi;
    public TextMeshProUGUI zamanYazi;
    public TMP_Text scoreText;
    public Animator scoreAnimator;
    private Color defaultColor;

    public AudioSource audioSource;
    public ParticleSystem particles;

    public GameObject GameOverScreen;
    public GameObject WinScreen;

    [Header("Oyun Ayarlarý")]
    public int baslangicHedef = 15;
    public float baslangicZaman = 75f; // Saniye cinsinden

    [Header("Durum")]
    private int mevcutHedef;
    private float kalanZaman;
    private bool oyunBasladi = false;
    public int _score=0;
    public float KalanZaman
    {
        get { return kalanZaman; }
    }
   
    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        // Deðerleri sýfýrla
        mevcutHedef = baslangicHedef;
        kalanZaman = baslangicZaman;
        oyunBasladi = true;
        defaultColor = scoreText.color;
        // Oyunu duraklatma varsa (örn: yeniden baþla) diye zamaný baþlat
        Time.timeScale = 1f;

        GuncelleUI();
    }

    // Script aktif olduðunda (oyun baþladýðýnda) çalýþýr
    void OnEnable()
    {
        // TopFirlatma script'indeki event'lere abone ol
        // Yani: "OnScore olursa, benim HandleScore fonksiyonumu çalýþtýr."
        TopFirlat.OnScore += HandleScore;
       
    }

    // Script pasif olduðunda (örn: sahne deðiþti) çalýþýr
    void OnDisable()
    {
        // Hafýza sýzýntýsý olmasýn diye abonelikleri iptal et
        TopFirlat.OnScore -= HandleScore;
        
    }

    // TopFirlatma'dan "OnScore" haberi gelince bu çalýþýr
    void HandleScore()
    {
        OnBallScored();

        _score++;

        StartCoroutine(ScoreFlash());
        mevcutHedef--;
        if (mevcutHedef < 0)
        {
            mevcutHedef = 0;
        }

        if (mevcutHedef == 0)
        {
            OyunBitti(true); // Kazandý
        }

        GuncelleUI();
    }

    public void OnBallScored()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
        if (particles != null)
        {
            particles.Play();
        }
    }
    IEnumerator ScoreFlash()
    {

        if (scoreAnimator) scoreAnimator.Play("scoreAnim", -1, 0f);

        scoreText.color = Color.red;

        yield return new WaitForSecondsRealtime(1f);

        scoreText.color = defaultColor;

        scoreText.text = $"Skor: {_score}";
    }
    // Her kare çalýþýr
    void Update()
    {
        if (!oyunBasladi) return;

        if (kalanZaman > 0)
        {
            kalanZaman -= Time.deltaTime; // Zamaný azalt
            if (kalanZaman <= 0)
            {
                kalanZaman = 0;
                OyunBitti(false); // Kaybetti (zaman bitti)
            }
            GuncelleUI();
        }
    }

    // UI üzerindeki yazýlarý günceller
    void GuncelleUI()
    {
        // Hedef yazýsýný güncelle
        hedefYazi.text =  mevcutHedef.ToString();

        // Zaman yazýsýný formatla (örn: 1:00 yerine 60 saniyeyi 01:00 yap)
        int dakikalar = Mathf.FloorToInt(kalanZaman / 60);
        int saniyeler = Mathf.FloorToInt(kalanZaman % 60);
        zamanYazi.text = string.Format("{0:00}:{1:00}", dakikalar, saniyeler);
    }
    public void OzelTuruBaslat()
    {
        Debug.Log("Özel tur baþlatýlýyor! Süre: 75 saniye");
        GameOverScreen.SetActive(false);
        WinScreen.SetActive(false);
        // 1. Süreyi 75 saniye yap
        kalanZaman = 75f;

        // 2. Hedefi baþlangýçtaki (Inspector'da ayarlý) deðere döndür
        mevcutHedef = baslangicHedef;

        // 3. Skoru sýfýrla
        _score = 0;

        // 4. Oyunun (tekrar) baþladýðýndan emin ol
        oyunBasladi = true;
        Time.timeScale = 1f; // OyunBitti() ile durduysa tekrar baþlat

        // 5. Tüm UI'yý (hedef, zaman ve skor) yeni deðerlerle güncelle
        GuncelleUI();

        // 6. Skor yazýsýnýn rengini (flash'ta kaldýysa) normale döndür
        scoreText.color = defaultColor;
        scoreText.text = $"Skor: {_score}";
    }

    public void RewardedReklamBasla()
    {
        AdManager.Instance.ShowRewardedAd(OzelTuruBaslat);
        
    }
    // Oyunu bitirir
    void OyunBitti(bool kazandi)
    {
        oyunBasladi = false;
        Time.timeScale = 0f; // Oyunu dondur

        if (kazandi)
        {
            Debug.Log("KAZANDIN!");
            // Burada "Kazandýn" panelini gösterebilirsin
            WinScreen.SetActive(true);
        }
        else
        {
            Debug.Log("KAYBETTÝN! Zaman doldu.");
            // Burada "Kaybettin" panelini gösterebilirsin
            GameOverScreen.SetActive(true);
        }
    }

    public void LoadAnaMenu()
    {
        SceneManager.LoadScene("AnaMenu");
    }
}