using UnityEngine;
using GoogleMobileAds.Api;
using System;
using UnityEngine.SceneManagement;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance { get; private set; }

    [Header("AdMob IDs")]
    [SerializeField] private string bannerAdId = "ca-app-pub-1146101577478357/6412307869"; // 
    [SerializeField] private string appOpenAdId = "ca-app-pub-1146101577478357/6468148189"; // 
    [SerializeField] private string interstitialAdId = "ca-app-pub-1146101577478357/2165381953"; // 

    [Header("Controls")]
    [SerializeField] private bool enableAppOpen = true;           // AppOpen’ý kapat: false
    [SerializeField] private string[] appOpenAllowedScenes = { "AnaMenu" }; // sadece bu sahnede izin ver
    [SerializeField] private float appOpenCooldownMinutes = 5f;

    private BannerView bannerView;
    private AppOpenAd appOpenAd;
    private DateTime appOpenExpireTime, nextAllowedAppOpenTime;
    private bool isAppOpenAdLoaded, hasShownAppOpenThisSession;

    private InterstitialAd interstitialAd;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        MobileAds.Initialize(_ => Debug.Log("[Ads] Initialized"));
        MobileAds.RaiseAdEventsOnUnityMainThread = true;

        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    private void Start()
    {
        RequestBanner();
        LoadInterstitial();                 // interstitial hazýr dursun
        if (enableAppOpen) LoadAppOpenAd(); // AppOpen’ý istiyorsan yükle
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }

    // ---------------- Banner ----------------
    private void RequestBanner()
    {
        if (bannerView != null) { bannerView.Destroy(); bannerView = null; }
        bannerView = new BannerView(bannerAdId, AdSize.Banner, AdPosition.Bottom);

        bannerView.OnBannerAdLoaded += () => Debug.Log("[Ads] Banner loaded");
        bannerView.OnBannerAdLoadFailed += (LoadAdError e) => Debug.LogError("[Ads] Banner failed: " + e);

        bannerView.LoadAd(new AdRequest());
    }

    public void ShowBanner() { if (bannerView != null) bannerView.Show(); }
    public void HideBanner() { if (bannerView != null) bannerView.Hide(); }
    public void DestroyBanner() { if (bannerView != null) { bannerView.Destroy(); bannerView = null; } }

    // --------------- App Open ----------------
    private void LoadAppOpenAd()
    {
        Debug.Log("[Ads] Loading AppOpen...");
        AppOpenAd.Load(appOpenAdId, new AdRequest(), (AppOpenAd ad, LoadAdError error) =>
        {
            if (error != null) { Debug.LogError("[Ads] AppOpen load failed: " + error); isAppOpenAdLoaded = false; return; }

            appOpenAd = ad;
            appOpenExpireTime = DateTime.Now.AddHours(4);
            isAppOpenAdLoaded = true;

            appOpenAd.OnAdFullScreenContentClosed += () =>
            {
                isAppOpenAdLoaded = false;
                hasShownAppOpenThisSession = true;
                nextAllowedAppOpenTime = DateTime.Now.AddMinutes(appOpenCooldownMinutes);
                LoadAppOpenAd();
            };
            appOpenAd.OnAdFullScreenContentFailed += (AdError e) =>
            {
                isAppOpenAdLoaded = false;
                LoadAppOpenAd();
            };

            // ÖNEMLÝ: Yüklenince otomatik GÖSTERMÝYORUZ.
            // AppOpen’ý sadece uygun sahnede ve þartlar saðlanýnca göstereceðiz.
        });
    }

    private bool IsAppOpenAvailable => isAppOpenAdLoaded && DateTime.Now < appOpenExpireTime;
    private bool IsSceneAllowedForAppOpen(string sceneName)
    {
        foreach (var s in appOpenAllowedScenes) if (sceneName == s) return true;
        return false;
    }

    public void TryShowAppOpenNow()
    {
        if (!enableAppOpen) return;
        if (!IsSceneAllowedForAppOpen(SceneManager.GetActiveScene().name)) return;
        if (hasShownAppOpenThisSession) return;
        if (DateTime.Now < nextAllowedAppOpenTime) return;

        if (IsAppOpenAvailable) { appOpenAd.Show(); isAppOpenAdLoaded = false; }
        else LoadAppOpenAd();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // Arka plandan dönünce sadece MENÜDEYKEN göster
        if (hasFocus) TryShowAppOpenNow();
    }

    private void OnSceneChanged(Scene oldS, Scene newS)
    {
        // Menüde banner açýk, oyunda gizli
        if (newS.name == "AnaMenu") ShowBanner(); else HideBanner();
    }

    // ------------- Interstitial (oyun arasý) -------------
    private void LoadInterstitial()
    {
        InterstitialAd.Load(interstitialAdId, new AdRequest(), (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null) { Debug.LogError("[Ads] Interstitial load failed: " + error); interstitialAd = null; return; }
            interstitialAd = ad;

            interstitialAd.OnAdFullScreenContentClosed += () =>
            {
                interstitialAd.Destroy();
                interstitialAd = null;
                LoadInterstitial(); // bir sonrakini hazýrla
            };

            interstitialAd.OnAdFullScreenContentFailed += (AdError e) =>
            {
                interstitialAd?.Destroy();
                interstitialAd = null;
                LoadInterstitial();
            };
        });
    }

    public void ShowInterstitial(Action onClosed = null)
    {
        if (interstitialAd != null)
        {
            // kapandýktan sonra yapýlacak iþ (sahne yükleme vb.)
            interstitialAd.OnAdFullScreenContentClosed += () => onClosed?.Invoke();
            interstitialAd.Show();
        }
        else
        {
            // reklam hazýr deðilse oyuna devam et
            onClosed?.Invoke();
            LoadInterstitial();
        }
    }

    // Inspector’dan string parametre verebilmek için:
    public void ShowInterstitialAndLoad(string sceneName)
    {
        ShowInterstitial(() => SceneManager.LoadScene(sceneName));
    }
}
