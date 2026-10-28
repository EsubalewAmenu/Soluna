using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Soluna
{
    public sealed partial class SolunaGame : MonoBehaviour
    {
        private static readonly Color Ink = new Color(.18f, .15f, .26f);
        private static readonly Color Paper = new Color(.98f, .97f, .94f);
        private static readonly Color Accent = new Color(.40f, .28f, .67f);
        public static int SelectedLevel { get; private set; } = 1;
        public SolunaPuzzle Puzzle { get; private set; }
        public static DateTime? SelectedDailyDate {get;private set;}
        public bool IsDaily=>SelectedDailyDate.HasValue;
        private int AdLevel=>IsDaily?5:SelectedLevel;
        private SolunaFeedback presentation;
        private readonly System.Collections.Generic.HashSet<int> hintErrors=new System.Collections.Generic.HashSet<int>();
        private RectTransform safe, page, canvasRect;
        private bool landingLayout;
        private Text status, message;
        private Image[] cellImages;
        private Text[] marks;
        private CelestialGraphic[] symbols;
        private Outline[] outlines;
        private GameObject[] guideFrames;
        private Button undo, next, privacy, watchReward;
        private SolunaAds ads;
        private SolunaBoardDrag dragBoard;
        private RectTransform bannerStrip;
        private CanvasGroup pageInput;
        private GameObject creditOverlay;
        private Text creditText;
        private float lastBannerPixels;
        private int paidHintCell=-1;
        private string paidHintText, paidHintBoard;
        private Button[] cellButtons;
        private bool awarded,completionPending;
        private int hintCell = -1;
        private SolunaPuzzle.HintGroup activeHintGroup;
        private int[] activeHintBoard;
        private readonly System.Collections.Generic.HashSet<int> hintGroupCells=new System.Collections.Generic.HashSet<int>();
        private bool ShowRemainingGroup()
        {
            hintGroupCells.Clear();
            if(activeHintGroup==null||activeHintBoard==null||!activeHintBoard.SequenceEqual(Puzzle.Cells))
            {activeHintGroup=null;activeHintBoard=null;hintCell=-1;return false;}
            if(activeHintGroup.Cells.Length>0)hintCell=activeHintGroup.Cells[0];
            return activeHintGroup.Cells.Length>0;
        }
        private Rect lastSafe;
        private Vector2 lastScreen;
        public const string SavePrefix = "Soluna.v1.";
        private const string Prefix = SavePrefix;

        public static bool Completed(int id) => PlayerPrefs.GetInt(Prefix + "Complete." + id, 0) == 1;
        public static bool Unlocked(int id) => id >= 1 && id <= SolunaCampaign.Levels.Length && (id == 1 || Completed(id - 1));
        public static int CurrentLevel => SolunaCampaign.Levels.LastOrDefault(l=>Unlocked(l.id)&&!Completed(l.id))?.id
            ?? SolunaCampaign.Levels.Last(l=>Unlocked(l.id)).id;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            SelectedDailyDate=null;
            SelectedLevel = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Selected", 1), 1, Mathf.Max(1, SolunaCampaign.Levels.Length));
            if (!Unlocked(SelectedLevel)) SelectedLevel = 1;
            Screen.orientation = ScreenOrientation.Portrait;
            SceneManager.sceneLoaded -= OpenScene; SceneManager.sceneLoaded += OpenScene;
        }
        private static void OpenScene(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "Landing_Page" && scene.name != "Gameplay") return;
            if (EventSystem.current == null)
            {
                var events = new GameObject("Soluna Events", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                events.AddComponent<InputSystemUIInputModule>();
#else
                events.AddComponent<StandaloneInputModule>();
#endif
            }
            new GameObject("Soluna").AddComponent<SolunaGame>().Build(scene.name == "Gameplay");
        }
        public void Build(bool gameplay)
        {
            landingLayout=!gameplay;
            presentation=gameObject.AddComponent<SolunaFeedback>();
            var root = new GameObject("Soluna Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1000,1600); scaler.matchWidthOrHeight = .5f;
            canvasRect = root.GetComponent<RectTransform>();
            root.AddComponent<Image>().color = Paper;
            safe = Box("Safe area", canvasRect, Vector2.zero, Vector2.zero);
            page = Box("Page", safe, new Vector2(1000,1600), Vector2.zero);
            Canvas.ForceUpdateCanvases(); Layout();
            pageInput=page.gameObject.AddComponent<CanvasGroup>();
            ads=SolunaAds.Instance;ads.Changed+=AdsChanged;ads.Enter(gameplay?AdLevel:0);
            bannerStrip=Box("Ad strip",canvasRect,Vector2.zero,Vector2.zero);
            bannerStrip.gameObject.AddComponent<Image>().color=Paper;
            bannerStrip.anchorMin=new Vector2(0,1);bannerStrip.anchorMax=Vector2.one;bannerStrip.pivot=new Vector2(.5f,1);
#if UNITY_EDITOR
            var bannerLabel=Label("TEST BANNER · Editor simulation",bannerStrip,20,new Vector2(900,60),Vector2.zero,Ink);
            bannerLabel.rectTransform.anchorMin=Vector2.zero;bannerLabel.rectTransform.anchorMax=Vector2.one;
            bannerLabel.rectTransform.offsetMin=bannerLabel.rectTransform.offsetMax=Vector2.zero;
#endif
            if (gameplay) BuildPuzzle(); else BuildLanding();
            privacy=MakeButton("Ad privacy",new Vector2(200,50),new Vector2(320,gameplay?-755:page.rect.height/2-185),()=>ads.ShowPrivacyOptions(text=>{if(message!=null)message.text=text;}),Color.white);
            MakeButton("Settings",new Vector2(190,68),new Vector2(gameplay?335:-335,gameplay?705:page.rect.height/2-185),ShowSettings,Color.white);
            AdsChanged();
            if(!gameplay&&Application.isPlaying)MaybeOfferReminders();
        }
        private void Update()
        {
            TickLevelTimer(Time.unscaledDeltaTime);
            RefreshDailyDate();
            RefreshReminderSettings();
            if(SolunaReminders.HasDailyOpenRequest&&!completionPending&&ads!=null&&!ads.Busy)
            {
                SolunaReminders.ConsumeDailyOpenRequest();
                if(!IsDaily||SelectedDailyDate!=DateTime.Today)OpenDaily();
            }
            if (lastSafe != Screen.safeArea || lastScreen != new Vector2(Screen.width,Screen.height) || (ads!=null&&lastBannerPixels!=ads.BannerReservedPixels)) Layout();
        }
        private void Layout()
        {
            LayoutForViewport(new Vector2(Screen.width,Screen.height),Screen.safeArea,ads==null?0:ads.BannerReservedPixels);
        }
        private void LayoutForViewport(Vector2 screen,Rect safeArea,float bannerPixels)
        {
            lastSafe=safeArea;lastScreen=screen;
            if(screen.x<=0||screen.y<=0)return;
            var usable=safeArea;lastBannerPixels=bannerPixels;
            if(bannerPixels>0)usable.yMax=Mathf.Min(usable.yMax,screen.y-bannerPixels);
            safe.anchorMin=usable.position/screen;safe.anchorMax=(usable.position+usable.size)/screen;
            if(bannerStrip!=null)
            {
                bannerStrip.sizeDelta=new Vector2(0,bannerPixels*canvasRect.rect.height/screen.y);
                bannerStrip.anchoredPosition=Vector2.zero;bannerStrip.gameObject.SetActive(bannerPixels>0);
            }
            safe.offsetMin=safe.offsetMax=Vector2.zero;Canvas.ForceUpdateCanvases();
            if(landingLayout)
            {
                float scale=safe.rect.width/1000f;page.localScale=Vector3.one*scale;
                page.sizeDelta=new Vector2(1000,Mathf.Max(1100,safe.rect.height/scale));
                if(levelViewport!=null)LayoutLanding();
            }
            else page.localScale=Vector3.one*Mathf.Min(safe.rect.width/1000,safe.rect.height/1600);
        }
        public void OpenLevel(int id)
        {
            if (!Unlocked(id) || completionPending || (ads!=null&&ads.Busy)) return;
            Save();SelectedDailyDate=null; SelectedLevel = id; PlayerPrefs.SetInt(Prefix + "Selected",id); PlayerPrefs.Save();
            SceneManager.LoadScene("Gameplay");
        }
        private void Home() { if(completionPending||ads!=null&&ads.Busy)return;Save();SelectedDailyDate=null; SceneManager.LoadScene("Landing_Page"); }
        public void OpenDaily()
        {
            if(ads!=null&&ads.Busy)return;
            Save();SelectedDailyDate=DateTime.Today;SceneManager.LoadScene("Gameplay");
        }
        public static SolunaPuzzle LoadBoard(int id)
        {
            var puzzle=new SolunaPuzzle(SolunaCampaign.Levels[id-1]);
            if(Completed(id))
            {
                PlayerPrefs.DeleteKey(Prefix+"Board."+id);SolunaMastery.BeginReplay(id);SolunaLevelTime.Replay(SolunaLevelTime.Key(id));return puzzle;
            }
            try
            {
                var saved=JsonUtility.FromJson<SolunaBoardState>(PlayerPrefs.GetString(Prefix+"Board."+id,"{}"));
                if(saved!=null)puzzle.Restore(saved);
            }
            catch(ArgumentException){PlayerPrefs.DeleteKey(Prefix+"Board."+id);}
            return puzzle;
        }
        private void BuildPuzzle()
        {
            if (!IsDaily&&!Unlocked(SelectedLevel)) SelectedLevel = 1;
            Puzzle=IsDaily?SolunaDaily.Load(SelectedDailyDate.Value):LoadBoard(SelectedLevel);
            StartLevelTimer();
            MakeButton("‹  Home",new Vector2(190,68),new Vector2(-335,705),Home,Color.white);
            Label("SOLUNA",page,29,new Vector2(400,45),new Vector2(0,715),Accent);
            Label("SUN & MOON LOGIC",page,18,new Vector2(400,30),new Vector2(0,680),Accent);
            Label(IsDaily?"DAILY · "+SelectedDailyDate.Value.ToString("dd MMM yyyy"):"LEVEL " + SelectedLevel.ToString("00"),page,23,new Vector2(840,45),new Vector2(0,610),Accent);
            var title=Label(Puzzle.Level.title,page,52,new Vector2(900,80),new Vector2(0,545),Ink);
            title.resizeTextForBestFit=true;title.resizeTextMinSize=32;title.resizeTextMaxSize=52;
            Label("Equal suns & moons in each line\nNo three alike · = same · × different",page,27,new Vector2(900,85),new Vector2(0,450),Ink);
            BuildBoard();
            status = Label("",page,28,new Vector2(900,55),new Vector2(0,-440),Accent);
            message = Label(Puzzle.Level.introduction,page,25,new Vector2(870,120),new Vector2(0,-520),Ink);
            var help=MakeButton("How to play  ›",new Vector2(400,55),new Vector2(0,-610),ShowHowToPlay,Color.white);
            help.GetComponentInChildren<Text>().fontSize=24;
            undo = MakeButton("Undo",new Vector2(260,80),new Vector2(-290,-675),()=>{ dragBoard.Cancel();Puzzle.Undo(); Changed(); },Color.white);
            MakeButton("Clear",new Vector2(260,80),new Vector2(0,-675),()=>{ dragBoard.Cancel();Puzzle.Clear(); awarded=false; Changed(); },Color.white);
            MakeButton("Hint",new Vector2(260,80),new Vector2(290,-675),RequestHint,Color.white);
            next = MakeButton("Level complete · Results",new Vector2(840,65),new Vector2(0,-755),ShowCompletionPopup,Accent);
            next.GetComponentInChildren<Text>().color=Color.white;
            BuildCreditPanel();
            awarded=Puzzle.Solved&&(IsDaily?SolunaDaily.Completed(SelectedDailyDate.Value):Completed(SelectedLevel));
            Changed();
        }
        private void BuildBoard()
        {
            int n=Puzzle.Level.size; float span=800,cell=span/n;
            var board=Box("Board",page,new Vector2(span+8,span+8),new Vector2(0,400-span/2));
            board.gameObject.AddComponent<Image>().color=Ink;
            dragBoard=board.gameObject.AddComponent<SolunaBoardDrag>();
            dragBoard.Configure(Puzzle,span,()=>!ads.Busy&&pageInput.interactable&&!creditOverlay.activeSelf,()=>Changed());
            guideFrames=new GameObject[n*n];cellButtons=new Button[n*n];cellImages=new Image[n*n]; marks=new Text[n*n]; symbols=new CelestialGraphic[n*n]; outlines=new Outline[n*n];
            for(int i=0;i<n*n;i++)
            {
                int index=i,row=i/n,col=i%n;
                var rect=Box("R"+(row+1)+" C"+(col+1),board,new Vector2(cell-3,cell-3),new Vector2(-span/2+cell*(col+.5f),span/2-cell*(row+.5f)));
                cellImages[i]=rect.gameObject.AddComponent<Image>();cellImages[i].color=Paper;
                var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=cellImages[i];button.transition=Selectable.Transition.None;
                cellButtons[i]=button;
                rect.gameObject.AddComponent<SolunaCellDrag>().Board=dragBoard;
                button.onClick.AddListener(()=>{
                    int before=Puzzle.Cells[index];Puzzle.Cycle(index);Changed();
                    if(Puzzle.Cells[index]!=0&&before!=Puzzle.Cells[index]&&!Puzzle.Solved)presentation.Place(symbols[index].rectTransform);
                });
                marks[i]=Label("",rect,n>=8?12:14,new Vector2(cell*.8f,n>=8?16:18),new Vector2(0,-cell*(n>=8?.23f:.27f)),Ink);
                var symbol=Box("Symbol",rect,new Vector2(cell*.63f,cell*.63f),new Vector2(0,cell*(n>=8?.08f:.06f)));
                symbols[i]=symbol.gameObject.AddComponent<CelestialGraphic>();
                if(Puzzle.IsGiven(i))marks[i].text="FIXED";
                outlines[i]=rect.gameObject.AddComponent<Outline>();outlines[i].effectDistance=new Vector2(5,-5);outlines[i].effectColor=new Color(.80f,.12f,.23f);outlines[i].enabled=false;
                var guide=Box("Guide frame",rect,new Vector2(cell-14,cell-14),Vector2.zero);
                guideFrames[i]=guide.gameObject;
                float inset=(cell-14)/2;
                GuideEdge(guide,new Vector2(cell-14,5),new Vector2(0,inset));
                GuideEdge(guide,new Vector2(cell-14,5),new Vector2(0,-inset));
                GuideEdge(guide,new Vector2(5,cell-14),new Vector2(inset,0));
                GuideEdge(guide,new Vector2(5,cell-14),new Vector2(-inset,0));
            }
            // Render link badges after all cells so both horizontal and vertical edges remain visible.
            float badgeSize=n>=8?36:42;
            foreach(var link in Puzzle.Level.links)
            {
                int ar=link.a/n,ac=link.a%n,br=link.b/n,bc=link.b%n;
                var badge=Box("Link "+link.a+" "+link.b,board,new Vector2(badgeSize,badgeSize),new Vector2(-span/2+cell*(ac+bc+1)/2,span/2-cell*(ar+br+1)/2));
                var bg=badge.gameObject.AddComponent<Image>();bg.color=Paper;bg.raycastTarget=false;
                Label(link.same?"=":"×",badge,n>=8?26:30,new Vector2(badgeSize,badgeSize),Vector2.zero,Ink);
            }
        }
        private void GuideEdge(Transform parent,Vector2 size,Vector2 pos)
        {
            var line=Box("Guide line",parent,size,pos).gameObject.AddComponent<Image>();
            line.color=Accent;line.raycastTarget=false;
        }
        private void Changed(string feedback=null)
        {
            hintErrors.Clear();
            string guidance=Puzzle.Guidance(out hintCell);
            string conflict=Puzzle.ConflictExplanation();
            message.text=conflict.Length>0?conflict:feedback==null?guidance:feedback+"\n"+guidance;
            if(Puzzle.Solved)
            {
                if(!awarded)
                {
                    awarded=true;
                    newBestTime=SolunaLevelTime.Complete(timeKey,elapsedSeconds);RefreshTimer();
                    if(IsDaily)SolunaDaily.Complete(SelectedDailyDate.Value);
                    else{SolunaMastery.Complete(SelectedLevel);PlayerPrefs.SetInt(Prefix+"Complete."+SelectedLevel,1);PlayerPrefs.Save();}
                    presentation.Complete(symbols.Where((c,i)=>Puzzle.Cells[i]!=0).Select(c=>c.rectTransform),status.rectTransform);
                    if(Application.isPlaying){completionPending=true;StartCoroutine(CompletionAd());}
                }
                message.text=IsDaily?"Daily puzzle complete · "+SolunaDaily.Streak(DateTime.Today)+" day streak. Come back tomorrow!":SelectedLevel<SolunaCampaign.Levels.Length?
                    "Beautifully solved. Your next puzzle is ready.":"All "+SolunaCampaign.Levels.Length+" available puzzles complete! More levels are planned.";
            }
            ShowRemainingGroup();Save();Refresh();
            if(Puzzle.Solved&&!Application.isPlaying)ShowCompletionPopup();
        }
        private System.Collections.IEnumerator CompletionAd()
        {
            yield return new WaitForSecondsRealtime(.65f);
            if(Puzzle==null||!Puzzle.Solved||!awarded){completionPending=false;yield break;}
            ads.ShowCompletion(AdLevel,()=>{
                if(this==null)return;
                completionPending=false;Refresh();ShowCompletionPopup();
            });
        }
        private void Refresh()
        {
            var conflicts=hintErrors.Count>0?hintErrors:Puzzle.ConflictCells();
            for(int i=0;i<Puzzle.Cells.Length;i++)
            {
                bool preview=activeHintGroup!=null&&hintCell==i&&activeHintBoard!=null&&activeHintBoard.SequenceEqual(Puzzle.Cells)&&conflicts.Count==0;
                cellImages[i].color=Puzzle.IsGiven(i)?new Color(.90f,.89f,.92f):Paper;
                marks[i].gameObject.SetActive(Puzzle.IsGiven(i));
                int value=preview?activeHintGroup.Value:Puzzle.Cells[i];
                symbols[i].gameObject.SetActive(value!=0);symbols[i].Moon=value==2;
                Color symbolColor=value==1?new Color(.88f,.51f,.08f):new Color(.26f,.32f,.64f);
                symbols[i].color=conflicts.Contains(i)?new Color(.80f,.12f,.23f):preview?new Color(symbolColor.r,symbolColor.g,symbolColor.b,.45f):symbolColor;
                cellButtons[i].interactable=Puzzle.CanCycle(i);
                guideFrames[i].SetActive(conflicts.Contains(i)||hintCell==i||hintGroupCells.Contains(i));
                foreach(var line in guideFrames[i].GetComponentsInChildren<Image>())
                    line.color=conflicts.Contains(i)?new Color(.80f,.12f,.23f):Accent;
                outlines[i].enabled=conflicts.Contains(i)||hintCell==i||hintGroupCells.Contains(i);
                outlines[i].effectColor=conflicts.Contains(i)?new Color(.80f,.12f,.23f):Accent;
            }
            status.text=Puzzle.Solved?"Sun and moon in balance":conflicts.Count>0?"Rule conflict · check the red cells":
                Puzzle.FilledCount+" / "+Puzzle.Cells.Length+" cells filled · "+Puzzle.Level.givens.Count(v=>v!=0)+" fixed";
            undo.interactable=Puzzle.CanUndo;
            if(!Puzzle.Solved&&completionOverlay!=null)completionOverlay.SetActive(false);
            next.gameObject.SetActive(Puzzle.Solved&&!CompletionVisible);next.interactable=!completionPending&&!ads.Busy;
            if(privacy!=null)privacy.gameObject.SetActive(ads.PrivacyRequired&&!Puzzle.Solved);
        }
        private void RequestHint()
        {
            if(ads.Busy||Puzzle.Solved)return;
            dragBoard.Cancel();
            if(ShowRemainingGroup()){Refresh();return;}
            var group=Puzzle.GroupedHint();int target=(group.Cells.Length>0?group.Cells[0]:-1);string text=group.Explain(group.Cells.Length);
            hintErrors.Clear();
            bool cached=target==paidHintCell&&text==paidHintText&&paidHintBoard==string.Join(",",Puzzle.Cells);
            // Rule-error feedback never costs a credit. A new actionable hint costs one from Level 5.
            if(target<0||hintErrors.Count>0||Puzzle.ConflictCells().Count>0||cached||SolunaHintWallet.TrySpend(AdLevel))
            {
                if(!IsDaily&&target>=0&&!cached&&hintErrors.Count==0&&Puzzle.ConflictCells().Count==0)SolunaMastery.RecordHint(SelectedLevel);
                activeHintGroup=group;activeHintBoard=(int[])Puzzle.Cells.Clone();
                hintGroupCells.Clear();hintCell=target;message.text=text;
                if(target>=0&&Puzzle.ConflictCells().Count==0)
                    message.text+="\nFaded symbol is a preview · Tap to cycle sun → moon → empty.";
                if(target>=0){paidHintCell=target;paidHintText=text;paidHintBoard=string.Join(",",Puzzle.Cells);}
                Refresh();return;
            }
            creditOverlay.SetActive(true);AdsChanged();
        }
        private void BuildCreditPanel()
        {
            var overlay=Box("Hint credits overlay",page,new Vector2(1000,1600),Vector2.zero);
            overlay.gameObject.AddComponent<Image>().color=new Color(.10f,.08f,.15f,.75f);creditOverlay=overlay.gameObject;
            var panel=Box("Hint credits",overlay,new Vector2(900,440),Vector2.zero);panel.gameObject.AddComponent<Image>().color=Paper;
            Label("Need a hint?",panel,42,new Vector2(800,70),new Vector2(0,140),Ink);
            creditText=Label("",panel,27,new Vector2(800,115),new Vector2(0,40),Ink);
            watchReward=MakeButton("Watch ad · Get 3 hints",new Vector2(760,75),new Vector2(0,-75),()=>{
                if(!ads.ShowReward(RewardPlacement.Hint,earned=>{
                    if(this==null)return;
                    if(earned){creditOverlay.SetActive(false);RequestHint();}
                    else{creditText.text="No reward earned. You can keep playing or try again.";}
                }))creditText.text="No ad available right now. Please try again later.";
            },Accent);
            watchReward.GetComponent<RectTransform>().SetParent(panel,false);watchReward.GetComponentInChildren<Text>().color=Color.white;
            var cancel=MakeButton("Keep playing",new Vector2(400,60),new Vector2(0,-165),()=>creditOverlay.SetActive(false),Color.white);
            cancel.GetComponent<RectTransform>().SetParent(panel,false);creditOverlay.SetActive(false);
        }
        private void AdsChanged()
        {
            if(this==null||ads==null)return;
            if(ads.Busy&&dragBoard!=null)dragBoard.Cancel();
            if(pageInput!=null)pageInput.interactable=!ads.Busy;
            if(privacy!=null)privacy.gameObject.SetActive(ads.PrivacyRequired&&(Puzzle==null||!Puzzle.Solved));
            if(watchReward!=null)watchReward.interactable=ads.RewardReady(RewardPlacement.Hint);
            if(creditOverlay!=null&&creditOverlay.activeSelf)
                creditText.text=ads.RewardReady(RewardPlacement.Hint)?"Watch a rewarded ad for 3 hint credits. Each new hint uses 1 credit.":"An ad is not ready yet. You can keep playing and try again later.";
            Layout();
        }
        private void OnDestroy()
        {
            if(ads!=null){ads.Changed-=AdsChanged;ads.Enter(0);}
        }
        private void Save()
        {
            if(Puzzle==null||progressReset)return;
            if(timeKey!=null)SolunaLevelTime.Save(timeKey,elapsedSeconds);
            PlayerPrefs.SetString(IsDaily?SolunaDaily.BoardKey(SelectedDailyDate.Value):Prefix+"Board."+Puzzle.Level.id,JsonUtility.ToJson(Puzzle.Capture()));PlayerPrefs.Save();
        }
        private void OnApplicationPause(bool paused) { applicationPaused=paused;skipTimerFrame=true;if(paused)Save(); }
        private void OnApplicationQuit() { Save(); }
        private static RectTransform Box(string name,Transform parent,Vector2 size,Vector2 pos)
        {
            var obj=new GameObject(name,typeof(RectTransform));obj.transform.SetParent(parent,false);
            var rect=obj.GetComponent<RectTransform>();rect.sizeDelta=size;rect.anchoredPosition=pos;return rect;
        }
        private static Text Label(string text,Transform parent,int fontSize,Vector2 size,Vector2 pos,Color color,TextAnchor align=TextAnchor.MiddleCenter)
        {
            var rect=Box(text,parent,size,pos);var label=rect.gameObject.AddComponent<Text>();
            label.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");label.text=text;label.fontSize=fontSize;label.color=color;
            label.alignment=align;label.raycastTarget=false;label.horizontalOverflow=HorizontalWrapMode.Wrap;label.verticalOverflow=VerticalWrapMode.Truncate;return label;
        }
        private Button MakeButton(string text,Vector2 size,Vector2 pos,UnityEngine.Events.UnityAction action,Color background)
        {
            var rect=Box(text+" button",page,size,pos);var image=rect.gameObject.AddComponent<Image>();image.color=background;
            var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=image;button.onClick.AddListener(action);
            Label(text,rect,29,size-Vector2.one*12,Vector2.zero,Ink);return button;
        }
    }

}
