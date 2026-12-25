using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using LitJson;
using ChartboostSDK;
using GoogleMobileAds.Api;
using System;
using UnityEngine.UI;
using UnityEngine.Analytics;


public class AdServerManager : GenericSingletonClass<AdServerManager> {
    [HideInInspector]
	public string networkAppID;
	string chartboostResponse;
	string AdmobResponse;
	public GameObject canvas;
	public GameObject popupNoInternet;

	public GameObject newGame;
	public GameObject newVersion;
	public Text newVersionText;
	public GameObject newMessage;
	public Button newMessageButton;


	string newgameLinkIOS ;
	string newgameLinkAndroid ;
	
	InterstitialAd interstitial;
	private RewardBasedVideoAd rewardBasedVideo;
	private BannerView bannerView;

	
	private bool showRewardedVideo = true;
	private bool showInterstitial = true;

	private string results;

	 string itunesURL;
	 string androidURL;
	 string rateUSTitle;
	 string forceUpdateStatus;
	 string forceUpdateURL;
	 string forceUpdateDescription;
	 public string chartboostIdiOS;
     public string chartboostSecretiOS;
     public string admobInterstialIDiOS;
     public string admobbanneriOS;
     public string chartboostIdAndroid;
     public string chartboostSecretAndroid;
     public string admobInterstialIDAndroid;
     public string admobbannerAndroid;
    #if UNITY_IOS
    private string gameId = "1234567";
    #elif UNITY_ANDROID
    private string gameId = "7654321";
    #endif
    bool unityAdsTestMode = true;
    string placementId = "video";



	public static JsonData serverData;

	public string Results {
		get {
			return results;

   		}
	}

    void Start() {
        

        //popupNoInternet.SetActive (false);
        //newGame.SetActive (false);
        //newVersion.SetActive (false);
        //newMessage.SetActive (false);

        //		MobileAds.Initialize(appId);
        //	https://servermanager.appngamereskin.com/index.php/apps/app?id=299cd51f8a7b842d454992f791a6aa3a

        Analytics.enabled = true;

        //if (Monetization.isSupported)
        //{
        //    Monetization.Initialize(gameId, true);
        //}

        //this.GET ("https://servermanager.appngamereskin.com/index.php/apps/app?id="+ networkAppID, onComplete);
        Debug.Log("Calling for server");


#if UNITY_IPHONE
                    if(admobInterstialIDiOS!=null)
                    {
                        RequestInterstitial(admobInterstialIDiOS);
                    }
                     if (chartboostIdiOS != null && chartboostSecretiOS != null)
                    {
                        ChartboostSDK.CBSettings.setAppId(chartboostIdiOS, chartboostSecretiOS);
                    }
                    if(admobbanneriOS!=null)
			        {
				        RequestBanner(admobbanneriOS);
			        }
       

#elif UNITY_ANDROID

        if (admobInterstialIDAndroid != null)
        {
            RequestInterstitial(admobInterstialIDAndroid);
        }
        if (chartboostIdAndroid != null && chartboostSecretAndroid != null)
        {
            ChartboostSDK.CBSettings.setAppId(chartboostIdAndroid, chartboostSecretAndroid);
        }
#endif
        Chartboost.setAutoCacheAds(true);
        Chartboost.cacheRewardedVideo(CBLocation.Default);

        if (admobbanneriOS != null || admobbannerAndroid != null)
        {
            ShowBanner();
        }

    }



    public WWW GET(string url, System.Action onComplete ) {
	
        Dictionary<string, string> ht = new Dictionary<string, string>();
        ht["Accept"] = "*/*";
        ht["Accept-Encoding"] = "gzip, deflate";
        ht["User-Agent"] = "runscope/0.1";
        WWW www = new WWW(url, null, ht);
	//	WWW www = new WWW (url);
		StartCoroutine (WaitForRequest (www, onComplete));
		return www;
	}

	public WWW POST(string url, Dictionary<string,string> post, System.Action onComplete) {
		WWWForm form = new WWWForm();
		
		foreach(KeyValuePair<string,string> post_arg in post) {
			form.AddField(post_arg.Key, post_arg.Value);
		}
		
		WWW www = new WWW(url, form);
		
		StartCoroutine(WaitForRequest(www, onComplete));
		return www;
	}

	private IEnumerator WaitForRequest(WWW www, System.Action onComplete) {
		yield return www;
		// check for errors
		if (www.error == null) {
			results = www.text;

		
			Debug.Log("results =  " + results);

			//Debug.Log (results);

			serverData = JsonMapper.ToObject(results);

			string appName = serverData[0]["app_name"].ToString();


			string appVersionIOS = serverData[0]["app_version_ios"].ToString();
            string appVersionAndroid = serverData[0]["android_app_ver"].ToString();
			string newgameStatus = serverData[0]["new_game_status"].ToString();
			string alertMessageStatus = serverData[0]["alert_message_status"].ToString();

			string newgameMessage = serverData[0]["new_game_message"].ToString();

			newgameLinkIOS = serverData[0]["new_game_ios_url"].ToString();
			newgameLinkAndroid = serverData[0]["new_game_android_url"].ToString();
			string newgameButtonTitle = serverData[0]["new_game_button_title"].ToString();

			itunesURL = serverData[0]["itunes_url"].ToString();
			androidURL = serverData[0]["android_url"].ToString();
			chartboostIdiOS = serverData[0]["ios_app_id"].ToString();
			chartboostSecretiOS = serverData[0]["ios_app_secret_key"].ToString();
			chartboostIdAndroid = serverData[0]["android_app_id"].ToString();
			chartboostSecretAndroid = serverData[0]["android_app_secret_key"].ToString();
			admobbanneriOS = serverData[0]["ios_admob_banner_id"].ToString();
			admobbannerAndroid = serverData[0]["android_admob_banner_id"].ToString();
			admobInterstialIDiOS = serverData[0]["ios_admob_interstitial_id"].ToString();
            admobInterstialIDAndroid = serverData[0]["android_ad_intsid"].ToString();

			Debug.Log("AppName =  " + appName);
			Debug.Log("chartboostIdiOS =  " + chartboostIdiOS);
			Debug.Log("chartboostSecretiOS =  " + chartboostSecretiOS);
			Debug.Log("chartboostIdAndroid =  " + chartboostIdAndroid);
			Debug.Log("chartboostSecretAndroid =  " + chartboostSecretAndroid);
			Debug.Log("admobbanneriOS =  " + admobbanneriOS);
			Debug.Log("admobbannerAndroid =  " + admobbannerAndroid);
			Debug.Log("admobInterstialIDiOS =  " + admobInterstialIDiOS);
			Debug.Log("admobInterstialIDAndroid =  " + admobInterstialIDAndroid);




#if UNITY_IPHONE


			if (float.Parse (Application.version) < float.Parse (appVersionAndroid)) {
				Debug.Log (newgameMessage);
				newVersion.SetActive (true);
				GameObject temp = GameObject.FindGameObjectWithTag ("newVersionString");
				//	Debug.Log (myjson.Message);
				
				newVersionText.text = newgameMessage;
				//temp.GetComponent<Text> ().text = newgameMessage;
				
			} else if(float.Parse(alertMessageStatus)==1f ){
				
				newMessage.SetActive (true);
				GameObject temp = GameObject.FindGameObjectWithTag ("NewMessageString");
				temp.GetComponent<Text> ().text = newgameMessage;
			//	GameObject temp2 = GameObject.FindGameObjectWithTag ("newMessageButton");
			//	temp2.GetComponent<Text> ().text = newgameButtonTitle;
				
			}
			else if(float.Parse(newgameStatus)==1f ){
				
				newGame.SetActive (true);
				GameObject temp = GameObject.FindGameObjectWithTag ("newGameText");
				temp.GetComponent<Text> ().text = newgameMessage;
			//	GameObject temp2 = GameObject.FindGameObjectWithTag ("newGameButtonText");
			//	temp2.GetComponent<Text> ().text = newgameButtonTitle;
				
			}


			//Chartboost.CreateWithAppId(chartboostIdiOS,chartboostSecretiOS);
			if(chartboostIdiOS!=null && chartboostSecretiOS!=null)
			{
				ChartboostSDK.CBSettings.setAppId(chartboostIdiOS,chartboostSecretiOS);
			}	

			if(admobInterstialIDiOS!=null)
			{
				RequestInterstitial(admobInterstialIDiOS);
			}

			if(admobbanneriOS!=null)
			{
				RequestBanner(admobbanneriOS);
			}




#elif UNITY_ANDROID


			if (float.Parse (Application.version) < float.Parse (appVersionAndroid)) {
				Debug.Log (newgameMessage);
				newVersion.SetActive (true);
				GameObject temp = GameObject.FindGameObjectWithTag ("newVersionString");
				//	Debug.Log (myjson.Message);

				newVersionText.text = newgameMessage;
				//temp.GetComponent<Text> ().text = newgameMessage;

			} else if(float.Parse(alertMessageStatus)==1f ){

				newMessage.SetActive (true);
				GameObject temp = GameObject.FindGameObjectWithTag ("NewMessageString");
				temp.GetComponent<Text> ().text = newgameMessage;
				//GameObject temp2 = GameObject.FindGameObjectWithTag ("newMessageButton");
				//temp2.GetComponent<Text> ().text = newgameButtonTitle;
				
			}
			else if(float.Parse(newgameStatus)==1f ){

				newGame.SetActive (true);
				GameObject temp = GameObject.FindGameObjectWithTag ("newGameText");
				temp.GetComponent<Text> ().text = newgameMessage;
				//GameObject temp2 = GameObject.FindGameObjectWithTag ("newGameButtonText");
				//temp2.GetComponent<Text> ().text = newgameButtonTitle;
				
			}


			if(chartboostIdAndroid!=null && chartboostSecretAndroid!=null)
			{
				ChartboostSDK.CBSettings.setAppId(chartboostIdAndroid,chartboostSecretAndroid);
			}
			//Chartboost.CreateWithAppId(chartboostIdAndroid,chartboostSecretAndroid);

			if(admobInterstialIDAndroid!=null)
			{

				Debug.Log("admobInterstialIDAndroid");
				RequestInterstitial(admobInterstialIDAndroid);
			}

			if(admobbannerAndroid!=null)
			{
				RequestBanner(admobbannerAndroid);
			}

#endif
			onComplete();


		} else {

       Debug.Log ("error ==" + www.error);


			popupNoInternet.SetActive(true);

		}
	}
	
	void onComplete()
	{
		Debug.Log("Service Done");

	}

	void OnEnable() {
		SetupDelegates();
	}
    //Unity Non-Rewarded

    public void ShowAdUnity()
    {
        //StartCoroutine(ShowAdUnityWhenReady());
    }

    //private IEnumerator ShowAdUnityWhenReady()
    //{
        //while (!Monetization.IsReady(placementId))
        //{
        //    yield return new WaitForSeconds(0.25f);
        //}

        //ShowAdPlacementContent ad = null;
        //ad = Monetization.GetPlacementContent(placementId) as ShowAdPlacementContent;

        //if (ad != null)
        //{
        //    ad.Show();
        //}
    //}

    //Unity Rewarded

    public void ShowRewardedUnityAd()
    {
        //ShowAdCallbacks options = new ShowAdCallbacks();
        //options.finishCallback = HandleShowResult;
        //ShowAdPlacementContent ad = Monetization.GetPlacementContent(placementId) as ShowAdPlacementContent;
        //ad.Show(options);
    }

    //void HandleShowResult(ShowResult result)
    //{
    //    if (result == ShowResult.Finished)
    //    {
    //        // Reward the player
    //    }
    //    else if (result == ShowResult.Skipped)
    //    {
    //        Debug.LogWarning("The player skipped the video - DO NOT REWARD!");
    //    }
    //    else if (result == ShowResult.Failed)
    //    {
    //        Debug.LogError("Video failed to show");
    //    }
    //}

  

	// Admob Banner

	public void RequestBanner(string bannerID)
	{
		
		
		// Create a 320x50 banner at the top of the screen.
		bannerView = new BannerView(bannerID, AdSize.SmartBanner, AdPosition.Top);
		// Register for ad events.
		bannerView.OnAdLoaded += HandleBannerAdLoaded;
		bannerView.OnAdFailedToLoad += HandleBannerAdFailedToLoad;
		// Load a banner ad.
		bannerView.LoadAd(createAdRequest());
	}
	//Admob Interstial
	public void RequestInterstitial(string interstitialID)
	{
		
		
		// Create an interstitial.
		interstitial = new InterstitialAd(interstitialID);
		// Register for ad events.
		//if (showAfterLoaded)
		interstitial.OnAdLoaded += HandleInterstitialLoadedAndShow;
		//else
		interstitial.OnAdLoaded += HandleInterstitialLoaded;
		interstitial.OnAdFailedToLoad += HandleInterstitialFailedToLoad;
		interstitial.LoadAd(createAdRequest());
		
		
	}
	
	// Returns an ad request with custom ad targeting.
	private AdRequest createAdRequest()
	{
		return new AdRequest.Builder().Build();
	}

	public void showInterstial()
	{
        //Debug.Log("Interstitial Called");
        if (Chartboost.hasInterstitial(CBLocation.Default))
        {

            Chartboost.showInterstitial(CBLocation.Default);

            Analytics.CustomEvent("Ads", new Dictionary<string, object>
                                  {
                { "Admob", "Chartboos Loaded" },
                { "ChartBoost", "Success" },
                {"Time Since in game", Time.time}
            });

#if UNITY_IPHONE
            if(admobInterstialIDiOS!=null)
            {
                RequestInterstitial(admobInterstialIDiOS);
            }
            
#elif UNITY_ANDROID

            if (admobInterstialIDAndroid != null)
            {
                RequestInterstitial(admobInterstialIDAndroid);
            }

#endif


        }
        else if (interstitial.IsLoaded())
        {
            interstitial.Show();

            Analytics.CustomEvent("Ads", new Dictionary<string, object>
                                  {
                { "Admob", "Sucess" },
                { "ChartBoost", "Admob Loaded" },
                {"Time Since in game", Time.time}
            });

        }
        else {
			Analytics.CustomEvent("Ads", new Dictionary<string, object>
			                      {
				{ "Admob", "Failed" },
				{ "ChartBoost", "Failed" }
				,
				{"Time Since in game", Time.time}
			});

#if UNITY_IPHONE
			if(admobInterstialIDiOS!=null)
			{
				RequestInterstitial(admobInterstialIDiOS);
			}
			
#elif UNITY_ANDROID
			
			if (admobInterstialIDAndroid != null) {
				RequestInterstitial (admobInterstialIDAndroid);
			}
			
#endif
		
		}
			
			


		//Chartboost.showInterstitial (CBLocation.Default);

	}

    public bool hasRewardedVideo() {
        return Chartboost.hasRewardedVideo(CBLocation.Default);
    }

	public void showRewardedVideoAds()
	{
		Chartboost.showRewardedVideo (CBLocation.Default);

	}

	public void ShowBanner()
	{
		if (bannerView != null)
		{
			bannerView.Show();
		}
		else
		{
#if UNITY_IPHONE

			RequestBanner(admobbanneriOS);
			
#elif UNITY_ANDROID
			
			if(admobbannerAndroid!=null)
			{
				RequestBanner(admobbannerAndroid);
			}

#endif
		}
	}
	
	public void HideBanner()
	{
		if (bannerView != null)
		{
			bannerView.Hide();
		}
	}
	// Update is called once per frame
	void Update () {

	}

	public void RateUrl()
	{

#if UNITY_IPHONE

		Application.OpenURL (itunesURL);
#elif UNITY_ANDROID
		Application.OpenURL (androidURL);

#endif
	}

	public void closeTapped(){
		popupNoInternet.SetActive(false);
		//StartCoroutine(ChangeScene("Game"));
	}

	public void okTapped(){

		popupNoInternet.SetActive(false);
		//StartCoroutine(ChangeScene("Game"));
	}

	public void closenewVersionTapped(){


		newVersion.SetActive(false);
		Debug.Log ("closenewVersionTapped");
	}
	public void closenewGameTapped(){


		newGame.SetActive(false);
		Debug.Log ("closenewVersionTapped");
	}
	public void oknewVersionTapped(){
		newVersion.SetActive(false);
		//StartCoroutine(ChangeScene("Game"));
#if UNITY_ANDROID
		Application.OpenURL (newgameLinkAndroid);
#else
		Application.OpenURL(newgameLinkIOS);
#endif
		
	}

	public void oknewGameTapped(){
		newGame.SetActive(false);
		//StartCoroutine(ChangeScene("Game"));
#if UNITY_ANDROID
		Application.OpenURL (newgameLinkAndroid);
#else
		Application.OpenURL(newgameLinkIOS);
#endif
		
	}

	public void closenewmessagetapped(){
		newMessage.SetActive(false);
	}

	public void ButtonNewMessageTapped(){
		newMessage.SetActive (false);

	}

    void SetupDelegates()
    {
        // Listen to all impression-related events
        Chartboost.didInitialize += didInitialize;
        Chartboost.didFailToLoadInterstitial += didFailToLoadInterstitial;
        Chartboost.didDismissInterstitial += didDismissInterstitial;
        Chartboost.didCloseInterstitial += didCloseInterstitial;
        Chartboost.didClickInterstitial += didClickInterstitial;
        Chartboost.didCacheInterstitial += didCacheInterstitial;
        Chartboost.shouldDisplayInterstitial += shouldDisplayInterstitial;
        Chartboost.didDisplayInterstitial += didDisplayInterstitial;
        Chartboost.didFailToRecordClick += didFailToRecordClick;
        Chartboost.didFailToLoadRewardedVideo += didFailToLoadRewardedVideo;
        Chartboost.didDismissRewardedVideo += didDismissRewardedVideo;
        Chartboost.didCloseRewardedVideo += didCloseRewardedVideo;
        Chartboost.didClickRewardedVideo += didClickRewardedVideo;
        Chartboost.didCacheRewardedVideo += didCacheRewardedVideo;
        Chartboost.shouldDisplayRewardedVideo += shouldDisplayRewardedVideo;
        Chartboost.didCompleteRewardedVideo += didCompleteRewardedVideo;
        Chartboost.didDisplayRewardedVideo += didDisplayRewardedVideo;
        Chartboost.didPauseClickForConfirmation += didPauseClickForConfirmation;
        Chartboost.willDisplayVideo += willDisplayVideo;
#if UNITY_IPHONE
        Chartboost.didCompleteAppStoreSheetFlow += didCompleteAppStoreSheetFlow;
#endif
    }
    void OnDisable() {
        // Remove event handlers
        Chartboost.didInitialize -= didInitialize;
        Chartboost.didFailToLoadInterstitial -= didFailToLoadInterstitial;
        Chartboost.didDismissInterstitial -= didDismissInterstitial;
        Chartboost.didCloseInterstitial -= didCloseInterstitial;
        Chartboost.didClickInterstitial -= didClickInterstitial;
        Chartboost.didCacheInterstitial -= didCacheInterstitial;
        Chartboost.shouldDisplayInterstitial -= shouldDisplayInterstitial;
        Chartboost.didDisplayInterstitial -= didDisplayInterstitial;
        Chartboost.didFailToRecordClick -= didFailToRecordClick;
        Chartboost.didFailToLoadRewardedVideo -= didFailToLoadRewardedVideo;
        Chartboost.didDismissRewardedVideo -= didDismissRewardedVideo;
        Chartboost.didCloseRewardedVideo -= didCloseRewardedVideo;
        Chartboost.didClickRewardedVideo -= didClickRewardedVideo;
        Chartboost.didCacheRewardedVideo -= didCacheRewardedVideo;
        Chartboost.shouldDisplayRewardedVideo -= shouldDisplayRewardedVideo;
        Chartboost.didCompleteRewardedVideo -= didCompleteRewardedVideo;
        Chartboost.didDisplayRewardedVideo -= didDisplayRewardedVideo;
        Chartboost.didPauseClickForConfirmation -= didPauseClickForConfirmation;
        Chartboost.willDisplayVideo -= willDisplayVideo;
#if UNITY_IPHONE
        Chartboost.didCompleteAppStoreSheetFlow -= didCompleteAppStoreSheetFlow;
#endif




        
    }


    void didInitialize(bool status)
    {
        Debug.Log(string.Format("didInitialize: {0}", status));

    }

    void didFailToLoadInterstitial(CBLocation location, CBImpressionError error)
    {
        Debug.Log(string.Format("didFailToLoadInterstitial: {0} at location {1}", error, location));
    }

    void didDismissInterstitial(CBLocation location)
    {
        Debug.Log("didDismissInterstitial: " + location);
    }

    void didCloseInterstitial(CBLocation location)
    {
        Debug.Log("didCloseInterstitial: " + location);
    }

    void didClickInterstitial(CBLocation location)
    {
        Debug.Log("didClickInterstitial: " + location);
    }

    void didCacheInterstitial(CBLocation location)
    {
        Debug.Log("didCacheInterstitial: " + location);
    }

    bool shouldDisplayInterstitial(CBLocation location)
    {
        // return true if you want to allow the interstitial to be displayed
        Debug.Log("shouldDisplayInterstitial @" + location + " : " + showInterstitial);
        return showInterstitial;
    }

    void didDisplayInterstitial(CBLocation location)
    {
        Debug.Log("didDisplayInterstitial: " + location);
    }

    void didFailToRecordClick(CBLocation location, CBClickError error)
    {
        Debug.Log(string.Format("didFailToRecordClick: {0} at location: {1}", error, location));
    }

    void didFailToLoadRewardedVideo(CBLocation location, CBImpressionError error)
    {
        Debug.Log(string.Format("didFailToLoadRewardedVideo: {0} at location {1}", error, location));
    }

    void didDismissRewardedVideo(CBLocation location)
    {
        Debug.Log("didDismissRewardedVideo: " + location);
    }

    void didCloseRewardedVideo(CBLocation location)
    {
        Debug.Log("didCloseRewardedVideo: " + location);
    }

    void didClickRewardedVideo(CBLocation location)
    {
        Debug.Log("didClickRewardedVideo: " + location);
    }

    void didCacheRewardedVideo(CBLocation location)
    {
        Debug.Log("didCacheRewardedVideo: " + location);
    }

    bool shouldDisplayRewardedVideo(CBLocation location)
    {
        Debug.Log("shouldDisplayRewardedVideo @" + location + " : " + showRewardedVideo);
        return showRewardedVideo;
    }

    void didCompleteRewardedVideo(CBLocation location, int reward)
    {
        Debug.Log(string.Format("didCompleteRewardedVideo: reward {0} at location {1}", reward, location));

    }

    void didDisplayRewardedVideo(CBLocation location)
    {
        Debug.Log("didDisplayRewardedVideo: " + location);
    }

    void didPauseClickForConfirmation()
    {
#if UNITY_IPHONE
        Debug.Log("didPauseClickForConfirmation called");
#endif
    }

    void willDisplayVideo(CBLocation location)
    {
        Debug.Log("willDisplayVideo: " + location);
    }

#if UNITY_IPHONE
    void didCompleteAppStoreSheetFlow() {
        Debug.Log("didCompleteAppStoreSheetFlow");
    }
#endif

#region Interstitial callback handlers

    public void HandleBannerAdLoaded(object sender, EventArgs args)
    {

        Debug.Log("HandleBannerAdLoaded event received.");
    }

    public void HandleBannerAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {

        Debug.Log("HandleBannerAdFailedToLoad event received with message: " + args.Message);
        //Chartboost.showInterstitial (CBLocation.Default);
    }

    public void HandleBannerAdOpened(object sender, EventArgs args)
    {
        Debug.Log("HandleBannerAdOpened event received");
    }

    void HandleBannerAdClosing(object sender, EventArgs args)

    {
        Debug.Log("HandleBannerAdClosing event received");
    }

    public void HandleBannerAdClosed(object sender, EventArgs args)
    {
        Debug.Log("HandleBannerAdClosed event received");
    }

    public void HandleBannerAdLeftApplication(object sender, EventArgs args)
    {
        Debug.Log("HandleBannerAdLeftApplication event received");
    }
#endregion
#region Interstitial callback handlers

    public void HandleInterstitialLoaded(object sender, EventArgs args)
    {
        Debug.Log("HandleInterstitialLoaded event received.");
    }

    public void HandleInterstitialLoadedAndShow(object sender, EventArgs args)
    {
        //ShowInterstitial((InterstitialAd)sender);
        Debug.Log("HandleInterstitialLoaded event received.");
    }

    public void HandleInterstitialFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        Debug.Log("HandleInterstitialFailedToLoad event received with message: " + args.Message);

        Chartboost.showInterstitial(CBLocation.Default);
    }

    public void HandleInterstitialOpened(object sender, EventArgs args)
    {
        Debug.Log("HandleInterstitialOpened event received");
    }

    void HandleInterstitialClosing(object sender, EventArgs args)
    {
        Debug.Log("HandleInterstitialClosing event received");
    }

    public void HandleInterstitialClosed(object sender, EventArgs args)
    {
        Debug.Log("HandleInterstitialClosed event received");
        //  RequestInterstitial(false);
    }

    public void HandleInterstitialLeftApplication(object sender, EventArgs args)
    {
        Debug.Log("HandleInterstitialLeftApplication event received");
    }

#endregion

    public void HandleRewardBasedVideoLoaded(object sender, EventArgs args)
    {
        MonoBehaviour.print("HandleRewardBasedVideoLoaded event received");
    }

    public void HandleRewardBasedVideoFailedToLoad(object sender, AdFailedToLoadEventArgs args)
    {
        Debug.Log(
            "HandleRewardBasedVideoFailedToLoad event received with message: "
            + args.Message);
    }

    public void HandleRewardBasedVideoOpened(object sender, EventArgs args)
    {
        Debug.Log("HandleRewardBasedVideoOpened event received");
    }

    public void HandleRewardBasedVideoStarted(object sender, EventArgs args)
    {
        Debug.Log("HandleRewardBasedVideoStarted event received");
    }

    public void HandleRewardBasedVideoClosed(object sender, EventArgs args)
    {
        Debug.Log("HandleRewardBasedVideoClosed event received");
    }

    public void HandleRewardBasedVideoRewarded(object sender, Reward args)
    {

    }

    public void HandleRewardBasedVideoLeftApplication(object sender, EventArgs args)
    {
        Debug.Log("HandleRewardBasedVideoLeftApplication event received");
    }


}
