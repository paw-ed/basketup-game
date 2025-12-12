using UnityEngine;
using GoogleMobileAds.Api; // Google AdMob eklentisi
using System;               // System.Action delegesi için
using System.Collections.Generic;

public class AdManager : MonoBehaviour
{
    // --- Singleton (Tekil) Deseni ---
    // Bu, script'e oyunun herhangi bir yerinden AdManager.Instance þeklinde
    // kolayca eriþilmesini saðlar.
    public static AdManager Instance;

    [Header("--- Reklam Birim ID'leri (Ad Unit IDs) ---")]
    [Tooltip("Google AdMob'dan aldýðýnýz Android ID'leri")]
    [SerializeField] private string androidBannerId;
    [SerializeField] private string androidInterstitialId;
    [SerializeField] private string androidRewardedId;

    [Tooltip("Google AdMob'dan aldýðýnýz iOS ID'leri")]
    [SerializeField] private string iosBannerId;
    [SerializeField] private string iosInterstitialId;
    [SerializeField] private string iosRewardedId;

    [Header("--- Reklam Ayarlarý ---")]
    [Tooltip("Banner reklamýn konumu")]
    [SerializeField] private AdPosition bannerPosition = AdPosition.Bottom;
    [Tooltip("Oyun açýldýðýnda Banner otomatik yüklensin ve gösterilsin mi?")]
    [SerializeField] private bool showBannerOnStart = true;

    // --- Özel (Private) Deðiþkenler ---
    private string _bannerId;
    private string _interstitialId;
    private string _rewardedId;

    private BannerView _bannerView;
    private InterstitialAd _interstitialAd;
    private RewardedAd _rewardedAd;

    // Ödüllü reklam tamamlandýðýnda çalýþtýrýlacak fonksiyonu (görevi) geçici olarak tutar
    private Action _onUserEarnedRewardCallback;

    private bool _rewardEarned = false;
    // --- Singleton Kurulumu (Awake) ---
    private void Awake()
    {
        // Singleton deseni: Sahnede sadece bir tane AdManager olmasýný garantiler
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Sahne deðiþse bile bu objeyi koru
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // --- Baþlangýç (Start) ---
    private void Start()
    {
        // Hangi platformda olduðumuzu kontrol et ve doðru ID'leri ata
        AssignPlatformIDs();

        // Test cihazlarý eklemek isterseniz burayý kullanabilirsiniz
        // List<string> deviceIds = new List<string>();
        // deviceIds.Add("SENÝN TEST CÝHAZININ ID'SÝ");
        // RequestConfiguration requestConfiguration = new RequestConfiguration.Builder()
        //     .SetTestDeviceIds(deviceIds)
        //     .build();
        // MobileAds.SetRequestConfiguration(requestConfiguration);

        // Google Mobile Ads SDK'sýný baþlat
        MobileAds.Initialize(OnInitializationComplete);
    }

    // --- SDK Baþlatma Tamamlandýðýnda ---
    private void OnInitializationComplete(InitializationStatus initStatus)
    {
        Debug.Log("AdMob SDK baþarýyla baþlatýldý.");

        // Baþlangýçta reklamlarý yükle
        LoadBannerAd();
        LoadInterstitialAd();
        LoadRewardedAd();

        // Baþlangýçta banner gösterimi ayarlanmýþsa göster
        if (showBannerOnStart)
        {
            ShowBanner();
        }
    }

    // --- ID Atama ---
    private void AssignPlatformIDs()
    {
#if UNITY_ANDROID
        _bannerId = androidBannerId;
        _interstitialId = androidInterstitialId;
        _rewardedId = androidRewardedId;
#elif UNITY_IPHONE
        _bannerId = iosBannerId;
        _interstitialId = iosInterstitialId;
        _rewardedId = iosRewardedId;
#else
        // Diðer platformlar için (Editör gibi)
        _bannerId = "unused";
        _interstitialId = "unused";
        _rewardedId = "unused";
#endif
    }


    #region === BANNER REKLAM ===

    public void LoadBannerAd()
    {
        if (string.IsNullOrEmpty(_bannerId)) return;

        // Eski bir banner varsa yok et
        if (_bannerView != null)
        {
            _bannerView.Destroy();
            _bannerView = null;
        }

        _bannerView = new BannerView(_bannerId, AdSize.Banner, bannerPosition);

        // Olaylarý (events) dinle
        _bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner reklam yüklendi.");
        };
        _bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner yüklenemedi: ");
        };

        AdRequest request = new AdRequest();
        _bannerView.LoadAd(request);
    }

    public void ShowBanner()
    {
        if (_bannerView != null)
        {
            _bannerView.Show();
            Debug.Log("Banner gösteriliyor.");
        }
        else
        {
            LoadBannerAd();
        }
    }

    public void HideBanner()
    {
        if (_bannerView != null)
        {
            _bannerView.Hide();
            Debug.Log("Banner gizlendi.");
        }
    }

    #endregion


    #region === GEÇÝÞ (INTERSTITIAL) REKLAM ===

    public void LoadInterstitialAd()
    {
        if (string.IsNullOrEmpty(_interstitialId)) return;

        if (_interstitialAd != null)
        {
            _interstitialAd.Destroy();
            _interstitialAd = null;
        }

        AdRequest request = new AdRequest();

        InterstitialAd.Load(_interstitialId, request,
            (InterstitialAd ad, LoadAdError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Geçiþ reklamý yüklenemedi: " + error.GetMessage());
                    return;
                }

                _interstitialAd = ad;
                Debug.Log("Geçiþ reklamý yüklendi.");

                // Reklam kapandýðýnda yenisini yüklemesi için olay ata
                ad.OnAdFullScreenContentClosed += () =>
                {
                    Debug.Log("Geçiþ reklamý kapandý.");
                    LoadInterstitialAd(); // Otomatik olarak yenisini yükle
                };

                ad.OnAdFullScreenContentFailed += (AdError err) =>
                {
                    Debug.LogError("Geçiþ reklamý gösterilemedi: " + err.GetMessage());
                    LoadInterstitialAd();
                };
            });
    }

    public void ShowInterstitialAd()
    {
        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            Debug.Log("Geçiþ reklamý gösteriliyor.");
            _interstitialAd.Show();
        }
        else
        {
            Debug.LogWarning("Geçiþ reklamý henüz hazýr deðil.");
            LoadInterstitialAd(); // Hazýr deðilse yüklemeyi tetikle
        }
    }

    #endregion


    #region === ÖDÜLLÜ (REWARDED) REKLAM (Modüler) ===

    public void LoadRewardedAd()
    {
        if (string.IsNullOrEmpty(_rewardedId)) return;

        if (_rewardedAd != null)
        {
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }

        AdRequest request = new AdRequest(); // Builder() yok (Yeni SDK)

        RewardedAd.Load(_rewardedId, request,
            (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Ödüllü reklam yüklenemedi: ");
                    return;
                }

                _rewardedAd = ad;
                Debug.Log("Ödüllü reklam yüklendi.");

                // --- GÜNCELLENDÝ: Ödül verme mantýðý buraya taþýndý ---
                // Reklam kapandýðýnda (Kullanýcý X'e bastýðýnda)
                ad.OnAdFullScreenContentClosed += () =>
                {
                    Debug.Log("Ödüllü reklam kapandý.");

                    // Sadece bayrak 'true' ise (yani izlemiþse) ödülü ver
                    if (_rewardEarned)
                    {
                        Debug.Log("Ödül hak edildi, þimdi veriliyor.");
                        if (_onUserEarnedRewardCallback != null)
                        {
                            _onUserEarnedRewardCallback.Invoke();
                        }
                    }
                    else
                    {
                        Debug.Log("Ödül kazanýlmadan reklam kapatýldý.");
                    }

                    // Her durumda (ödül verse de vermese de) callback'i ve bayraðý temizle
                    _onUserEarnedRewardCallback = null;
                    _rewardEarned = false;

                    // Otomatik olarak yenisini yükle
                    LoadRewardedAd();
                };

                // Reklam gösterilemediðinde
                ad.OnAdFullScreenContentFailed += (AdError err) =>
                {
                    Debug.LogError("Ödüllü reklam gösterilemedi: " );
                    // Gösterilemediyse, bekleyen ödül görevini ve bayraðý iptal et
                    _onUserEarnedRewardCallback = null;
                    _rewardEarned = false;
                    LoadRewardedAd();
                };
            });
    }

    /// <summary>
    /// Ödüllü reklamý gösterir. Reklam baþarýyla tamamlanýrsa,
    /// parametre olarak verilen 'onRewardEarned' fonksiyonunu çalýþtýrýr.
    /// </summary>
    /// <param name="onRewardEarned">Kullanýcý ödülü kazandýðýnda çalýþtýrýlacak fonksiyon (Action)</param>
    public void ShowRewardedAd(Action onRewardEarned)
    {
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            Debug.Log("Ödüllü reklam gösteriliyor.");

            // Durumu her reklam gösteriminde sýfýrla
            _rewardEarned = false;
            _onUserEarnedRewardCallback = onRewardEarned;

            _rewardedAd.Show(UserEarnedRewardCallback); // Reklamý göster ve *bizim* callback fonksiyonumuzu ata
        }
        else
        {
            Debug.LogWarning("Ödüllü reklam henüz hazýr deðil.");
            onRewardEarned = null;
            LoadRewardedAd();
        }
    }

    // --- GÜNCELLENDÝ ---
    // Kullanýcý reklamý baþarýyla izlediðinde *AdMob* tarafýndan bu fonksiyon çaðrýlýr
    // Bu fonksiyon artýk ödül VERMEZ, sadece bayraðý ayarlar.
    private void UserEarnedRewardCallback(Reward reward)
    {
        Debug.Log("Kullanýcý ödülü hak etti, kapatmasý bekleniyor.");
        _rewardEarned = true; // Sadece bayraðý ayarla
    }

    #endregion
}