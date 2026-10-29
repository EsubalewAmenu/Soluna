using System;
using System.Collections.Concurrent;
using System.Collections;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.UI;
#endif

namespace Soluna
{
    public enum RewardPlacement { Hint }
    /// <summary>One process-wide owner. Native callbacks are marshalled onto Unity's main thread.</summary>
    public sealed class SolunaAds : MonoBehaviour
    {
        static SolunaAds instance;
        public static SolunaAds Instance { get { if(instance==null){var go=new GameObject("Soluna Ads");instance=go.AddComponent<SolunaAds>();if(Application.isPlaying)DontDestroyOnLoad(go);}return instance;} }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void ResetStatic()=>instance=null;
        readonly ConcurrentQueue<Action> callbacks=new ConcurrentQueue<Action>();
        SolunaAdsConfig settings;BannerView banner;InterstitialAd interstitial;readonly RewardedAd[] rewards=new RewardedAd[1];
        readonly bool[] loadingReward=new bool[1];readonly float[] rewardRetry=new float[1],rewardLoaded=new float[1];
        bool initialized,sdkReady,initializing,loadingInterstitial,wantsBanner,bannerVisible,bannerLoaded,busy,oldAudioPause;
        float interstitialRetry,bannerRetry,interstitialLoaded,consentRetry;
        int bannerWidth;float bannerPixels;
        public bool Busy=>busy;
        public int CurrentLevel {get;private set;}
        SolunaCompletionCadence cadence;
        public double LastFullscreenAt=>cadence==null?0:cadence.LastFullscreenAt;
        public int CompletionsSinceFullscreen=>cadence==null?0:cadence.CompletedSinceFullscreen;
        public string LastAdStatus {get;private set;}="Starting";
        void AdStatus(string text){LastAdStatus=text;Debug.Log("Soluna ads: "+text);}
        public int Credits=>SolunaHintWallet.Credits;
        public float BannerPixels=>wantsBanner&&bannerVisible&&!busy?bannerPixels:0;
        public float BannerReservedPixels=>BannerPixels>0?BannerPixels+Mathf.Max(0,Screen.height-Screen.safeArea.yMax):0;
        public bool PrivacyRequired=>ConsentInformation.PrivacyOptionsRequirementStatus==PrivacyOptionsRequirementStatus.Required;
        public event Action Changed;
#if UNITY_EDITOR
        public bool SimulateUnavailable {get;set;}
        Action<bool> editorReward;Action editorClosed;bool editorInterstitial;
        public bool EditorRewardPending=>editorReward!=null;
        GameObject editorOverlay;Text editorAdTitle;Button editorEarnButton,editorCloseButton;
#endif
        void Awake()
        {
            settings=SolunaAdsConfig.Load();cadence=new SolunaCompletionCadence(Time.realtimeSinceStartupAsDouble);
#if UNITY_EDITOR
            initialized=sdkReady=true;
#endif
        }
        public void RetryAfterConnection()
        {
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            interstitialRetry=bannerRetry=consentRetry=0;
            for(int i=0;i<rewardRetry.Length;i++)rewardRetry[i]=0;
#endif
        }
        public void Enter(int level)
        {
            if(settings==null)settings=SolunaAdsConfig.Load();
            CurrentLevel=level;SetBanner(SolunaAdPolicy.BannerEligible(level));
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            if(SolunaAdPolicy.BannerEligible(level)&&!initialized&&!initializing)GatherConsent();
#endif
        }
        void Main(Action action)=>callbacks.Enqueue(action);
        void GatherConsent()
        {
#if UNITY_IOS && !UNITY_EDITOR
            if(trackingPending)return;
#endif
            if(initializing)return;initializing=true;
            ConsentInformation.Update(new ConsentRequestParameters{TagForUnderAgeOfConsent=settings.underAgeOfConsent},error=>Main(()=>{
                if(error!=null){initializing=false;consentRetry=Time.unscaledTime+60;InitializeIfAllowed();return;}
                BeginFullScreen();ConsentForm.LoadAndShowConsentFormIfRequired(formError=>Main(()=>{EndFullScreen();initializing=false;consentRetry=Time.unscaledTime+60;InitializeIfAllowed();Changed?.Invoke();}));
            }));
        }
#if UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SolunaRequestTracking();
        [System.Runtime.InteropServices.DllImport("__Internal")]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.I1)]
        static extern bool SolunaTrackingComplete();
        bool trackingPending,trackingChecked;
        IEnumerator RequestTrackingBeforeAds()
        {
            trackingPending=true;
            // Consent forms and permission prompts must finish before presenting ATT.
            yield return new WaitUntil(()=>Application.isFocused&&!busy);
            yield return null;
            SolunaRequestTracking();
            yield return new WaitUntil(SolunaTrackingComplete);
            trackingChecked=true;trackingPending=false;InitializeIfAllowed();
        }
#endif
        void InitializeIfAllowed()
        {
            if(initialized||!ConsentInformation.CanRequestAds())return;
#if UNITY_IOS && !UNITY_EDITOR
            if(!trackingChecked&&!settings.childDirected&&!settings.underAgeOfConsent)
            {if(!trackingPending)StartCoroutine(RequestTrackingBeforeAds());return;}
#endif
            MobileAds.SetRequestConfiguration(new RequestConfiguration{
                AgeRestrictedTreatment=settings.childDirected?AgeRestrictedTreatment.Child:settings.underAgeOfConsent?AgeRestrictedTreatment.Teen:AgeRestrictedTreatment.Unspecified,
                MaxAdContentRating=MaxAdContentRating.G});
            initialized=true;MobileAds.Initialize(status=>Main(()=>{if(status==null){initialized=false;return;}sdkReady=true;LoadInterstitial();LoadReward(0);RefreshBanner();}));
        }
        public void ShowPrivacyOptions(Action<string> done)
        {
#if UNITY_IOS && !UNITY_EDITOR
            if(trackingPending){done?.Invoke("Please finish the tracking permission choice first.");return;}
#endif
            if(busy){done?.Invoke("Please close the current ad first.");return;}
            if(!PrivacyRequired){done?.Invoke("No privacy form is required right now.");return;}
            BeginFullScreen();ConsentForm.ShowPrivacyOptionsForm(error=>Main(()=>{
                banner?.Destroy();banner=null;bannerVisible=bannerLoaded=false;interstitial?.Destroy();interstitial=null;
                for(int i=0;i<1;i++){rewards[i]?.Destroy();rewards[i]=null;}
                initialized=sdkReady=false;EndFullScreen();InitializeIfAllowed();done?.Invoke(error==null?"Privacy choices updated.":"Privacy form is unavailable. Please try again.");
            }));
        }
        void Update()
        {
            while(callbacks.TryDequeue(out var action))action();
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
            if(!SolunaAdPolicy.BannerEligible(CurrentLevel))return;
            if(!initialized){
#if UNITY_IOS && !UNITY_EDITOR
                if(trackingPending)return;
#endif
                if(!initializing&&Time.unscaledTime>=consentRetry)GatherConsent();return;}
            if(!sdkReady||!ConsentInformation.CanRequestAds())return;
            if(interstitial!=null&&Time.unscaledTime-interstitialLoaded>3300){interstitial.Destroy();interstitial=null;}
            if(interstitial==null&&!loadingInterstitial&&Time.unscaledTime>=interstitialRetry)LoadInterstitial();
            for(int i=0;i<1;i++){if(rewards[i]!=null&&Time.unscaledTime-rewardLoaded[i]>3300){rewards[i].Destroy();rewards[i]=null;}if(rewards[i]==null&&!loadingReward[i]&&Time.unscaledTime>=rewardRetry[i])LoadReward(i);}
            if(wantsBanner&&!busy&&(banner==null||bannerWidth!=Screen.width)&&Time.unscaledTime>=bannerRetry)RefreshBanner();
#endif
        }
        public void SetBanner(bool visible){visible=visible&&SolunaAdPolicy.BannerEligible(CurrentLevel);if(wantsBanner==visible)return;wantsBanner=visible;RefreshBanner();}
        void RefreshBanner()
        {
#if UNITY_EDITOR
            bannerVisible=wantsBanner;bannerPixels=Screen.height*.075f;Changed?.Invoke();return;
#else
            if(!wantsBanner||busy){banner?.Hide();bannerVisible=false;Changed?.Invoke();return;}
            if(!sdkReady||!ConsentInformation.CanRequestAds())return;
            if(banner!=null&&bannerWidth==Screen.width){if(bannerLoaded)banner.Show();bannerVisible=bannerLoaded;Changed?.Invoke();return;}
            banner?.Destroy();bannerLoaded=bannerVisible=false;bannerWidth=Screen.width;
            // Use the safe width in dp, matching Google's adaptive-banner sample
            // and accounting for display cutouts instead of the full display.
            int safeWidth=MobileAds.Utils.GetDeviceSafeWidth();
            if(safeWidth<=0){banner=null;bannerVisible=false;bannerRetry=Time.unscaledTime+5;Debug.LogWarning("Soluna banner: safe width is unavailable; retrying.");Changed?.Invoke();return;}
            var size=AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(safeWidth);
            Debug.Log("Soluna banner: requesting adaptive banner, width="+safeWidth+"dp.");
            banner=new BannerView(settings.Unit(0),size,AdPosition.Top);var current=banner;
            current.OnBannerAdLoaded+=()=>Main(()=>{if(banner!=current)return;bannerLoaded=true;bannerPixels=current.GetHeightInPixels();bannerVisible=wantsBanner&&!busy;if(bannerVisible)current.Show();else current.Hide();Debug.Log("Soluna banner: loaded, height="+bannerPixels+"px, visible="+bannerVisible+".");Changed?.Invoke();});
            current.OnBannerAdLoadFailed+=error=>Main(()=>{if(banner!=current)return;Debug.LogWarning("Soluna banner: load failed; retry in 60 seconds. "+error);current.Destroy();banner=null;bannerVisible=bannerLoaded=false;bannerRetry=Time.unscaledTime+60;Changed?.Invoke();});
            current.OnAdFullScreenContentOpened+=()=>Main(BeginFullScreen);
            current.OnAdFullScreenContentClosed+=()=>Main(EndFullScreen);
            current.LoadAd(new AdRequest());
#endif
        }
        void LoadInterstitial()
        {
            if(loadingInterstitial||!sdkReady||!ConsentInformation.CanRequestAds()||interstitial!=null)return;loadingInterstitial=true;AdStatus("Preloading completion ad");
            InterstitialAd.Load(settings.Unit(1),new AdRequest(),(ad,error)=>Main(()=>{loadingInterstitial=false;interstitialRetry=Time.unscaledTime+60;if(this==null){ad?.Destroy();return;}if(error!=null||ad==null){ad?.Destroy();AdStatus("Completion ad load failed; retry in 60 seconds. "+error);return;}interstitial=ad;interstitialLoaded=Time.unscaledTime;AdStatus("Completion ad ready");}));
        }
        void LoadReward(int slot)
        {
            if(loadingReward[slot]||!sdkReady||!ConsentInformation.CanRequestAds()||!SolunaAdPolicy.Eligible(CurrentLevel))return;loadingReward[slot]=true;
            RewardedAd.Load(settings.Unit(2),new AdRequest(),(ad,error)=>Main(()=>{loadingReward[slot]=false;rewardRetry[slot]=Time.unscaledTime+60;if(error!=null||ad==null){ad?.Destroy();return;}rewards[slot]=ad;rewardLoaded[slot]=Time.unscaledTime;Changed?.Invoke();}));
        }
        public bool RewardReady(RewardPlacement placement)
        {
#if UNITY_EDITOR
            return SolunaAdPolicy.Eligible(CurrentLevel)&&!busy&&!SimulateUnavailable;
#else
            return SolunaAdPolicy.Eligible(CurrentLevel)&&!busy&&sdkReady&&ConsentInformation.CanRequestAds()&&rewards[(int)placement]!=null&&rewards[(int)placement].CanShowAd();
#endif
        }
        public bool ShowReward(RewardPlacement placement,Action<bool> done)
        {
            if(!RewardReady(placement))return false;
            bool granted=false,finished=false,shown=false;
            Action grant=()=>{if(granted)return;granted=true;SolunaHintWallet.GrantReward();Changed?.Invoke();};
            Action finish=()=>{if(finished)return;finished=true;cadence.FullscreenClosed(Time.realtimeSinceStartupAsDouble,shown);EndFullScreen();done?.Invoke(granted);};
            BeginFullScreen();
#if UNITY_EDITOR
            editorReward=earned=>{shown=true;if(earned)grant();finish();};ShowEditorAd();
#else
            int slot=(int)placement;var ad=rewards[slot];rewards[slot]=null;
            ad.OnAdFullScreenContentOpened+=()=>Main(()=>shown=true);
            ad.OnAdFullScreenContentClosed+=()=>Main(()=>{shown=true;finish();ad.Destroy();LoadReward(slot);});
            ad.OnAdFullScreenContentFailed+=error=>Main(()=>{finish();ad.Destroy();LoadReward(slot);});
            try{ad.Show(reward=>Main(grant));}catch(Exception error){AdStatus("Rewarded ad failed to open. "+error.Message);finish();ad.Destroy();LoadReward(slot);}
#endif
            return true;
        }
        public void ShowCompletion(int level,Action closed)
        {
            if(level!=CurrentLevel){closed?.Invoke();return;}
            cadence.RecordCompletion();
            if(!SolunaAdPolicy.CanShowCompletion(level,busy,true,Time.realtimeSinceStartupAsDouble,LastFullscreenAt,false,CompletionsSinceFullscreen))
            {AdStatus("Completion ad not due; wins="+CompletionsSinceFullscreen);closed?.Invoke();return;}
#if UNITY_EDITOR
            if(SimulateUnavailable){AdStatus("Completion ad unavailable; retry next completion");closed?.Invoke();return;}
            BeginFullScreen();editorInterstitial=true;editorClosed=()=>{cadence.FullscreenClosed(Time.realtimeSinceStartupAsDouble,true);closed?.Invoke();};ShowEditorAd();
#else
            if(!sdkReady||!ConsentInformation.CanRequestAds()||interstitial==null||!interstitial.CanShowAd())
            {AdStatus("Completion ad unavailable; opportunity stays due for next completion");if(interstitial!=null){interstitial.Destroy();interstitial=null;}if(Time.unscaledTime>=interstitialRetry)LoadInterstitial();closed?.Invoke();return;}
            var ad=interstitial;interstitial=null;bool finished=false,shown=false;BeginFullScreen();
            Action finish=()=>{if(finished)return;finished=true;cadence.FullscreenClosed(Time.realtimeSinceStartupAsDouble,shown);EndFullScreen();ad.Destroy();LoadInterstitial();closed?.Invoke();};
            ad.OnAdFullScreenContentOpened+=()=>Main(()=>{shown=true;AdStatus("Completion ad opened");});
            ad.OnAdFullScreenContentClosed+=()=>Main(()=>{shown=true;finish();});
            ad.OnAdFullScreenContentFailed+=error=>Main(()=>{AdStatus("Completion ad failed to open; opportunity stays due. "+error);finish();});
            try{ad.Show();}catch(Exception error){AdStatus("Completion ad failed to open; retry next completion. "+error.Message);finish();}
#endif
        }

        void BeginFullScreen(){if(busy)return;busy=true;oldAudioPause=AudioListener.pause;AudioListener.pause=true;banner?.Hide();Changed?.Invoke();}
        void EndFullScreen(){busy=false;AudioListener.pause=oldAudioPause;RefreshBanner();Changed?.Invoke();}
#if UNITY_EDITOR
        public void FinishEditorAd(bool earned)
        {
            var reward=editorReward;var closed=editorClosed;
            editorReward=null;editorClosed=null;editorInterstitial=false;
            if(editorOverlay!=null)editorOverlay.SetActive(false);
            if(reward!=null)reward(earned);else if(busy){EndFullScreen();closed?.Invoke();}
        }
        // Device Simulator forwards touches to the EventSystem. Use the same UI input
        // path as gameplay rather than an IMGUI window with editor mouse coordinates.
        void ShowEditorAd()
        {
            if(editorOverlay==null)
            {
                editorOverlay=new GameObject("Editor test ad",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
                if(Application.isPlaying)DontDestroyOnLoad(editorOverlay);
                var canvas=editorOverlay.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32760;
                var scaler=editorOverlay.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution=new Vector2(1000,1600);scaler.matchWidthOrHeight=.5f;
                var backdrop=EditorRect("Ad input blocker",editorOverlay.transform,Vector2.zero,Vector2.zero);
                backdrop.anchorMin=Vector2.zero;backdrop.anchorMax=Vector2.one;backdrop.offsetMin=backdrop.offsetMax=Vector2.zero;
                backdrop.gameObject.AddComponent<Image>().color=new Color(0,0,0,.85f);
                var panel=EditorRect("Test ad panel",backdrop,new Vector2(800,460),Vector2.zero);
                panel.gameObject.AddComponent<Image>().color=new Color(.98f,.97f,.94f);
                editorAdTitle=EditorText("Ad title",panel,"",30,new Vector2(740,60),new Vector2(0,155));
                EditorText("Ad explanation",panel,"Editor simulation. No real ad impression or revenue.",25,new Vector2(720,80),new Vector2(0,70));
                editorEarnButton=EditorButton("Complete test ad and earn reward",panel,new Vector2(0,-40),()=>FinishEditorAd(true));
                editorCloseButton=EditorButton("Close test ad",panel,new Vector2(0,-145),()=>FinishEditorAd(false));
            }
            editorAdTitle.text=editorInterstitial?"TEST INTERSTITIAL":"TEST REWARDED AD";
            editorEarnButton.gameObject.SetActive(editorReward!=null);
            editorCloseButton.GetComponentInChildren<Text>().text=editorInterstitial?"Close test ad":"Close without reward";
            editorOverlay.SetActive(true);
        }
        static RectTransform EditorRect(string name,Transform parent,Vector2 size,Vector2 position)
        {
            var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();rect.SetParent(parent,false);
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);rect.sizeDelta=size;rect.anchoredPosition=position;return rect;
        }
        static Text EditorText(string name,Transform parent,string value,int size,Vector2 dimensions,Vector2 position)
        {
            var text=EditorRect(name,parent,dimensions,position).gameObject.AddComponent<Text>();
            text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.text=value;text.fontSize=size;
            text.alignment=TextAnchor.MiddleCenter;text.color=new Color(.15f,.12f,.21f);text.raycastTarget=false;return text;
        }
        static Button EditorButton(string label,Transform parent,Vector2 position,UnityEngine.Events.UnityAction action)
        {
            var rect=EditorRect(label+" button",parent,new Vector2(720,85),position);
            var image=rect.gameObject.AddComponent<Image>();image.color=Color.white;
            var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=image;button.onClick.AddListener(action);
            EditorText("Button label",rect,label,26,new Vector2(690,80),Vector2.zero);return button;
        }
#endif
        void OnDestroy(){
#if UNITY_EDITOR
            if(editorOverlay!=null){if(Application.isPlaying)Destroy(editorOverlay);else DestroyImmediate(editorOverlay);}
#endif
            banner?.Destroy();interstitial?.Destroy();foreach(var ad in rewards)ad?.Destroy();if(busy)AudioListener.pause=oldAudioPause;if(instance==this)instance=null;}
    }
}
