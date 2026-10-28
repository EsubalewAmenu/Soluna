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
                int steps=0;
                while(!puzzle.Solved)
                {
                    var before=(int[])puzzle.Cells.Clone();var hint=puzzle.GroupedHint();
                    Check(before.SequenceEqual(puzzle.Cells),"Hint mutated board.");
                    Check(hint.Cells.Length==1&&hint.Value>0,"Logical hint stalled at level "+level.id);
                    int cell=hint.Cells[0];Check(hint.Value==level.solution[cell],"Incorrect logical deduction.");
                    puzzle.Paint(cell,hint.Value);Check(++steps<=level.size*level.size,"Hint loop.");
                }
                Check(puzzle.Cells.SequenceEqual(level.solution),"Solve differs from unique answer.");
                // A corrupted author answer cannot influence the rule-based hint engine.
                int[] answer=level.solution;level.solution=new int[answer.Length];
                Check(new SolunaPuzzle(level).GroupedHint().Cells.Length==1,"Hint depends on stored solution.");level.solution=answer;
                Debug.Log("Soluna level "+level.id+": unique; "+steps+" direct deductions; state controls passed.");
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
            Check(!SolunaAdPolicy.Eligible(4)&&SolunaAdPolicy.Eligible(5),"Hint credit threshold changed.");
            Check(SolunaAdPolicy.BannerEligible(1)&&!SolunaAdPolicy.CompletionEligible(5)&&SolunaAdPolicy.CompletionEligible(6),"Ad placements changed.");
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
            Check(!SolunaShare.Text(levels.Length).Contains("500"),"Sharing claims unfinished campaign.");
            Check(SolunaShare.Text(110).Contains("Level 110"),"Old final level still claims campaign completion.");
            Directory.CreateDirectory("Docs");
            File.WriteAllText("Docs/unity-validation.txt","PASS: "+assertions+" assertions. "+levels.Length+" unique puzzles, direct-rule solve walkthroughs, immutable givens, cycle/Undo/Clear, atomic drag, revision-safe saves, row/column quotas, triples, links, ad thresholds/gap, daily rotation, and share copy.\n");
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
            var keys=new List<string>{SolunaGame.SavePrefix+"Selected",SolunaHintWallet.Key};
            for(int id=1;id<=count;id++)keys.AddRange(new[]{SolunaGame.SavePrefix+"Complete."+id,SolunaGame.SavePrefix+"Board."+id,SolunaMastery.Prefix+"Stars."+id,SolunaMastery.Prefix+"Hints."+id,SolunaLevelTime.Key(id)+".Elapsed",SolunaLevelTime.Key(id)+".Best"});
            var snapshots=keys.ToDictionary(k=>k,k=>EditorJsonUtility.ToJson(new Pref{exists=PlayerPrefs.HasKey(k),text=PlayerPrefs.GetString(k,""),number=PlayerPrefs.GetInt(k,0),real=PlayerPrefs.GetFloat(k,0)}));
            var rendered=new HashSet<int>{1,10,11,15,20,21,25,30,31,35,40,41,45,50,51,55,60,61,65,70,71,75,80,81,85,90,91,95,100,101,105,110,111,115,120,121,125,130,131,135,140,141,145,150,151,152,153,155,156,160};
            try
            {
                typeof(SolunaGame).GetProperty("SelectedDailyDate").SetValue(null,null);
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.10",0);Check(!SolunaGame.Unlocked(11),"Level 11 unlocked before level 10.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.10",1);Check(SolunaGame.Unlocked(11),"Existing level-10 win did not unlock level 11.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.60",0);Check(!SolunaGame.Unlocked(61),"Level 61 unlocked before level 60.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.60",1);Check(SolunaGame.Unlocked(61),"Existing level-60 win did not unlock level 61.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.110",0);Check(!SolunaGame.Unlocked(111),"Level 111 unlocked before level 110.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.110",1);Check(SolunaGame.Unlocked(111),"Existing level-110 win did not unlock level 111.");
                for(int id=1;id<=count;id++)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,1);
                Check(!SolunaGame.Unlocked(count+1),"Unimplemented level unlocked.");
                PlayerPrefs.SetInt(SolunaHintWallet.Key,count+10);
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
                            var fixedText=cellButton(link.a).GetComponentsInChildren<Text>(true).First(t=>t.text=="FIXED").rectTransform;
                            float labelBottom=fixedText.anchoredPosition.y-fixedText.rect.height/2;
                            float linkTop=-800f/n/2+(n>=8?36:42)/2f;
                            Check(labelBottom>=linkTop,"Vertical link obscures fixed label at level "+id);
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
                        for(int i=0;i<game.Puzzle.Cells.Length;i++)if(!game.Puzzle.IsGiven(i))
                            for(int tap=0;tap<game.Puzzle.Level.solution[i];tap++)cellButton(i).onClick.Invoke();
                        Check(game.Puzzle.Solved&&game.CompletionVisible,"UI solve failed: "+id);
                        Check(SolunaGame.Completed(id),"UI completion did not persist: "+id);
                        Check(id==count||SolunaGame.Unlocked(id+1),"Next level did not unlock: "+id);
                        var advance=game.GetComponentsInChildren<Button>(true).First(b=>b.name=="Completion next button");
                        Check(advance.GetComponentInChildren<Text>().text.Contains(id<count?"Next Level":"Back to your puzzles"),"Incorrect final/next completion action: "+id);
                        var replay=SolunaGame.LoadBoard(id);Check(replay.Cells.SequenceEqual(game.Puzzle.Level.givens),"Completed replay did not start clean: "+id);
                        if(rendered.Contains(id))Render(game,"Docs/Previews/level-"+id+"-solved.png");
                    }
                    finally{UnityEngine.Object.DestroyImmediate(obj);}
                }
                var home=new GameObject("Soluna home preview");
                try
                {
                    var game=home.AddComponent<SolunaGame>();game.Build(false);
                    Check(home.GetComponentsInChildren<Button>(true).Count(b=>b.name.StartsWith("Level ")&&b.name.EndsWith(" button"))==count,"Landing chooser lost levels.");
                    var scroll=home.GetComponentInChildren<ScrollRect>();
                    var tile=home.GetComponentsInChildren<Button>(true).First(b=>b.name=="Level "+count+" button").GetComponent<RectTransform>();
                    game.ScrollToCurrent();Canvas.ForceUpdateCanvases();
                    var bounds=RectTransformUtility.CalculateRelativeRectTransformBounds(scroll.viewport,tile);
                    Check(bounds.min.y<scroll.viewport.rect.yMax&&bounds.max.y>scroll.viewport.rect.yMin,"Last level is not reachable in chooser.");
                    Render(game,"Docs/Previews/home.png");
                }
                finally{UnityEngine.Object.DestroyImmediate(home);}
                File.AppendAllText("Docs/unity-validation.txt","PASS: all "+count+" levels solved through UI buttons; fixed clues, undoable Clear, saved-board resume, paid/repeated hints, completion, next-level unlocks, clean replay, and chooser access to level "+count+". Representative portrait previews rendered.\n");
            }
            finally
            {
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
        private static void Render(SolunaGame game,string path)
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
