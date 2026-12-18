using System;
using GoogleMobileAds.Api;
using UnityEngine;

public class AdmobAdsController : MonoBehaviour
{
	public static AdmobAdsController instance;

	private BannerView bannerView;

	private InterstitialAd interstitial;

	private NativeExpressAdView nativeExpressAdView;

	private RewardBasedVideoAd rewardBasedVideo;

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public void Start()
	{
		MobileAds.Initialize("ca-app-pub-6129580795478709~9290815981");
		rewardBasedVideo = RewardBasedVideoAd.Instance;
		rewardBasedVideo.OnAdLoaded += HandleRewardBasedVideoLoaded;
		rewardBasedVideo.OnAdFailedToLoad += HandleRewardBasedVideoFailedToLoad;
		rewardBasedVideo.OnAdOpening += HandleRewardBasedVideoOpened;
		rewardBasedVideo.OnAdStarted += HandleRewardBasedVideoStarted;
		rewardBasedVideo.OnAdRewarded += HandleRewardBasedVideoRewarded;
		rewardBasedVideo.OnAdClosed += HandleRewardBasedVideoClosed;
		rewardBasedVideo.OnAdLeavingApplication += HandleRewardBasedVideoLeftApplication;
		RequestInterstitial();
	}

	public bool IsInterstitialLoaded()
	{
		return interstitial.IsLoaded();
	}

	private AdRequest CreateAdRequest()
	{
		return new AdRequest.Builder().Build();
	}

	private void RequestBanner()
	{
		string adUnitId = "ca-app-pub-6129580795478709/4794357142";
		if (bannerView != null)
		{
			bannerView.Destroy();
		}
		bannerView = new BannerView(adUnitId, AdSize.SmartBanner, AdPosition.Top);
		bannerView.OnAdLoaded += HandleAdLoaded;
		bannerView.OnAdFailedToLoad += HandleAdFailedToLoad;
		bannerView.OnAdOpening += HandleAdOpened;
		bannerView.OnAdClosed += HandleAdClosed;
		bannerView.OnAdLeavingApplication += HandleAdLeftApplication;
		bannerView.LoadAd(CreateAdRequest());
	}

	public void RequestInterstitial()
	{
		string adUnitId = "ca-app-pub-6129580795478709/6086068149";
		if (interstitial != null)
		{
			interstitial.Destroy();
		}
		interstitial = new InterstitialAd(adUnitId);
		interstitial.OnAdLoaded += HandleInterstitialLoaded;
		interstitial.OnAdFailedToLoad += HandleInterstitialFailedToLoad;
		interstitial.OnAdOpening += HandleInterstitialOpened;
		interstitial.OnAdClosed += HandleInterstitialClosed;
		interstitial.OnAdLeavingApplication += HandleInterstitialLeftApplication;
		interstitial.LoadAd(CreateAdRequest());
	}

	private void RequestNativeExpressAdView()
	{
		string adUnitId = "ca-app-pub-3940256099942544/1072772517";
		if (nativeExpressAdView != null)
		{
			nativeExpressAdView.Destroy();
		}
		nativeExpressAdView = new NativeExpressAdView(adUnitId, new AdSize(320, 150), AdPosition.Top);
		nativeExpressAdView.OnAdLoaded += HandleNativeExpressAdLoaded;
		nativeExpressAdView.OnAdFailedToLoad += HandleNativeExpresseAdFailedToLoad;
		nativeExpressAdView.OnAdOpening += HandleNativeExpressAdOpened;
		nativeExpressAdView.OnAdClosed += HandleNativeExpressAdClosed;
		nativeExpressAdView.OnAdLeavingApplication += HandleNativeExpressAdLeftApplication;
		nativeExpressAdView.LoadAd(CreateAdRequest());
	}

	private void RequestRewardBasedVideo()
	{
		string adUnitId = "ca-app-pub-6129580795478709/2914422973";
		rewardBasedVideo.LoadAd(CreateAdRequest(), adUnitId);
	}

	public void ShowInterstitial()
	{
		if (interstitial.IsLoaded())
		{
			interstitial.Show();
		}
		else
		{
			MonoBehaviour.print("Interstitial is not ready yet");
		}
	}

	private void ShowRewardBasedVideo()
	{
		if (rewardBasedVideo.IsLoaded())
		{
			rewardBasedVideo.Show();
		}
		else
		{
			MonoBehaviour.print("Reward based video ad is not ready yet");
		}
	}

	public void HandleAdLoaded(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleAdLoaded event received");
	}

	public void HandleAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
		MonoBehaviour.print("HandleFailedToReceiveAd event received with message: " + args.Message);
	}

	public void HandleAdOpened(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleAdOpened event received");
	}

	public void HandleAdClosed(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleAdClosed event received");
	}

	public void HandleAdLeftApplication(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleAdLeftApplication event received");
	}

	public void HandleInterstitialLoaded(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleInterstitialLoaded event received");
	}

	public void HandleInterstitialFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
		MonoBehaviour.print("HandleInterstitialFailedToLoad event received with message: " + args.Message);
	}

	public void HandleInterstitialOpened(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleInterstitialOpened event received");
	}

	public void HandleInterstitialClosed(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleInterstitialClosed event received");
		RequestInterstitial();
	}

	public void HandleInterstitialLeftApplication(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleInterstitialLeftApplication event received");
	}

	public void HandleNativeExpressAdLoaded(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleNativeExpressAdAdLoaded event received");
	}

	public void HandleNativeExpresseAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
		MonoBehaviour.print("HandleNativeExpressAdFailedToReceiveAd event received with message: " + args.Message);
	}

	public void HandleNativeExpressAdOpened(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleNativeExpressAdAdOpened event received");
	}

	public void HandleNativeExpressAdClosed(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleNativeExpressAdAdClosed event received");
	}

	public void HandleNativeExpressAdLeftApplication(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleNativeExpressAdAdLeftApplication event received");
	}

	public void HandleRewardBasedVideoLoaded(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleRewardBasedVideoLoaded event received");
	}

	public void HandleRewardBasedVideoFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
		MonoBehaviour.print("HandleRewardBasedVideoFailedToLoad event received with message: " + args.Message);
	}

	public void HandleRewardBasedVideoOpened(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleRewardBasedVideoOpened event received");
	}

	public void HandleRewardBasedVideoStarted(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleRewardBasedVideoStarted event received");
	}

	public void HandleRewardBasedVideoClosed(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleRewardBasedVideoClosed event received");
	}

	public void HandleRewardBasedVideoRewarded(object sender, Reward args)
	{
		string type = args.Type;
		MonoBehaviour.print("HandleRewardBasedVideoRewarded event received for " + args.Amount + " " + type);
	}

	public void HandleRewardBasedVideoLeftApplication(object sender, EventArgs args)
	{
		MonoBehaviour.print("HandleRewardBasedVideoLeftApplication event received");
	}
}
