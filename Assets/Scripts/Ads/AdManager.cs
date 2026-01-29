using UnityEngine;
using GoogleMobileAds.Api;
using System;

public class AdManager : MonoBehaviour
{
    public static AdManager Instance;

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;

#if UNITY_ANDROID
    private const string bannerId = "ca-app-pub-5907527979983856/9196160594";
    private const string interstitialId = "ca-app-pub-5907527979983856/7531725136";
    private const string rewardedId = "ca-app-pub-5907527979983856/5877363115";
    #elif UNITY_IPHONE
    private const string bannerId = "ca-app-pub-5907527979983856/9196160594";
    private const string interstitialId = "ca-app-pub-5907527979983856/7531725136";
    private const string rewardedId = "ca-app-pub-5907527979983856/5877363115";
    #else
    private const string bannerId = "unused";
    private const string interstitialId = "unused";
    private const string rewardedId = "unused";
    #endif

    private int gameOverCount = 0;
    private const int INTERSTITIAL_FREQUENCY = 3; 

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        DontDestroyOnLoad(gameObject);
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
        
        bannerView.OnBannerAdLoaded += () => {
            UnityMainThreadDispatcher.Instance().Enqueue(() => {
                bannerView.Show();
            });
        };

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
        if (gameOverCount % INTERSTITIAL_FREQUENCY != 0) return;

        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        LoadInterstitial(); 
    }
    #endregion

    #region Rewarded
    public System.Action<bool> OnRewardedAdReady;

    public void LoadRewarded()
    {
        if (rewardedAd != null) rewardedAd.Destroy();
        RewardedAd.Load(rewardedId, new AdRequest(), (ad, error) => {
            UnityMainThreadDispatcher.Instance().Enqueue(() => {
                if (error != null)
                {
                    Invoke(nameof(LoadRewarded), 10f); 
                    OnRewardedAdReady?.Invoke(false);
                    return;
                }
                rewardedAd = ad;
                OnRewardedAdReady?.Invoke(true);
            });
        });
    }

    public void ShowRewarded()
    {
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) => {
                UnityMainThreadDispatcher.Instance().Enqueue(() => {
                    GameManager.Instance.AddHammer(1);
                    OnRewardedAdReady?.Invoke(false);
                });
            });
        }
        LoadRewarded(); 
    }
    #endregion
}
