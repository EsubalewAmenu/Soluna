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
        [MenuItem("Tools/Soluna/Validate Opening Campaign")]
        public static void Run()
        {
            assertions=0;
            var levels=SolunaCampaign.Levels;
            Check(levels.Length==10,"Expected only the ten new puzzles.");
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
            Check(SolunaDaily.Index(SolunaDaily.Epoch)==1&&SolunaDaily.Index(SolunaDaily.Epoch.AddDays(10))==1,"Daily rotation invalid.");
            Check(!SolunaShare.Text(10).Contains("500"),"Sharing claims unfinished campaign.");
            Directory.CreateDirectory("Docs");
            File.WriteAllText("Docs/unity-validation.txt","PASS: "+assertions+" assertions. Ten unique puzzles, direct-rule solve walkthroughs, immutable givens, cycle/Undo/Clear, atomic drag, revision-safe saves, row/column quotas, triples, links, ad thresholds/gap, daily rotation, and share copy.\n");
            Debug.Log("SOLUNA VALIDATION PASSED: "+assertions+" assertions.");
        }
        [MenuItem("Tools/Soluna/Preview and Check Opening Screens")]
        public static void Preview()
        {
            Run();
            Directory.CreateDirectory("Docs/Previews");
            // Use the regular UI buttons, snapshotting every modified preference and restoring afterward.
            var keys=new List<string>{SolunaGame.SavePrefix+"Selected",SolunaHintWallet.Key};
            for(int id=1;id<=10;id++)keys.AddRange(new[]{SolunaGame.SavePrefix+"Complete."+id,SolunaGame.SavePrefix+"Board."+id,SolunaMastery.Prefix+"Stars."+id,SolunaMastery.Prefix+"Hints."+id,SolunaLevelTime.Key(id)+".Elapsed",SolunaLevelTime.Key(id)+".Best"});
            var snapshots=keys.ToDictionary(k=>k,k=>EditorJsonUtility.ToJson(new Pref{exists=PlayerPrefs.HasKey(k),text=PlayerPrefs.GetString(k,""),number=PlayerPrefs.GetInt(k,0),real=PlayerPrefs.GetFloat(k,0)}));
            try
            {
                for(int id=1;id<=10;id++)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,1);
                PlayerPrefs.SetInt(SolunaHintWallet.Key,100);
                foreach(int id in new[]{1,4,5,7,10})
                {
                    typeof(SolunaGame).GetProperty("SelectedLevel").SetValue(null,id);
                    var obj=new GameObject("Soluna preview");var game=obj.AddComponent<SolunaGame>();
                    try
                    {
                        game.Build(true);
                        var buttons=obj.GetComponentsInChildren<Button>(true);
                        Check(buttons.Any(b=>b.name=="Undo button")&&buttons.Any(b=>b.name=="Clear button")&&buttons.Any(b=>b.name=="Hint button"),"Core buttons missing.");
                        buttons.First(b=>b.name=="Hint button").onClick.Invoke();
                        Render(game,"Docs/Previews/level-"+id+".png");
                        for(int i=0;i<game.Puzzle.Cells.Length;i++)if(!game.Puzzle.IsGiven(i))
                        {
                            int row=i/game.Puzzle.Level.size+1,col=i%game.Puzzle.Level.size+1;
                            var button=buttons.First(b=>b.name=="R"+row+" C"+col);
                            for(int tap=0;tap<game.Puzzle.Level.solution[i];tap++)button.onClick.Invoke();
                        }
                        Check(game.Puzzle.Solved&&game.CompletionVisible,"UI solve failed: "+id);
                        Render(game,"Docs/Previews/level-"+id+"-solved.png");
                    }
                    finally{UnityEngine.Object.DestroyImmediate(obj);}
                }
                var home=new GameObject("Soluna home preview");
                try{var game=home.AddComponent<SolunaGame>();game.Build(false);Render(game,"Docs/Previews/home.png");}
                finally{UnityEngine.Object.DestroyImmediate(home);}
                File.AppendAllText("Docs/unity-validation.txt","PASS: UI button solve and completion checks for levels 1, 4, 5, 7, 10; portrait previews rendered. Preferences restored.\n");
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
