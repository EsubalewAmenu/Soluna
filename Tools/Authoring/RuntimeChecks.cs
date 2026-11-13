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
            int steps=0,lineSteps=0,budgetSteps=0,pathSteps=0;
            while(!puzzle.Solved)
            {
                var unchanged=(int[])puzzle.Cells.Clone();
                hint=puzzle.GroupedHint();Check(hint.Cells.Length==1&&hint.Value>0,"Stalled hint");int cell=hint.Cells[0];Check(hint.Value==answer[cell],"Bad deduction");
                Check(unchanged.SequenceEqual(puzzle.Cells),"Hint must not mutate intermediate board");
                if(hint.Message.Contains("legal patterns"))
                {
                    lineSteps++;
                    Check(SolunaLogic.Mask(level,puzzle.Cells,cell)==6,"Line hint should go beyond a direct placement");
                    level.solution=new int[answer.Length];var independent=puzzle.GroupedHint();level.solution=answer;
                    Check(independent.Cells.SequenceEqual(hint.Cells)&&independent.Value==hint.Value&&independent.Message==hint.Message,"Line consensus reads answer");
                    bool witness=false;
                    for(int axis=0;axis<2;axis++)
                    {
                        int line=axis==0?cell/level.size:cell%level.size,position=axis==0?cell%level.size:cell/level.size;
                        var patterns=SolunaLogic.LinePatterns(level,puzzle.Cells,axis,line);
                        if(patterns.Count>0&&patterns.All(p=>p[position]==hint.Value))witness=true;
                    }
                    Check(witness,"Consensus hint has no agreeing line patterns");
                    Check(unchanged.SequenceEqual(puzzle.Cells),"Pattern enumeration mutated board");
                }
                if(hint.Message.Contains("Linked groups")||hint.Message.Contains("Linked path"))
                {
                    if(hint.Message.Contains("Linked groups"))budgetSteps++;else pathSteps++;
                    level.solution=new int[answer.Length];var blindAdvanced=puzzle.GroupedHint();level.solution=answer;
                    Check(blindAdvanced.Cells.SequenceEqual(hint.Cells)&&blindAdvanced.Value==hint.Value&&blindAdvanced.Message==hint.Message,"Linked reasoning depends on authored answer");
                    Check(unchanged.SequenceEqual(puzzle.Cells),"Linked reasoning mutated board");
                }
                puzzle.Paint(cell,hint.Value);Check(++steps<=answer.Length,"Hint loop");
            }
            Check(puzzle.Cells.SequenceEqual(answer),"Wrong result");
            if(level.id>=251&&level.id<=260)Check(lineSteps>0,"Candidate Lines puzzle never needs line reasoning");
            if(level.id>=261&&level.focus=="reservation")Check(budgetSteps>0,"Reservation chapter must use a group budget");
            if(level.id>=261&&(level.focus=="parity"||(level.id>=311&&level.focus=="chains")))Check(pathSteps>0,"Parity chapter must use an anchored path");
            if(level.id>=261&&(level.focus=="line"||level.focus=="consensus"||(level.id>=401&&level.id<=410)))Check(lineSteps>0,"Line chapter must use pattern agreement");
            if(level.id>=471&&level.id<=480||level.focus=="finale")Check(lineSteps>0,"Assembly and finale puzzles require a pattern comparison");
            if(new[]{496,497,499,500}.Contains(level.id))Check(budgetSteps>0,"Finale budget is missing");
            if(new[]{497,499,500}.Contains(level.id))Check(pathSteps>0,"Finale path is missing");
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
        Check(levels.Where(l=>l.id>=161&&l.id<=210).Count(l=>l.size==8)==50,"New 161-210 chapters must contain fifty 8x8 boards");
        Check(levels.Where(l=>l.id>=211&&l.id<=220).Count(l=>l.size==6)==10,"Compact Interlude sizes");
        Check(levels.Where(l=>l.id>=221&&l.id<=260).Count(l=>l.size==8)==40,"New wider chapters sizes");
        Check(levels.Where(l=>l.id>=261&&l.id<=310&&l.size==6).Count()==10,"Return to Dusk must contain ten compact boards");
        Check(levels.Where(l=>l.id>=261&&l.id<=310&&l.size==8).Count()==40,"New batch must contain forty wide boards");
        Check(levels.Where(l=>l.id>=311&&l.id<=360&&l.size==8).Count()==50,"New fifty levels must all use 8x8 grids");
        foreach(var level in levels.Where(l=>l.id>=331&&l.id<=340))
            Check(Enumerable.Range(0,64).Count(i=>(level.givens[i]!=0)!=(level.givens[63-i]!=0))==2,"Broken Symmetry must have one missing clue in a symmetric mask");
        Check(levels.Where(l=>l.id>=361&&l.id<=370&&l.size==6).Count()==10,"Shorter Night must contain ten 6x6 boards");
        Check(levels.Where(l=>l.id>=371&&l.id<=410&&l.size==8).Count()==40,"New batch must contain forty 8x8 boards");
        Check(levels.Count(l=>l.id>=411&&l.id<=420&&l.size==6)==10,"Small Eclipse must contain ten 6x6 boards");
        Check(levels.Count(l=>l.id>=421&&l.id<=460&&l.size==8)==40,"New batch must contain forty 8x8 boards");
        Check(levels.Count(l=>l.id>=461&&l.id<=470&&l.size==6)==10,"Gentle Crescent must contain ten 6x6 boards");
        Check(levels.Count(l=>l.id>=471&&l.id<=500&&l.size==8)==30,"Final batch must contain thirty 8x8 boards");
        Check(levels.Length==SolunaCampaign.PlannedLevelCount,"The complete campaign must reach its target");
        var empty=new SolunaLevel{size=8,links=Array.Empty<SolunaLink>()};var emptyBoard=new int[64];
        Check(SolunaLogic.LinePatterns(empty,emptyBoard,0,0).Count==34,"All balanced triple-free 8-cell patterns must remain; repeated rows are legal");
        int agreedCell,agreedValue;string agreedReason;
        Check(!SolunaLogic.LineDeduction(empty,emptyBoard,out agreedCell,out agreedValue,out agreedReason),"Empty board has no consensus");
        emptyBoard[0]=emptyBoard[1]=emptyBoard[2]=1;
        Check(!SolunaLogic.LineDeduction(empty,emptyBoard,out agreedCell,out agreedValue,out agreedReason),"Conflicting board must not produce line deduction");
        var impossibleLine=new SolunaLevel{size=6,links=Array.Empty<SolunaLink>()};var impossibleCells=new int[36];
        impossibleCells[0]=impossibleCells[1]=1;impossibleCells[3]=impossibleCells[4]=2;
        Check(SolunaLogic.Conflicts(impossibleLine,impossibleCells).Count==0,"Fixture must have no immediate conflict");
        Check(SolunaLogic.LinePatterns(impossibleLine,impossibleCells,0,0).Count==0,"Impossible line must have no patterns");
        Check(!SolunaLogic.LineDeduction(impossibleLine,impossibleCells,out agreedCell,out agreedValue,out agreedReason),"No vacuous agreement from zero patterns");
        var matchingBudget=new SolunaLevel{size=6,links=new[]{new SolunaLink{a=0,b=1,same=true}}};
        var budgetCells=new int[36];budgetCells[2]=budgetCells[4]=1;
        Check(SolunaLinkedLogic.BudgetDeduction(matchingBudget,budgetCells,out agreedCell,out agreedValue,out agreedReason)&&agreedCell==0&&agreedValue==2,"Unanchored matching pair must fit the remaining quota");
        Check(budgetCells[0]==0&&budgetCells[1]==0,"Budget must not write into a board");
        var bentBudget=new SolunaLevel{size=6,links=new[]{new SolunaLink{a=0,b=1,same=false},new SolunaLink{a=1,b=7,same=true}}};
        Check(SolunaLinkedLogic.BudgetDeduction(bentBudget,budgetCells,out agreedCell,out agreedValue,out agreedReason)&&agreedCell==3&&agreedValue==2,"Bent group must count only its two cells on the active row, keeping the pair orientation unresolved");
        var pathLevel=new SolunaLevel{size=6,links=new[]{new SolunaLink{a=0,b=1,same=false},new SolunaLink{a=1,b=7,same=false}}};
        var pathCells=new int[36];pathCells[0]=1;
        Check(SolunaLinkedLogic.PathDeduction(pathLevel,pathCells,out agreedCell,out agreedValue,out agreedReason)&&agreedCell==7&&agreedValue==1,"Even opposite path endpoints must match across a bend");
        pathLevel.links[1].same=true;
        Check(SolunaLinkedLogic.PathDeduction(pathLevel,pathCells,out agreedCell,out agreedValue,out agreedReason)&&agreedCell==7&&agreedValue==2,"Odd opposite path endpoints must differ across a bend");
        pathCells[0]=0;
        Check(!SolunaLinkedLogic.PathDeduction(pathLevel,pathCells,out agreedCell,out agreedValue,out agreedReason),"Unanchored path must not invent an orientation");
        foreach(string proofFile in new[]{"Docs/levels211-260-validation.json","Docs/levels261-310-validation.json","Docs/levels311-360-validation.json","Docs/levels361-410-validation.json","Docs/levels411-460-validation.json","Docs/levels461-500-validation.json"})
        using(var proof=JsonDocument.Parse(File.ReadAllText(proofFile)))
        {
            foreach(var entry in proof.RootElement.GetProperty("levels").EnumerateArray())
            {
                var authored=levels[entry.GetProperty("id").GetInt32()-1];var state=(int[])authored.givens.Clone();
                foreach(var step in entry.GetProperty("walkthrough").EnumerateArray())
                {
                    int target=step.GetProperty("cell").GetInt32(),symbol=step.GetProperty("value").GetInt32();
                    Check(SolunaLogic.Deduction(authored,state,out agreedCell,out agreedValue,out agreedReason)&&agreedCell==target&&agreedValue==symbol,"C# walkthrough differs from independent Python proof");
                    var comparison=step.GetProperty("comparison");
                    if(comparison.ValueKind!=JsonValueKind.Null&&!comparison.TryGetProperty("kind",out var linkedKind))
                    {
                        int axis=comparison.GetProperty("axis").GetInt32(),line=comparison.GetProperty("line").GetInt32();
                        var expected=comparison.GetProperty("patterns").EnumerateArray().Select(p=>string.Join("",p.EnumerateArray().Select(v=>v.GetInt32()))).OrderBy(s=>s).ToArray();
                        var actual=SolunaLogic.LinePatterns(authored,state,axis,line).Select(p=>string.Join("",p)).OrderBy(s=>s).ToArray();
                        Check(actual.SequenceEqual(expected),"C# legal pattern set differs from Python enumeration");
                        Check(agreedReason.Contains("legal patterns"),"Line step must have an explained hint");
                    }
                    state[target]=symbol;
                }
                Check(state.SequenceEqual(authored.solution),"Independent walkthrough did not reach answer");
            }
        }
        var cadence=new SolunaCompletionCadence(10);
        cadence.RecordCompletion();Check(!SolunaAdPolicy.CanShowCompletion(2,false,true,20,cadence.LastFullscreenAt,false,cadence.CompletedSinceFullscreen),"One quick win should not trigger");
        cadence.RecordCompletion();Check(SolunaAdPolicy.CanShowCompletion(2,false,true,21,cadence.LastFullscreenAt,false,cadence.CompletedSinceFullscreen),"Two quick completions must trigger");
        Check(!SolunaAdPolicy.CanShowCompletion(2,false,false,21,cadence.LastFullscreenAt,false,cadence.CompletedSinceFullscreen),"Unavailable ads must never block play");
        cadence.FullscreenClosed(21,false);Check(cadence.CompletedSinceFullscreen==2&&cadence.LastFullscreenAt==10,"Failed show must retain the due opportunity");
        cadence.RecordCompletion();Check(SolunaAdPolicy.CanShowCompletion(3,false,true,22,cadence.LastFullscreenAt,false,cadence.CompletedSinceFullscreen),"Next completion must retry");
        cadence.FullscreenClosed(22,true);Check(cadence.CompletedSinceFullscreen==0,"Shown ad resets completion count");
        cadence.RecordCompletion();Check(SolunaAdPolicy.CanShowCompletion(4,false,true,82,cadence.LastFullscreenAt,false,cadence.CompletedSinceFullscreen),"A slow single completion must trigger at sixty seconds");
        for(int phase=0;phase<10;phase++)
        {
            Check(SolunaPhases.First(phase)==phase*50+1&&SolunaPhases.Last(phase)==(phase+1)*50,"Phase boundaries");
            Check(SolunaPhases.Unlocked(phase,id=>id<=phase*50),"Completed prior phase unlocks the road");
            if(phase>0)Check(!SolunaPhases.Unlocked(phase,id=>id<phase*50),"Incomplete prior road must stay locked");
            Check(SolunaPhases.ForLevel(phase*50+1)==phase&&SolunaPhases.ForLevel((phase+1)*50)==phase,"Level-to-phase mapping");
        }
        var connection=new SolunaConnectionPolicy();
        for(int i=1;i<=4;i++){connection.Completed(false);Check(!connection.RequiresConnection,"Connection gate appeared before five offline completions");}
        connection.Completed(false);Check(connection.RequiresConnection,"Five offline levels must require a connection");
        var resumed=new SolunaConnectionPolicy(connection.OfflineCompletions);Check(resumed.RequiresConnection,"Restart must preserve offline count");
        resumed.Retried(false);Check(resumed.RequiresConnection,"Failed retry must retain the gate");
        resumed.Retried(true);Check(!resumed.RequiresConnection&&resumed.OfflineCompletions==0,"Successful retry must clear the gate");
        resumed.Completed(false);resumed.Completed(true);Check(resumed.OfflineCompletions==0,"Online completion resets consecutive offline count");
        Check(new SolunaConnectionPolicy(-2).OfflineCompletions==0,"Corrupt negative offline count");
        var config=SolunaAdsConfig.Load();Check(!config.useTestAds&&!config.iosUseTestAds,"Production/test platform settings");
        string[] units={"ca-app-pub-8011674951494696/4291484168","ca-app-pub-8011674951494696/1565460508","ca-app-pub-8011674951494696/6339063005"};
        for(int placement=0;placement<3;placement++)
        {
            Check(config.ResolveUnit(placement,false,false)==units[placement],"Production unit mismatch");
            Check(config.ResolveUnit(placement,false,true).Contains("3940256099942544"),"Development test unit");
            Check(config.ResolveUnit(placement,true,false)==new[]{"ca-app-pub-8011674951494696/8533271063","ca-app-pub-8011674951494696/2291442130","ca-app-pub-8011674951494696/3807557992"}[placement],"iOS production unit");
            Check(config.ResolveUnit(placement,true,true).Contains("3940256099942544"),"iOS development test unit");
            Check(config.Unit(placement)==units[placement],"Android release selection");
        }
        UnityEngine.Debug.isDebugBuild=true;Check(config.Unit(0).Contains("3940256099942544"),"Development flag ignored");
        Check(SolunaHintWallet.TrySpend(4)&&SolunaHintWallet.Credits==0,"Introductory free hints");
        Check(!SolunaHintWallet.TrySpend(5),"Empty wallet spends credits");SolunaHintWallet.GrantReward();Check(SolunaHintWallet.Credits==3,"Reward amount");
        Check(SolunaHintWallet.TrySpend(5)&&SolunaHintWallet.Credits==2,"Hint credit spend");
        Check(SolunaAdPolicy.BannerEligible(1)&&!SolunaAdPolicy.CompletionEligible(1)&&SolunaAdPolicy.CompletionEligible(2),"Ad thresholds");
        Check(!SolunaAdPolicy.CanShowCompletion(6,false,true,59,0,false)&&SolunaAdPolicy.CanShowCompletion(6,false,true,60,0,false),"Fullscreen gap");
        string result=$"PASS: {checks} checks against the actual C# puzzle engine and ad policy. All {levels.Length} unique puzzles solve by direct rules, linked-group budgets, anchored path parity and legal-line agreement; givens, cycle, Undo, undoable Clear, atomic drag, revision-safe restore, conflicts, and answer-independent hints, production/test unit routing, hint credits and ad thresholds pass. Chapter-specific deductions, independent Python walkthrough parity, consensus witnesses and hint nonmutation pass.\nFor Unity-specific interaction results, see Docs/unity-validation.txt when present.\n";
        File.WriteAllText("Docs/runtime-validation.txt",result);Console.WriteLine(result);
    }
}
