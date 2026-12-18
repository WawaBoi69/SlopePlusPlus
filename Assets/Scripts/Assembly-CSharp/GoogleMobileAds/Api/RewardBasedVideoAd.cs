using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class RewardBasedVideoAd
	{
		private IRewardBasedVideoAdClient client;

		private static readonly RewardBasedVideoAd instance = new RewardBasedVideoAd();

		public static RewardBasedVideoAd Instance
		{
			get
			{
				return instance;
			}
		}

		public event EventHandler<EventArgs> OnAdLoaded;

		public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad;

		public event EventHandler<EventArgs> OnAdOpening;

		public event EventHandler<EventArgs> OnAdStarted;

		public event EventHandler<EventArgs> OnAdClosed;

		public event EventHandler<Reward> OnAdRewarded;

		public event EventHandler<EventArgs> OnAdLeavingApplication;

		private RewardBasedVideoAd()
		{
			MethodInfo method = Type.GetType("GoogleMobileAds.GoogleMobileAdsClientFactory,Assembly-CSharp").GetMethod("BuildRewardBasedVideoAdClient", BindingFlags.Static | BindingFlags.Public);
			client = (IRewardBasedVideoAdClient)method.Invoke(null, null);
			client.CreateRewardBasedVideoAd();
			client.OnAdLoaded += (object sender, EventArgs args) =>
			{
				if (OnAdLoaded != null)
				{
					OnAdLoaded(this, args);
				}
			};
			client.OnAdFailedToLoad += (object sender, AdFailedToLoadEventArgs args) =>
			{
				if (OnAdFailedToLoad != null)
				{
					OnAdFailedToLoad(this, args);
				}
			};
			client.OnAdOpening += (object sender, EventArgs args) =>
			{
				if (OnAdOpening != null)
				{
					OnAdOpening(this, args);
				}
			};
			client.OnAdStarted += (object sender, EventArgs args) =>
			{
				if (OnAdStarted != null)
				{
					OnAdStarted(this, args);
				}
			};
			client.OnAdClosed += (object sender, EventArgs args) =>
			{
				if (OnAdClosed != null)
				{
					OnAdClosed(this, args);
				}
			};
			client.OnAdLeavingApplication += (object sender, EventArgs args) =>
			{
				if (OnAdLeavingApplication != null)
				{
					OnAdLeavingApplication(this, args);
				}
			};
			client.OnAdRewarded += (object sender, Reward args) =>
			{
				if (OnAdRewarded != null)
				{
					OnAdRewarded(this, args);
				}
			};
		}

		public void LoadAd(AdRequest request, string adUnitId)
		{
			client.LoadAd(request, adUnitId);
		}

		public bool IsLoaded()
		{
			return client.IsLoaded();
		}

		public void Show()
		{
			client.ShowRewardBasedVideoAd();
		}

		public void SetUserId(string userId)
		{
			client.SetUserId(userId);
		}

		public string MediationAdapterClassName()
		{
			return client.MediationAdapterClassName();
		}

		[CompilerGenerated]
		private void _003CRewardBasedVideoAd_003Em__0(object sender, EventArgs args)
		{
			if (OnAdLoaded != null)
			{
				OnAdLoaded(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CRewardBasedVideoAd_003Em__1(object sender, AdFailedToLoadEventArgs args)
		{
			if (OnAdFailedToLoad != null)
			{
				OnAdFailedToLoad(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CRewardBasedVideoAd_003Em__2(object sender, EventArgs args)
		{
			if (OnAdOpening != null)
			{
				OnAdOpening(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CRewardBasedVideoAd_003Em__3(object sender, EventArgs args)
		{
			if (OnAdStarted != null)
			{
				OnAdStarted(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CRewardBasedVideoAd_003Em__4(object sender, EventArgs args)
		{
			if (OnAdClosed != null)
			{
				OnAdClosed(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CRewardBasedVideoAd_003Em__5(object sender, EventArgs args)
		{
			if (OnAdLeavingApplication != null)
			{
				OnAdLeavingApplication(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CRewardBasedVideoAd_003Em__6(object sender, Reward args)
		{
			if (OnAdRewarded != null)
			{
				OnAdRewarded(this, args);
			}
		}
	}
}
