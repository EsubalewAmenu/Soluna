using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    public sealed partial class SolunaGame
    {
        private RectTransform levelViewport,levelContent,landingHeader,landingResume,landingSection,landingFooter;
        private ScrollRect levelScroll;
        private const float RowStep=145;
        private static readonly Color Gold=new Color(.95f,.65f,.17f);
        private static readonly Color Muted=SolunaTheme.Secondary;
        private void Surface(RectTransform rect,Color color,float radius=24)
        {var shape=rect.gameObject.AddComponent<SolunaUiGraphic>();shape.radius=radius;SolunaTheme.Bind(shape,color);shape.raycastTarget=false;}
        private Button Card(string name,Transform parent,Vector2 size,Vector2 pos,Color color,UnityEngine.Events.UnityAction action)
        {
            var rect=Box(name,parent,size,pos);var graphic=rect.gameObject.AddComponent<SolunaUiGraphic>();SolunaTheme.Bind(graphic,color);graphic.radius=24;
            var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=graphic;
            var colors=button.colors;colors.pressedColor=new Color(.85f,.81f,.94f);colors.disabledColor=Color.white;button.colors=colors;
            button.onClick.AddListener(action);return button;
        }
        private void Stars(Transform parent,int count,Vector2 center,float size=34,float gap=43,Color? earnedColor=null)
        {
            for(int i=0;i<3;i++)
            {
                var star=Box("Star "+(i+1)+(i<count?" earned":" empty"),parent,new Vector2(size,size),center+new Vector2((i-1)*gap,0));
                var graphic=star.gameObject.AddComponent<SolunaUiGraphic>();graphic.shape=SolunaUiGraphic.Shape.Star;
                graphic.color=i<count?(earnedColor??Gold):new Color(.82f,.80f,.85f);graphic.raycastTarget=false;
            }
        }
        private int visiblePhase;
        private Text phaseTitle,phaseSubtitle;
        public int VisiblePhase=>visiblePhase;
        private static readonly Color Night=SolunaTheme.Background,Starlight=SolunaTheme.Text,SkyMuted=SolunaTheme.Secondary;
        private void BuildLanding()
        {
            int current=CurrentLevel,completed=SolunaCampaign.Levels.Count(l=>Completed(l.id));
            visiblePhase=SolunaPhases.ForLevel(current);landingDate=DateTime.Today;
            SolunaTheme.Bind(canvasRect.GetComponent<Image>(),Night);
            landingHeader=Box("Journey header",page,new Vector2(880,200),Vector2.zero);
            var sun=Box("Journey sun",landingHeader,new Vector2(100,100),new Vector2(-375,10));SolunaTheme.Bind(sun.gameObject.AddComponent<CelestialGraphic>(),SolunaTheme.Sun,true);
            var moon=Box("Journey moon",landingHeader,new Vector2(95,95),new Vector2(-315,-5));var crescent=moon.gameObject.AddComponent<CelestialGraphic>();crescent.Moon=true;SolunaTheme.Bind(crescent,SolunaTheme.Moon,true);
            Label("Soluna",landingHeader,62,new Vector2(430,80),new Vector2(-60,25),Starlight,TextAnchor.MiddleLeft);
            Label("A JOURNEY IN BALANCE",landingHeader,18,new Vector2(450,35),new Vector2(-55,-29),SkyMuted,TextAnchor.MiddleLeft);
            Label(completed+" / 500 puzzles · "+SolunaCampaign.Levels.Sum(l=>SolunaMastery.Stars(l.id))+" stars",landingHeader,20,new Vector2(600,35),new Vector2(-130,-80),SkyMuted,TextAnchor.MiddleLeft);
            landingResume=Box("Journey actions",page,new Vector2(880,160),Vector2.zero);
            var resume=Card("Continue puzzles button",landingResume,new Vector2(360,160),new Vector2(-260,0),Accent,()=>OpenLevel(current));
            Label(completed==500?"JOURNEY COMPLETE":"FIND YOUR NEXT BALANCE",resume.transform,16,new Vector2(320,32),new Vector2(0,48),Color.white);
            Label((completed==500?"Replay":completed==0?"Begin":"Continue")+" · "+current.ToString("00"),resume.transform,30,new Vector2(320,50),Vector2.zero,Color.white);
            Label("Phase "+(visiblePhase+1),resume.transform,20,new Vector2(320,30),new Vector2(0,-48),Color.white);
            var daily=Card("Daily puzzle button",landingResume,new Vector2(285,160),new Vector2(80,0),SolunaTheme.Surface,OpenDaily);
            Label("DAILY ORBIT",daily.transform,19,new Vector2(255,35),new Vector2(0,45),Accent);
            Label(landingDate.ToString("dd MMM"),daily.transform,28,new Vector2(255,45),Vector2.zero,Ink);
            Label(SolunaDaily.Completed(landingDate)?"Balanced today":SolunaDaily.Streak(landingDate)+" day streak",daily.transform,20,new Vector2(255,35),new Vector2(0,-47),Muted);
            var calendar=Card("Calendar button",landingResume,new Vector2(185,160),new Vector2(347,0),SolunaTheme.Surface,()=>ShowCalendar(DateTime.Today));
            Label("Calendar",calendar.transform,23,new Vector2(175,50),Vector2.zero,Ink);
            landingSection=Box("Phase section",page,new Vector2(880,110),Vector2.zero);
            phaseTitle=Label("",landingSection,29,new Vector2(570,45),new Vector2(-45,24),Starlight);
            phaseSubtitle=Label("",landingSection,19,new Vector2(650,50),new Vector2(-45,-26),SkyMuted);
            var previous=Card("Previous phase button",landingSection,new Vector2(75,75),new Vector2(-400,0),SolunaTheme.Surface,()=>SelectPhase(visiblePhase-1));
            Label("‹",previous.transform,44,new Vector2(65,65),Vector2.zero,Starlight);
            var phases=Card("Phase keys button",landingSection,new Vector2(85,75),new Vector2(300,0),SolunaTheme.Surface,ShowPhases);Icon(SolunaIconGraphic.Kind.Key,phases.transform,Vector2.zero,34,Accent);
            var following=Card("Next phase button",landingSection,new Vector2(75,75),new Vector2(400,0),SolunaTheme.Surface,()=>SelectPhase(visiblePhase+1));
            Label("›",following.transform,44,new Vector2(65,65),Vector2.zero,Starlight);
            levelViewport=Box("Journey viewport",page,new Vector2(880,600),Vector2.zero);levelViewport.gameObject.AddComponent<RectMask2D>();
            var background=levelViewport.gameObject.AddComponent<Image>();SolunaTheme.Bind(background,Night);
            levelContent=Box("Phase road",levelViewport,new Vector2(880,50*RowStep+240),Vector2.zero);
            levelContent.anchorMin=levelContent.anchorMax=new Vector2(.5f,1);levelContent.pivot=new Vector2(.5f,1);
            levelScroll=levelViewport.gameObject.AddComponent<ScrollRect>();levelScroll.viewport=levelViewport;levelScroll.content=levelContent;
            levelScroll.horizontal=false;levelScroll.vertical=true;levelScroll.movementType=ScrollRect.MovementType.Clamped;levelScroll.scrollSensitivity=65;
            BuildRoad();
            landingFooter=Box("Journey footer",page,new Vector2(880,100),Vector2.zero);
            var help=Card("Star guide button",landingFooter,new Vector2(420,85),new Vector2(-230,0),SolunaTheme.Surface,ShowStarGuide);
            Label("Stars & mastery",help.transform,24,new Vector2(390,60),Vector2.zero,Starlight);
            var rules=Card("How to play button",landingFooter,new Vector2(420,85),new Vector2(230,0),SolunaTheme.Surface,ShowHowToPlay);
            Icon(SolunaIconGraphic.Kind.Book,rules.transform,new Vector2(-140,0),32,Accent);
            Label("How to play",rules.transform,24,new Vector2(300,60),new Vector2(25,0),Starlight);
            LayoutLanding();ScrollToCurrent();
        }
        private static Vector2 RoadPosition(int index)=>new Vector2(Mathf.Sin(index*.73f)*285,-105-index*RowStep);
        private void BuildRoad()
        {
            for(int i=levelContent.childCount-1;i>=0;i--){var child=levelContent.GetChild(i).gameObject;child.SetActive(false);if(Application.isPlaying)Destroy(child);else DestroyImmediate(child);}
            int first=SolunaPhases.First(visiblePhase),last=SolunaPhases.Last(visiblePhase),current=CurrentLevel;
            int complete=Enumerable.Range(first,50).Count(Completed);bool phaseOpen=SolunaPhases.Unlocked(visiblePhase,Completed);
            phaseTitle.text="Phase "+(visiblePhase+1)+" · "+SolunaPhases.Names[visiblePhase];
            phaseSubtitle.text="Levels "+first+"–"+last+" · "+complete+"/50 balanced · Tap the key for phases";
            for(int i=0;i<49;i++)
            {
                Vector2 a=RoadPosition(i),b=RoadPosition(i+1),d=b-a;
                var link=Box("Road link "+i,levelContent,new Vector2(9,d.magnitude), (a+b)/2);link.anchorMin=link.anchorMax=new Vector2(.5f,1);
                link.localRotation=Quaternion.Euler(0,0,-Mathf.Atan2(d.x,d.y)*Mathf.Rad2Deg);
                Surface(link,Completed(first+i)?new Color(.59f,.45f,.29f):SolunaTheme.Subtle,4);
            }
            for(int i=0;i<50;i++)
            {
                int id=first+i;bool unlocked=phaseOpen&&(id==1||Completed(id-1)),active=id==current,done=Completed(id);
                var tile=Card("Level "+id+" button",levelContent,new Vector2(102,102),RoadPosition(i),unlocked?Accent:SolunaTheme.Subtle,()=>OpenLevel(id));
                tile.GetComponent<SolunaUiGraphic>().radius=51;
                if(active){var ring=tile.gameObject.AddComponent<Outline>();ring.effectColor=Gold;ring.effectDistance=new Vector2(3,-3);}
                var rect=tile.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,1);tile.interactable=unlocked;
                Label(id.ToString("00"),tile.transform,31,new Vector2(98,44),new Vector2(0,done?12:2),unlocked?Color.white:SkyMuted);
                if(done)Stars(tile.transform,SolunaMastery.Stars(id),new Vector2(0,-24),16,21,Gold);
                if(!unlocked)Icon(SolunaIconGraphic.Kind.Key,tile.transform,new Vector2(66,0),23,SkyMuted);
                if(active)Label("PLAY",tile.transform,17,new Vector2(110,25),new Vector2(0,-72),Accent);
                if((i+1)%10==0)Label("MILESTONE "+id,levelContent,16,new Vector2(250,28),new Vector2(RoadPosition(i).x,RoadPosition(i).y+78),SkyMuted).rectTransform.anchorMin=
                    levelContent.GetChild(levelContent.childCount-1).GetComponent<RectTransform>().anchorMax=new Vector2(.5f,1);
            }
            int nextPhase=visiblePhase+1;
            var gate=Card("Phase gate button",levelContent,new Vector2(740,110),new Vector2(0,-50*RowStep-75),SolunaTheme.Surface,()=>{if(nextPhase<10)SelectPhase(nextPhase);else ShowStarGuide();});
            var gateRect=gate.GetComponent<RectTransform>();gateRect.anchorMin=gateRect.anchorMax=new Vector2(.5f,1);
            Icon(nextPhase==10?SolunaIconGraphic.Kind.Check:SolunaIconGraphic.Kind.Key,gate.transform,new Vector2(-310,0),42,Accent);
            Label(nextPhase==10?"500 moments of balance":SolunaPhases.Unlocked(nextPhase,Completed)?"Next phase unlocked · Continue":"Balance all 50 to unlock Phase "+(nextPhase+1),gate.transform,25,new Vector2(590,80),new Vector2(30,0),Starlight);
        }
        public bool SelectPhase(int phase)
        {
            if(phase<0||phase>=10)return false;
            if(!SolunaPhases.Unlocked(phase,Completed)){ShowPhases();return false;}
            visiblePhase=phase;BuildRoad();ScrollToCurrent();return true;
        }
        private void ShowPhases()
        {
            if(ads.Busy)return;
            var modal=Modal("Phase keys",new Vector2(890,1100));var panel=modal.transform.Find("Panel");
            Label("Ten phases. One journey.",panel,38,new Vector2(810,65),new Vector2(0,465),Accent);
            Label("Balance every level in a phase to earn the next key.\nYour earlier roads stay open for replay.",panel,24,new Vector2(790,90),new Vector2(0,370),Ink);
            for(int i=0;i<10;i++)
            {
                int phase=i;bool unlocked=SolunaPhases.Unlocked(i,Completed);int first=SolunaPhases.First(i),last=SolunaPhases.Last(i);
                var button=Card("Phase "+(i+1)+" button",panel,new Vector2(380,120),new Vector2(i%2==0?-200:200,235-i/2*140),unlocked?Color.white:SolunaTheme.Subtle,()=>{if(unlocked){DismissModal(modal);SelectPhase(phase);}});
                Icon(unlocked?SolunaIconGraphic.Kind.Check:SolunaIconGraphic.Kind.Key,button.transform,new Vector2(-145,0),30,unlocked?Accent:Muted);
                Label("PHASE "+(i+1)+" · "+first+"–"+last+"\n"+SolunaPhases.Names[i],button.transform,23,new Vector2(300,95),new Vector2(25,0),unlocked?Ink:Muted);
            }
            PanelButton(panel,"Back to my road",new Vector2(650,70),new Vector2(0,-470),()=>{DismissModal(modal);},Color.white);
        }
        private void LayoutLanding()
        {
            float top=page.rect.height/2,bottom=-top;
            landingHeader.anchoredPosition=new Vector2(0,top-110);
            landingResume.anchoredPosition=new Vector2(0,top-290);
            landingSection.anchoredPosition=new Vector2(0,top-445);
            float viewportTop=top-515,viewportBottom=bottom+135;
            float previous=levelScroll.verticalNormalizedPosition;
            levelViewport.sizeDelta=new Vector2(880,Mathf.Max(200,viewportTop-viewportBottom));
            levelViewport.anchoredPosition=new Vector2(0,(viewportTop+viewportBottom)/2);
            landingFooter.anchoredPosition=new Vector2(0,bottom+70);
            var settings=page.Find("Settings button");if(settings!=null)settings.GetComponent<RectTransform>().anchoredPosition=new Vector2(335,top-85);
            Canvas.ForceUpdateCanvases();levelScroll.verticalNormalizedPosition=previous;
        }
        public void ScrollToCurrent()
        {
            if(levelScroll==null)return;
            float travel=Mathf.Max(0,levelContent.rect.height-levelViewport.rect.height);
            int index=Mathf.Clamp(CurrentLevel-SolunaPhases.First(visiblePhase),0,49);
            float target=index*RowStep+105-levelViewport.rect.height/2;
            levelScroll.verticalNormalizedPosition=travel>0?1-Mathf.Clamp(target,0,travel)/travel:1;
        }
        private void ShowStarGuide()
        {
            if(ads.Busy)return;
            var modal=Modal("Star guide",new Vector2(860,720));var panel=modal.transform.Find("Panel");
            Stars(panel,3,new Vector2(0,225),55,75);
            Label("A little more mastery",panel,39,new Vector2(770,70),new Vector2(0,130),Ink);
            Label("1 star · Complete the puzzle\n2 stars · Finish with at most 2 hints\n3 stars · Solve without hints\n\nStars are not timed. Undo and Clear are free.\nReplay to improve · Your best score stays.\nEarlier wins keep 1 completion star.",panel,27,new Vector2(760,330),new Vector2(0,-75),Ink);
            PanelButton(panel,"Got it",new Vector2(400,70),new Vector2(0,-280),()=>Destroy(modal),Color.white);
        }
    }
}
