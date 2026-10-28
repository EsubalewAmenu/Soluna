// Standalone checks compile the actual runtime puzzle source with file-loading shims only.
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Soluna;
namespace UnityEngine
{
    public class TextAsset {public string text;}
    public static class Mathf {public static int Max(int a,int b)=>Math.Max(a,b);}
    public static class Debug {public static bool isDebugBuild;}
    public static class PlayerPrefs
    {
        private static readonly System.Collections.Generic.Dictionary<string,int> values=new System.Collections.Generic.Dictionary<string,int>();
        public static int GetInt(string key,int fallback=0)=>values.TryGetValue(key,out int value)?value:fallback;
        public static void SetInt(string key,int value)=>values[key]=value;
        public static void Save(){}
    }
    public static class Resources
    {
        public static T Load<T>(string name) where T:class=>new TextAsset{text=File.ReadAllText("Assets/Resources/"+name+".json")} as T;
        public static T[] LoadAll<T>(string folder) where T:class => Directory.GetFiles("Assets/Resources/"+folder,"*.json").Select(p=>new TextAsset{text=File.ReadAllText(p)} as T).ToArray();
    }
    public static class JsonUtility
    {
        public static T FromJson<T>(string value)=>JsonSerializer.Deserialize<T>(value,new JsonSerializerOptions{IncludeFields=true});
    }
}
public static class RuntimeChecks
{
    static int checks;
    static void Check(bool value,string reason){checks++;if(!value)throw new Exception(reason);}
    public static void Main()
    {
        var levels=SolunaCampaign.Levels;Check(levels.Length==SolunaCampaign.ReleasedLevelCount,"Wrong campaign count");
        foreach(var level in levels)
        {
            level.Validate();Check(level.CountSolutions()==1,"Nonunique");
            var puzzle=new SolunaPuzzle(level);int given=Array.FindIndex(level.givens,v=>v>0),blank=Array.FindIndex(level.givens,v=>v==0);
            puzzle.Cycle(given);Check(puzzle.Cells.SequenceEqual(level.givens)&&!puzzle.CanUndo,"Given mutable");
            puzzle.Cycle(blank);Check(puzzle.Cells[blank]==1,"Sun cycle");puzzle.Cycle(blank);Check(puzzle.Cells[blank]==2,"Moon cycle");puzzle.Cycle(blank);Check(puzzle.Cells[blank]==0,"Clear cycle");
            puzzle.Undo();Check(puzzle.Cells[blank]==2,"Undo");puzzle.Clear();Check(puzzle.Cells.SequenceEqual(level.givens),"Clear");puzzle.Undo();Check(puzzle.Cells[blank]==2,"Undo clear");puzzle.Clear();
            var saved=puzzle.Capture();Check(new SolunaPuzzle(level).Restore(saved),"Restore");saved.cells[given]=0;Check(!puzzle.Restore(saved),"Fixed clue corruption");
            saved=puzzle.Capture();saved.revision++;Check(!puzzle.Restore(saved),"Wrong revision");saved=puzzle.Capture();saved.cells[blank]=3;Check(!puzzle.Restore(saved),"Invalid symbol");
            puzzle.BeginMarkStroke();foreach(int i in Enumerable.Range(0,puzzle.Cells.Length).Where(i=>!puzzle.IsGiven(i)).Take(3))puzzle.Paint(i,1);puzzle.EndMarkStroke();puzzle.Undo();Check(puzzle.Cells.SequenceEqual(level.givens),"Atomic drag");
            var hint=puzzle.GroupedHint();Check(puzzle.Cells.SequenceEqual(level.givens),"Hint mutated");
            int[] answer=level.solution;level.solution=new int[answer.Length];var blind=puzzle.GroupedHint();Check(blind.Cells.SequenceEqual(hint.Cells)&&blind.Value==hint.Value,"Hint answer dependency");level.solution=answer;
            int steps=0;
            while(!puzzle.Solved)
            {
                hint=puzzle.GroupedHint();Check(hint.Cells.Length==1&&hint.Value>0,"Stalled hint");int cell=hint.Cells[0];Check(hint.Value==answer[cell],"Bad deduction");puzzle.Paint(cell,hint.Value);Check(++steps<=answer.Length,"Hint loop");
            }
            Check(puzzle.Cells.SequenceEqual(answer),"Wrong result");
            Console.WriteLine($"Level {level.id}: unique, {steps} deductions, state controls pass");
        }
        var test=new SolunaLevel{size=6,links=Array.Empty<SolunaLink>()};var cells=new int[36];cells[0]=cells[1]=cells[2]=1;Check(SolunaLogic.Conflicts(test,cells).SetEquals(new[]{0,1,2}),"Horizontal triples");
        cells=new int[36];cells[0]=cells[6]=cells[12]=2;Check(SolunaLogic.Conflicts(test,cells).Count==3,"Vertical triples");
        cells=new int[36];foreach(int c in new[]{0,1,3,4})cells[c]=1;Check(SolunaLogic.Conflicts(test,cells).Count==4,"Horizontal balance");
        cells=new int[36];foreach(int c in new[]{0,6,18,24})cells[c]=2;Check(SolunaLogic.Conflicts(test,cells).Count==4,"Vertical balance");
        test.links=new[]{new SolunaLink{a=0,b=1,same=true}};cells=new int[36];cells[0]=1;cells[1]=2;Check(SolunaLogic.Conflicts(test,cells).Count==2,"Equal link");test.links[0].same=false;cells[1]=1;Check(SolunaLogic.Conflicts(test,cells).Count==2,"Opposite link");
        var wide=new SolunaLevel{size=8,links=Array.Empty<SolunaLink>()};var wideCells=new int[64];
        foreach(int c in new[]{0,1,3,4,6})wideCells[c]=1;Check(SolunaLogic.Conflicts(wide,wideCells).Count==5,"8x8 row quota");
        wideCells[6]=0;Check(SolunaLogic.Conflicts(wide,wideCells).Count==0,"Four suns in 8x8 row allowed");
        wideCells=new int[64];foreach(int c in new[]{0,8,24,32,48})wideCells[c]=2;
        Check(SolunaLogic.Conflicts(wide,wideCells).Count==5,"8x8 column quota");
        wideCells[48]=0;Check(SolunaLogic.Conflicts(wide,wideCells).Count==0,"Four moons in 8x8 column allowed");
        Check(levels.Where(l=>l.id>=151&&l.id<=160).Count(l=>l.size==8)==10,"Wider Horizon board sizes");
        var config=SolunaAdsConfig.Load();Check(!config.useTestAds&&config.iosUseTestAds,"Production/test platform settings");
        string[] units={"ca-app-pub-8011674951494696/4291484168","ca-app-pub-8011674951494696/1565460508","ca-app-pub-8011674951494696/6339063005"};
        for(int placement=0;placement<3;placement++)
        {
            Check(config.ResolveUnit(placement,false,false)==units[placement],"Production unit mismatch");
            Check(config.ResolveUnit(placement,false,true).Contains("3940256099942544"),"Development test unit");
            Check(config.ResolveUnit(placement,true,false).Contains("3940256099942544"),"iOS test unit");
            Check(config.Unit(placement)==units[placement],"Android release selection");
        }
        UnityEngine.Debug.isDebugBuild=true;Check(config.Unit(0).Contains("3940256099942544"),"Development flag ignored");
        Check(SolunaHintWallet.TrySpend(4)&&SolunaHintWallet.Credits==0,"Introductory free hints");
        Check(!SolunaHintWallet.TrySpend(5),"Empty wallet spends credits");SolunaHintWallet.GrantReward();Check(SolunaHintWallet.Credits==3,"Reward amount");
        Check(SolunaHintWallet.TrySpend(5)&&SolunaHintWallet.Credits==2,"Hint credit spend");
        Check(SolunaAdPolicy.BannerEligible(1)&&!SolunaAdPolicy.CompletionEligible(5)&&SolunaAdPolicy.CompletionEligible(6),"Ad thresholds");
        Check(!SolunaAdPolicy.CanShowCompletion(6,false,true,59,0,false)&&SolunaAdPolicy.CanShowCompletion(6,false,true,60,0,false),"Fullscreen gap");
        string result=$"PASS: {checks} checks against the actual C# puzzle engine and ad policy. All {levels.Length} unique puzzles solve by direct rules; givens, cycle, Undo, undoable Clear, atomic drag, revision-safe restore, conflicts, and answer-independent hints, production/test unit routing, hint credits and ad thresholds pass.\nFor Unity-specific interaction results, see Docs/unity-validation.txt when present.\n";
        File.WriteAllText("Docs/runtime-validation.txt",result);Console.WriteLine(result);
    }
}
