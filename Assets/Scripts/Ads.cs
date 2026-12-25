using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;
using GoogleMobileAds.Api;

public class Ads : MonoBehaviour {

	public static Ads ad;

	AdRequest request;
	InterstitialAd interstitial;

	#if UNITY_IOS
	public string AdmobBannerID;
	public string AdmobInterstitialID;
	public string UnityAdId = "2643729";
	#elif UNITY_ANDROID
	public string AdmobBannerID;
	public string AdmobInterstitialID;
	public string UnityAdId = "2643728";
	#endif

	void Awake() {
		if (PlayerPrefs.HasKey ("noads")) {
			Destroy (this.gameObject);
		}

		if (ad == null) {
			DontDestroyOnLoad (gameObject);
			ad = this;
		} else if (ad != this) {
			Destroy (gameObject);
		}	
	}

	// Use this for initialization
	void Start () {
		if (Advertisement.isSupported) {
			Advertisement.Initialize (UnityAdId, true);
		}

		MobileAds.Initialize(AdmobBannerID);
		MobileAds.Initialize(AdmobInterstitialID);

		BannerView bannerView = new BannerView(AdmobBannerID, AdSize.Banner, AdPosition.Top);
		bannerView.LoadAd(request);
		interstitial = new InterstitialAd(AdmobInterstitialID);
		request = new AdRequest.Builder()
			.AddExtra("npa", "1")
			.Build();

		interstitial.LoadAd(request);
	}
	
	public void ShowInterstitialAds() {
		if (interstitial.IsLoaded ()) {
			interstitial.Show ();
		} else {
			Advertisement.Show ();
		}
	}
}
