using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using GoogleMobileAds.Common;

namespace GoogleMobileAds.Api
{
	public class NativeExpressAdView
	{
		private INativeExpressAdClient client;

		public event EventHandler<EventArgs> OnAdLoaded;

		public event EventHandler<AdFailedToLoadEventArgs> OnAdFailedToLoad;

		public event EventHandler<EventArgs> OnAdOpening;

		public event EventHandler<EventArgs> OnAdClosed;

		public event EventHandler<EventArgs> OnAdLeavingApplication;

		public NativeExpressAdView(string adUnitId, AdSize adSize, AdPosition position)
		{
			MethodInfo method = Type.GetType("GoogleMobileAds.GoogleMobileAdsClientFactory,Assembly-CSharp").GetMethod("BuildNativeExpressAdClient", BindingFlags.Static | BindingFlags.Public);
			client = (INativeExpressAdClient)method.Invoke(null, null);
			client.CreateNativeExpressAdView(adUnitId, adSize, position);
			ConfigureNativeExpressAdEvents();
		}

		public NativeExpressAdView(string adUnitId, AdSize adSize, int x, int y)
		{
			MethodInfo method = Type.GetType("GoogleMobileAds.GoogleMobileAdsClientFactory,Assembly-CSharp").GetMethod("BuildNativeExpressAdClient", BindingFlags.Static | BindingFlags.Public);
			client = (INativeExpressAdClient)method.Invoke(null, null);
			client.CreateNativeExpressAdView(adUnitId, adSize, x, y);
			ConfigureNativeExpressAdEvents();
		}

		public void LoadAd(AdRequest request)
		{
			client.LoadAd(request);
		}

		public void Hide()
		{
			client.HideNativeExpressAdView();
		}

		public void Show()
		{
			client.ShowNativeExpressAdView();
		}

		public void Destroy()
		{
			client.DestroyNativeExpressAdView();
		}

		private void ConfigureNativeExpressAdEvents()
		{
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
		}

		public string MediationAdapterClassName()
		{
			return client.MediationAdapterClassName();
		}

		[CompilerGenerated]
		private void _003CConfigureNativeExpressAdEvents_003Em__0(object sender, EventArgs args)
		{
			if (OnAdLoaded != null)
			{
				OnAdLoaded(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CConfigureNativeExpressAdEvents_003Em__1(object sender, AdFailedToLoadEventArgs args)
		{
			if (OnAdFailedToLoad != null)
			{
				OnAdFailedToLoad(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CConfigureNativeExpressAdEvents_003Em__2(object sender, EventArgs args)
		{
			if (OnAdOpening != null)
			{
				OnAdOpening(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CConfigureNativeExpressAdEvents_003Em__3(object sender, EventArgs args)
		{
			if (OnAdClosed != null)
			{
				OnAdClosed(this, args);
			}
		}

		[CompilerGenerated]
		private void _003CConfigureNativeExpressAdEvents_003Em__4(object sender, EventArgs args)
		{
			if (OnAdLeavingApplication != null)
			{
				OnAdLeavingApplication(this, args);
			}
		}
	}
}
