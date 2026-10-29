using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Soluna.Editor
{
    public static class SolunaValidation
    {
        private static int assertions;
        private static void Check(bool value,string message){assertions++;if(!value)throw new Exception(message);}
        [MenuItem("Tools/Soluna/Validate Campaign")]
        public static void Run()
        {
            assertions=0;
            var levels=SolunaCampaign.Levels;
            Check(levels.Length==SolunaCampaign.ReleasedLevelCount,"Campaign is missing released puzzles.");
            Check(SolunaCampaign.PlannedLevelCount==500,"Campaign roadmap lost.");
            foreach(var level in levels)
            {
                level.Validate();Check(level.CountSolutions()==1,"Non-unique puzzle "+level.id);
                var puzzle=new SolunaPuzzle(level);Check(!puzzle.Solved,"Puzzle starts complete.");
                int given=Array.FindIndex(level.givens,v=>v!=0),blank=Array.FindIndex(level.givens,v=>v==0);
                puzzle.Cycle(given);Check(puzzle.Cells[given]==level.givens[given]&&!puzzle.CanUndo,"Fixed clue changed.");
                var start=puzzle.Capture();puzzle.Cycle(blank);Check(puzzle.Cells[blank]==1,"First tap must be sun.");
                puzzle.Cycle(blank);Check(puzzle.Cells[blank]==2,"Second tap must be moon.");
                puzzle.Cycle(blank);Check(puzzle.Cells[blank]==0,"Third tap must clear.");
                puzzle.Undo();Check(puzzle.Cells[blank]==2,"Undo failed.");
                puzzle.Clear();Check(puzzle.Cells.SequenceEqual(start.cells),"Clear lost givens.");
                puzzle.Undo();Check(puzzle.Cells[blank]==2,"Clear must be undoable.");
                puzzle.Clear();
                var restored=new SolunaPuzzle(level);Check(restored.Restore(puzzle.Capture()),"Valid restore rejected.");
                var invalid=puzzle.Capture();invalid.cells[given]=3-level.givens[given];Check(!restored.Restore(invalid),"Corrupt fixed clue accepted.");
                invalid=puzzle.Capture();invalid.revision++;Check(!restored.Restore(invalid),"Wrong revision accepted.");
                invalid=puzzle.Capture();invalid.cells[blank]=3;Check(!restored.Restore(invalid),"Invalid symbol accepted.");
                puzzle.BeginMarkStroke();int[] free=Enumerable.Range(0,level.givens.Length).Where(i=>!puzzle.IsGiven(i)).Take(2).ToArray();
                foreach(int i in free)puzzle.Paint(i,1);puzzle.EndMarkStroke();puzzle.Undo();
                Check(puzzle.Cells.SequenceEqual(level.givens),"Drag did not undo as a single action.");
                int steps=0,lineSteps=0;
                while(!puzzle.Solved)
                {
                    var before=(int[])puzzle.Cells.Clone();var hint=puzzle.GroupedHint();
                    Check(before.SequenceEqual(puzzle.Cells),"Hint mutated board.");
                    Check(hint.Cells.Length==1&&hint.Value>0,"Logical hint stalled at level "+level.id);
                    int cell=hint.Cells[0];Check(hint.Value==level.solution[cell],"Incorrect logical deduction.");
                    if(hint.Message.Contains("legal patterns"))lineSteps++;
                    puzzle.Paint(cell,hint.Value);Check(++steps<=level.size*level.size,"Hint loop.");
                }
                Check(puzzle.Cells.SequenceEqual(level.solution),"Solve differs from unique answer.");
                if((level.id>=251&&level.id<=260)||level.focus=="consensus"||level.focus=="line"||(level.id>=401&&level.id<=410))Check(lineSteps>0,"Candidate Lines must need a pattern comparison.");
                // A corrupted author answer cannot influence the rule-based hint engine.
                int[] answer=level.solution;level.solution=new int[answer.Length];
                Check(new SolunaPuzzle(level).GroupedHint().Cells.Length==1,"Hint depends on stored solution.");level.solution=answer;
                if(level.id>=471&&level.id<=480||level.focus=="finale")Check(lineSteps>0,"Final chapters need legal-pattern reasoning.");
                Debug.Log("Soluna level "+level.id+": unique; "+steps+" explained deductions ("+lineSteps+" line comparisons); state controls passed.");
            }
            var test=new SolunaLevel{size=6,links=new SolunaLink[0]};var cells=new int[36];cells[0]=cells[1]=cells[2]=1;
            Check(SolunaLogic.Conflicts(test,cells).SetEquals(new[]{0,1,2}),"Horizontal triple missing.");
            cells=new int[36];cells[0]=cells[6]=cells[12]=2;Check(SolunaLogic.Conflicts(test,cells).Count==3,"Vertical triple missing.");
            cells=new int[36];foreach(int c in new[]{0,1,3,4})cells[c]=1;Check(SolunaLogic.Conflicts(test,cells).Count==4,"Row quota missing.");
            cells=new int[36];foreach(int c in new[]{0,6,18,24})cells[c]=2;Check(SolunaLogic.Conflicts(test,cells).Count==4,"Column quota missing.");
            test.links=new[]{new SolunaLink{a=0,b=1,same=true}};cells=new int[36];cells[0]=1;cells[1]=2;Check(SolunaLogic.Conflicts(test,cells).Count==2,"Equal link missing.");
            test.links[0].same=false;cells[1]=1;Check(SolunaLogic.Conflicts(test,cells).Count==2,"Different link missing.");
            var wide=new SolunaLevel{size=8,links=new SolunaLink[0]};var wideCells=new int[64];
            foreach(int c in new[]{0,1,3,4,6})wideCells[c]=1;
            Check(SolunaLogic.Conflicts(wide,wideCells).Count==5,"8x8 row quota must be four, not three or five.");
            wideCells[6]=0;Check(SolunaLogic.Conflicts(wide,wideCells).Count==0,"Four suns in an 8x8 row must be allowed.");
            wideCells=new int[64];foreach(int c in new[]{0,8,24,32,48})wideCells[c]=2;
            Check(SolunaLogic.Conflicts(wide,wideCells).Count==5,"8x8 column quota missing.");
            wideCells[48]=0;Check(SolunaLogic.Conflicts(wide,wideCells).Count==0,"Four moons in an 8x8 column must be allowed.");
            Check(levels.Where(l=>l.id>=151&&l.id<=160).All(l=>l.size==8),"Wider Horizon must use 8x8 boards.");
            Check(levels.Where(l=>l.id>=161&&l.id<=210).Count(l=>l.size==8)==50,"Levels 161-210 must contain fifty 8x8 boards.");
            Check(levels.Where(l=>l.id>=211&&l.id<=220).Count(l=>l.size==6)==10,"Compact Interlude must have ten 6x6 boards.");
            Check(levels.Where(l=>l.id>=221&&l.id<=260).Count(l=>l.size==8)==40,"Levels 221-260 must have forty 8x8 boards.");
            Check(!SolunaAdPolicy.Eligible(4)&&SolunaAdPolicy.Eligible(5),"Hint credit threshold changed.");
            Check(SolunaAdPolicy.BannerEligible(1)&&!SolunaAdPolicy.CompletionEligible(1)&&SolunaAdPolicy.CompletionEligible(2),"Ad placements changed.");
            Check(!SolunaAdPolicy.CanShowCompletion(6,false,true,59,0,false)&&SolunaAdPolicy.CanShowCompletion(6,false,true,60,0,false),"Fullscreen gap lost.");
            var config=SolunaAdsConfig.Load();
            Check(!config.useTestAds&&config.iosUseTestAds,"Platform advertising configuration changed.");
            string[] units={"ca-app-pub-8011674951494696/4291484168","ca-app-pub-8011674951494696/1565460508","ca-app-pub-8011674951494696/6339063005"};
            for(int placement=0;placement<3;placement++)
            {
                Check(config.ResolveUnit(placement,false,false)==units[placement],"Incorrect Android release ad unit.");
                Check(config.ResolveUnit(placement,false,true).Contains("3940256099942544"),"Development builds need test units.");
                Check(config.ResolveUnit(placement,true,false).Contains("3940256099942544"),"iOS must retain test units until configured.");
            }
            Check(SolunaAndroidManifest.AppId=="ca-app-pub-8011674951494696~5628616561","Wrong AdMob app ID.");
            Check(SolunaDaily.Index(SolunaDaily.Epoch)==1&&SolunaDaily.Index(SolunaDaily.Epoch.AddDays(SolunaDaily.PoolSize))==1,"Daily rotation invalid.");
            Check(SolunaShare.Text(levels.Length).Contains("500")&&!SolunaShare.Text(levels.Length).Contains("More are planned"),"Final sharing must celebrate the completed campaign.");
            Check(SolunaShare.Text(110).Contains("Level 110"),"Old final level still claims campaign completion.");
            Check(SolunaShare.Text(160).Contains("Level 160"),"Previous final level must remain a normal campaign level.");
            Directory.CreateDirectory("Docs");
            File.WriteAllText("Docs/unity-validation.txt","PASS: "+assertions+" assertions. "+levels.Length+" unique puzzles, direct-rule, linked-budget, path-parity and legal-line solve walkthroughs, immutable givens, cycle/Undo/Clear, atomic drag, revision-safe saves, row/column quotas, triples, links, ad thresholds/gap, daily rotation, and share copy.\n");
            Debug.Log("SOLUNA VALIDATION PASSED: "+assertions+" assertions.");
        }
        [MenuItem("Tools/Soluna/Preview and Check Campaign Screens")]
        public static void Preview()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Run campaign UI checks with Play mode stopped.");
            Run();
            Directory.CreateDirectory("Docs/Previews");
            int count=SolunaCampaign.Levels.Length;
            int priorLevel=SolunaGame.SelectedLevel;DateTime? priorDaily=SolunaGame.SelectedDailyDate;
            bool priorLogging=Debug.unityLogger.logEnabled;
            var keys=new List<string>{SolunaGame.SavePrefix+"Selected",SolunaHintWallet.Key};
            for(int id=1;id<=count;id++)keys.AddRange(new[]{SolunaGame.SavePrefix+"Complete."+id,SolunaGame.SavePrefix+"Board."+id,SolunaMastery.Prefix+"Stars."+id,SolunaMastery.Prefix+"Hints."+id,SolunaLevelTime.Key(id)+".Elapsed",SolunaLevelTime.Key(id)+".Best"});
            var snapshots=keys.ToDictionary(k=>k,k=>EditorJsonUtility.ToJson(new Pref{exists=PlayerPrefs.HasKey(k),text=PlayerPrefs.GetString(k,""),number=PlayerPrefs.GetInt(k,0),real=PlayerPrefs.GetFloat(k,0)}));
            var rendered=new HashSet<int>{1,10,11,15,20,21,25,30,31,35,40,41,45,50,51,55,60,61,65,70,71,75,80,81,85,90,91,95,100,101,105,110,111,115,120,121,125,130,131,135,140,141,145,150,151,152,153,155,156,160};
            rendered.UnionWith(new[]{161,162,165,167,170,171,175,177,180,181,185,187,190,191,195,197,200,201,205,207,210});
            rendered.UnionWith(new[]{211,215,220,221,225,230,231,235,240,241,245,250,251,252,253,254,255,256,257,258,259,260});
            rendered.UnionWith(new[]{261,262,263,265,267,270,271,273,275,280,281,282,285,290,291,295,300,301,302,305,310});
            rendered.UnionWith(new[]{311,312,313,315,317,320,321,323,325,330,331,335,339,340,341,342,345,350,351,355,359,360});
            rendered.UnionWith(new[]{361,365,370,371,372,373,375,377,380,381,383,385,390,391,392,395,400,401,402,403,404,405,406,407,408,409,410});
            rendered.UnionWith(new[]{411,412,414,415,416,418,420,421,422,423,425,427,430,431,432,433,434,435,437,438,440,441,442,443,445,447,448,450,451,452,454,455,456,458,459,460});
            rendered.UnionWith(new[]{461,465,470,471,472,474,475,479,480,481,482,483,485,489,490,491,492,493,494,495,496,497,498,499,500});
            try
            {
                // The editor UMP stub logs a stack on every UI refresh. Keep the
                // synchronous test quiet; assertions still throw on any failure.
                Debug.unityLogger.logEnabled=false;
                for(int id=1;id<=count;id++)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,1);
                typeof(SolunaGame).GetProperty("SelectedDailyDate").SetValue(null,null);
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.10",0);Check(!SolunaGame.Unlocked(11),"Level 11 unlocked before level 10.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.10",1);Check(SolunaGame.Unlocked(11),"Existing level-10 win did not unlock level 11.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.60",0);Check(!SolunaGame.Unlocked(61),"Level 61 unlocked before level 60.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.60",1);Check(SolunaGame.Unlocked(61),"Existing level-60 win did not unlock level 61.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.110",0);Check(!SolunaGame.Unlocked(111),"Level 111 unlocked before level 110.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.110",1);Check(SolunaGame.Unlocked(111),"Existing level-110 win did not unlock level 111.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.160",0);Check(!SolunaGame.Unlocked(161),"Level 161 unlocked before level 160.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.160",1);Check(SolunaGame.Unlocked(161),"Existing level-160 win did not unlock level 161.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.210",0);Check(!SolunaGame.Unlocked(211),"Level 211 unlocked before level 210.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.210",1);Check(SolunaGame.Unlocked(211),"Existing level-210 win did not unlock level 211.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.260",0);Check(!SolunaGame.Unlocked(261),"Level 261 unlocked before level 260.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.260",1);Check(SolunaGame.Unlocked(261),"Existing level-260 win did not unlock level 261.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.310",0);Check(!SolunaGame.Unlocked(311),"Level 311 unlocked before level 310.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.310",1);Check(SolunaGame.Unlocked(311),"Existing level-310 win did not unlock level 311.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.360",0);Check(!SolunaGame.Unlocked(361),"Level 361 unlocked before level 360.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.360",1);Check(SolunaGame.Unlocked(361),"Existing level-360 win did not unlock level 361.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.410",0);Check(!SolunaGame.Unlocked(411),"Level 411 unlocked before level 410.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.410",1);Check(SolunaGame.Unlocked(411),"Existing level-410 win did not unlock level 411.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.460",0);Check(!SolunaGame.Unlocked(461),"Level 461 unlocked before level 460.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.460",1);Check(SolunaGame.Unlocked(461),"Existing level-460 win did not unlock level 461.");
                for(int id=1;id<=count;id++)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,1);
                Check(!SolunaGame.Unlocked(count+1),"Unimplemented level unlocked.");
                PlayerPrefs.SetInt(SolunaHintWallet.Key,count*4);
                for(int id=1;id<=count;id++)
                {
                    PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,0);
                    PlayerPrefs.DeleteKey(SolunaGame.SavePrefix+"Board."+id);
                    PlayerPrefs.DeleteKey(SolunaMastery.Prefix+"Hints."+id);
                    typeof(SolunaGame).GetProperty("SelectedLevel").SetValue(null,id);
                    var obj=new GameObject("Soluna preview");var game=obj.AddComponent<SolunaGame>();
                    try
                    {
                        game.Build(true);
                        var buttons=obj.GetComponentsInChildren<Button>(true);
                        var undo=buttons.First(b=>b.name=="Undo button");var clear=buttons.First(b=>b.name=="Clear button");var hint=buttons.First(b=>b.name=="Hint button");
                        int n=game.Puzzle.Level.size;
                        Func<int,Button> cellButton=i=>buttons.First(b=>b.name=="R"+(i/n+1)+" C"+(i%n+1));
                        foreach(var link in game.Puzzle.Level.links.Where(l=>l.b-l.a==n&&game.Puzzle.IsGiven(l.a)))
                        {
                            var fixedText=cellButton(link.a).GetComponentsInChildren<SolunaUiGraphic>(true).First(g=>g.name=="Fixed clue dot").rectTransform;
                            float labelBottom=fixedText.parent.GetComponent<RectTransform>().anchoredPosition.y-fixedText.rect.height/2;
                            float linkTop=-800f/n/2+(n>=8?40:46)/2f;
                            Check(labelBottom>=linkTop,"Vertical link obscures fixed clue dot at level "+id);
                        }
                        if(id==151)
                        {
                            buttons.First(b=>b.name=="How to play  › button").onClick.Invoke();
                            Check(obj.GetComponentsInChildren<Text>().Any(t=>t.text.Contains("four suns and four moons")),"8x8 rules missing from help.");
                            Render(game,"Docs/Previews/rules-8x8.png");
                            var dismiss=obj.GetComponentsInChildren<Button>().First(b=>b.name=="Let's play button");
                            UnityEngine.Object.DestroyImmediate(dismiss.transform.parent.parent.gameObject);
                        }
                        int given=Array.FindIndex(game.Puzzle.Level.givens,v=>v!=0),blank=Array.FindIndex(game.Puzzle.Level.givens,v=>v==0);
                        Check(!cellButton(given).interactable,"Given button is editable: "+id);
                        cellButton(given).onClick.Invoke();Check(game.Puzzle.Cells.SequenceEqual(game.Puzzle.Level.givens),"Fixed clue click changed board.");
                        cellButton(blank).onClick.Invoke();Check(game.Puzzle.Cells[blank]==1,"UI first tap failed.");
                        var saved=JsonUtility.FromJson<SolunaBoardState>(PlayerPrefs.GetString(SolunaGame.SavePrefix+"Board."+id));
                        var resumed=new SolunaPuzzle(game.Puzzle.Level);Check(resumed.Restore(saved)&&resumed.Cells.SequenceEqual(game.Puzzle.Cells),"UI saved board failed to resume: "+id);
                        clear.onClick.Invoke();Check(game.Puzzle.Cells.SequenceEqual(game.Puzzle.Level.givens),"UI Clear failed.");
                        undo.onClick.Invoke();Check(game.Puzzle.Cells[blank]==1,"UI Clear could not undo.");clear.onClick.Invoke();
                        int credits=SolunaHintWallet.Credits;var before=(int[])game.Puzzle.Cells.Clone();
                        hint.onClick.Invoke();int charged=SolunaHintWallet.Credits;
                        Check(before.SequenceEqual(game.Puzzle.Cells),"UI hint placed a symbol automatically.");
                        Check(charged==credits-(id>=SolunaAdPolicy.FirstAdLevel?1:0),"Incorrect UI hint charge: "+id);
                        hint.onClick.Invoke();Check(SolunaHintWallet.Credits==charged,"Unchanged repeated UI hint charged twice.");
                        if(rendered.Contains(id))Render(game,"Docs/Previews/level-"+id+".png");
                        if(id>=251&&(new[]{"reservation","parity","consensus","line"}.Contains(game.Puzzle.Level.focus)||(id>=311&&game.Puzzle.Level.focus=="chains")||(id>=401&&id<=410)||(id>=471&&id<=480)||game.Puzzle.Level.focus=="finale"))
                        {
                            var wanted=new HashSet<string>{game.Puzzle.Level.focus=="reservation"?"Linked groups":(game.Puzzle.Level.focus=="parity"||game.Puzzle.Level.focus=="chains")?"Linked path":"legal patterns"};
                            if(new[]{496,497,499,500}.Contains(id))wanted.Add("Linked groups");
                            if(new[]{497,499,500}.Contains(id))wanted.Add("Linked path");
                            while(wanted.Count>0)
                            {
                                var logical=game.Puzzle.GroupedHint();
                                Check(logical.Cells.Length==1,"UI advanced solve stalled.");
                                string kind=wanted.FirstOrDefault(k=>logical.Message.Contains(k));
                                if(kind!=null)
                                {
                                    before=(int[])game.Puzzle.Cells.Clone();credits=SolunaHintWallet.Credits;
                                    int expectedCharge=before.SequenceEqual(game.Puzzle.Level.givens)?0:1;
                                    hint.onClick.Invoke();
                                    Check(before.SequenceEqual(game.Puzzle.Cells),"Advanced hint changed UI board.");
                                    Check(SolunaHintWallet.Credits==credits-expectedCharge,"Incorrect advanced hint charge.");
                                    Check(obj.GetComponentsInChildren<Text>().Any(t=>t.text.StartsWith(logical.Message)),"Advanced explanation is missing from UI.");
                                    hint.onClick.Invoke();Check(SolunaHintWallet.Credits==credits-expectedCharge,"Repeated advanced hint charged twice.");
                                    Render(game,"Docs/Previews/level-"+id+"-"+(game.Puzzle.Level.focus=="finale"?kind=="Linked path"?"path-hint":kind=="Linked groups"?"budget-hint":"line-hint":"line-hint")+".png");
                                    wanted.Remove(kind);
                                    if(wanted.Count==0)break;
                                }
                                int target=logical.Cells[0];
                                while(game.Puzzle.Cells[target]!=logical.Value)cellButton(target).onClick.Invoke();
                            }
                            if(id==251||id==261||id==271||id==321)
                            {
                                buttons.First(b=>b.name=="How to play  › button").onClick.Invoke();
                                string helpKind=id==261?"linked group":(id==271||id==321)?"opposite signs":"Compare legal patterns";
                                Check(obj.GetComponentsInChildren<Text>().Any(t=>t.text.Contains(helpKind)),"Advanced strategy help missing.");
                                Render(game,"Docs/Previews/rules-"+(id==261?"linked-budgets":(id==271||id==321)?"path-parity":"line-patterns")+".png");
                                var dismiss=obj.GetComponentsInChildren<Button>().First(b=>b.name=="Let's play button");
                                UnityEngine.Object.DestroyImmediate(dismiss.transform.parent.parent.gameObject);
                            }
                        }
                        for(int i=0;i<game.Puzzle.Cells.Length;i++)if(!game.Puzzle.IsGiven(i))
                            while(game.Puzzle.Cells[i]!=game.Puzzle.Level.solution[i])cellButton(i).onClick.Invoke();
                        Check(game.Puzzle.Solved&&game.CompletionVisible,"UI solve failed: "+id);
                        Check(SolunaGame.Completed(id),"UI completion did not persist: "+id);
                        Check(id==count||SolunaGame.Unlocked(id+1),"Next level did not unlock: "+id);
                        var advance=game.GetComponentsInChildren<Button>(true).First(b=>b.name=="Completion next button");
                        Check(advance.GetComponentInChildren<Text>().text.Contains(id<count?"Next Level":"Back to your puzzles"),"Incorrect final/next completion action: "+id);
                        if(id==500)
                        {
                            var finalText=game.GetComponentsInChildren<Text>(true).Select(t=>t.text).ToArray();
                            Check(finalText.Contains("Soluna complete!")&&finalText.Contains("You've completed all 500 Soluna levels!"),"Final campaign celebration is missing.");
                            Check(!finalText.Any(t=>t.Contains("More are planned")||t.Contains("More levels are planned")),"Final campaign still promises unfinished levels.");
                        }
                        var replay=SolunaGame.LoadBoard(id);Check(replay.Cells.SequenceEqual(game.Puzzle.Level.givens),"Completed replay did not start clean: "+id);
                        if(rendered.Contains(id))Render(game,"Docs/Previews/level-"+id+"-solved.png");
                    }
                    finally{UnityEngine.Object.DestroyImmediate(obj);}
                }
                var home=new GameObject("Soluna home preview");
                try
                {
                    var game=home.AddComponent<SolunaGame>();game.Build(false);
                    Check(home.GetComponentsInChildren<Button>(true).Count(b=>b.name.StartsWith("Level ")&&b.name.EndsWith(" button"))==50,"Landing road must contain exactly fifty levels.");
                    for(int phase=0;phase<10;phase++)
                    {
                        Check(game.SelectPhase(phase),"Completed phase cannot be browsed.");
                        Check(home.GetComponentsInChildren<Button>().Count(b=>b.name.StartsWith("Level ")&&b.name.EndsWith(" button"))==50,"Phase road contains the wrong level count.");
                        Check(home.GetComponentsInChildren<Button>().Any(b=>b.name=="Level "+SolunaPhases.First(phase)+" button"),"Phase first level missing.");
                        Check(home.GetComponentsInChildren<Button>().Any(b=>b.name=="Level "+SolunaPhases.Last(phase)+" button"),"Phase final level missing.");
                    }
                    var scroll=home.GetComponentInChildren<ScrollRect>();
                    var tile=home.GetComponentsInChildren<Button>(true).First(b=>b.name=="Level "+count+" button").GetComponent<RectTransform>();
                    game.ScrollToCurrent();Canvas.ForceUpdateCanvases();
                    var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,tile);
                    Check(bounds.min.y<scroll.viewport.rect.yMax&&bounds.max.y>scroll.viewport.rect.yMin,"Last level is not reachable in chooser.");
                    Render(game,"Docs/Previews/home.png");
                    game.SelectPhase(0);Render(game,"Docs/Previews/home-phase-1.png");
                }
                finally{UnityEngine.Object.DestroyImmediate(home);}
                File.AppendAllText("Docs/unity-validation.txt","PASS: all "+count+" levels solved through UI buttons; fixed clues, undoable Clear, saved-board resume, paid/repeated hints, completion, next-level unlocks, clean replay, and chooser access to level "+count+". Pattern, budget and path chapters exercise hint credit charges, free repeats and visible explanations; all strategy help checked. Representative portrait previews rendered.\n");
            }
            finally
            {
                Debug.unityLogger.logEnabled=priorLogging;
                foreach(var item in snapshots)
                {
                    var pref=new Pref();EditorJsonUtility.FromJsonOverwrite(item.Value,pref);
                    if(!pref.exists)PlayerPrefs.DeleteKey(item.Key);
                    else if(item.Key.Contains("Board."))PlayerPrefs.SetString(item.Key,pref.text);
                    else if(item.Key.EndsWith(".Elapsed")||item.Key.EndsWith(".Best"))PlayerPrefs.SetFloat(item.Key,pref.real);
                    else PlayerPrefs.SetInt(item.Key,pref.number);
                }
                PlayerPrefs.Save();
                typeof(SolunaGame).GetProperty("SelectedLevel").SetValue(null,priorLevel);
                typeof(SolunaGame).GetProperty("SelectedDailyDate").SetValue(null,priorDaily);
            }
        }
        [Serializable] private sealed class Pref{public bool exists;public string text;public int number;public float real;}
        internal static void Render(SolunaGame game,string path)
        {
            var canvas=game.GetComponentInChildren<Canvas>();var cameraObj=new GameObject("Preview camera");var camera=cameraObj.AddComponent<Camera>();
            var target=new RenderTexture(1000,1800,24);var before=RenderTexture.active;
            try
            {
                camera.backgroundColor=new Color(.98f,.97f,.94f);camera.clearFlags=CameraClearFlags.SolidColor;camera.orthographic=true;camera.orthographicSize=900;camera.targetTexture=target;
                canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=camera;
                var canvasRect=canvas.GetComponent<RectTransform>();canvasRect.sizeDelta=new Vector2(1000,1800);canvasRect.position=Vector3.zero;canvasRect.localScale=Vector3.one;
                camera.transform.position=new Vector3(0,0,-10);
                var scaler=canvas.GetComponent<CanvasScaler>();scaler.enabled=false;
                var safe=canvas.transform.Find("Safe area").GetComponent<RectTransform>();
                safe.anchorMin=Vector2.zero;safe.anchorMax=Vector2.one;safe.offsetMin=Vector2.zero;safe.offsetMax=Vector2.zero;
                var page=safe.Find("Page").GetComponent<RectTransform>();page.localScale=Vector3.one;page.anchoredPosition=Vector2.zero;
                bool landing=(bool)typeof(SolunaGame).GetField("landingLayout",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(game);
                page.sizeDelta=new Vector2(1000,landing?1800:1600);
                Canvas.ForceUpdateCanvases();
                if(landing)typeof(SolunaGame).GetMethod("LayoutLanding",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(game,null);
                Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
                var image=new Texture2D(1000,1800,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1000,1800),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
            }
            finally{RenderTexture.active=before;camera.targetTexture=null;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(cameraObj);}
        }
    }
}
