using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

    // --- PRODUCTION IDs ---
    private const bool USE_TEST_ADS = false; // ENABLED PRODUCTION MODE

    #if UNITY_ANDROID
    private string bannerProdId = "ca-app-pub-5907527979983856/9196160594";
    private string interstitialProdId = "ca-app-pub-5907527979983856/7531725136";
    private string rewardedProdId = "ca-app-pub-5907527979983856/5877363115";

    private string bannerId => USE_TEST_ADS ? "ca-app-pub-3940256099942544/6300978111" : bannerProdId;
    private string interstitialId => USE_TEST_ADS ? "ca-app-pub-3940256099942544/1033173712" : interstitialProdId;
    private string rewardedId => USE_TEST_ADS ? "ca-app-pub-3940256099942544/5224354917" : rewardedProdId;
    #elif UNITY_IPHONE
    private string bannerProdId = "ca-app-pub-5907527979983856/9196160594"; // Using provided IDs
    private string interstitialProdId = "ca-app-pub-5907527979983856/7531725136";
    private string rewardedProdId = "ca-app-pub-5907527979983856/5877363115";

    private string bannerId => USE_TEST_ADS ? "ca-app-pub-3940256099942544/2934735716" : bannerProdId;
    private string interstitialId => USE_TEST_ADS ? "ca-app-pub-3940256099942544/4411468910" : interstitialProdId;
    private string rewardedId => USE_TEST_ADS ? "ca-app-pub-3940256099942544/1712485313" : rewardedProdId;
    #else
    private string bannerId = "unused";
    private string interstitialId = "unused";
    private string rewardedId = "unused";
    #endif

    private int gameOverCount = 0;
    private const int INTERSTITIAL_FREQUENCY = 3; // Show every 3rd game over

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        DontDestroyOnLoad(gameObject);

        // FATAL WARNING: Ensure we don't accidentally ship test ads
        #if !UNITY_EDITOR
        #pragma warning disable CS0162
        if (USE_TEST_ADS) Debug.LogWarning("!!! WARNING: SHIPPING WITH TEST ADS ENABLED !!!");
        #pragma warning restore CS0162
        #endif
    }

    void Start()
    {
        MobileAds.Initialize(initStatus => {
            LoadBanner();
            LoadInterstitial();
            LoadRewarded();
        });
    }

    #region Banner
    public void LoadBanner()
    {
        if (bannerView != null) bannerView.Destroy();
        bannerView = new BannerView(bannerId, AdSize.Banner, AdPosition.Bottom);
        AdRequest request = new AdRequest();
        bannerView.LoadAd(request);
    }

    public void ShowBanner() => bannerView?.Show();
    public void HideBanner() => bannerView?.Hide();
    #endregion

    #region Interstitial
    public void LoadInterstitial()
    {
        if (interstitialAd != null) interstitialAd.Destroy();
        InterstitialAd.Load(interstitialId, new AdRequest(), (ad, error) => {
            if (error != null) return;
            interstitialAd = ad;
        });
    }

    public void ShowInterstitial()
    {
        gameOverCount++;
        if (gameOverCount % INTERSTITIAL_FREQUENCY != 0) 
        {
            Debug.Log($"Ad suppressed. Frequency {gameOverCount}/{INTERSTITIAL_FREQUENCY}");
            return;
        }

        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        LoadInterstitial(); // Preload next
    }
    #endregion

    #region Rewarded
    public System.Action<bool> OnRewardedAdReady;

    public void LoadRewarded()
    {
        if (rewardedAd != null) rewardedAd.Destroy();
        RewardedAd.Load(rewardedId, new AdRequest(), (ad, error) => {
            if (error != null)
            {
                Debug.LogWarning("Rewarded ad failed to load: " + error);
                Invoke(nameof(LoadRewarded), 10f); // Retry after 10s
                OnRewardedAdReady?.Invoke(false);
                return;
            }
            rewardedAd = ad;
            OnRewardedAdReady?.Invoke(true);
        });
    }

    public void ShowRewarded()
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) => {
                Debug.Log("User earned reward: " + reward.Amount);
                GameManager.Instance.AddHammer(1);
                OnRewardedAdReady?.Invoke(false); // Ad consumed
            });
        }
        else
        {
            Debug.Log("Rewarded ad not ready yet.");
        }
        LoadRewarded(); // Preload next
    }
    #endregion
}
