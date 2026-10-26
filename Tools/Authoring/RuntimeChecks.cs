// Standalone checks compile the actual runtime puzzle source with file-loading shims only.
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Tango;
namespace UnityEngine
{
    public class TextAsset {public string text;}
    public static class Resources
    {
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
        var levels=TangoCampaign.Levels;Check(levels.Length==10,"Wrong campaign count");
        foreach(var level in levels)
        {
            level.Validate();Check(level.CountSolutions()==1,"Nonunique");
            var puzzle=new TangoPuzzle(level);int given=Array.FindIndex(level.givens,v=>v>0),blank=Array.FindIndex(level.givens,v=>v==0);
            puzzle.Cycle(given);Check(puzzle.Cells.SequenceEqual(level.givens)&&!puzzle.CanUndo,"Given mutable");
            puzzle.Cycle(blank);Check(puzzle.Cells[blank]==1,"Sun cycle");puzzle.Cycle(blank);Check(puzzle.Cells[blank]==2,"Moon cycle");puzzle.Cycle(blank);Check(puzzle.Cells[blank]==0,"Clear cycle");
            puzzle.Undo();Check(puzzle.Cells[blank]==2,"Undo");puzzle.Clear();Check(puzzle.Cells.SequenceEqual(level.givens),"Clear");puzzle.Undo();Check(puzzle.Cells[blank]==2,"Undo clear");puzzle.Clear();
            var saved=puzzle.Capture();Check(new TangoPuzzle(level).Restore(saved),"Restore");saved.cells[given]=0;Check(!puzzle.Restore(saved),"Fixed clue corruption");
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
        var test=new TangoLevel{size=6,links=Array.Empty<TangoLink>()};var cells=new int[36];cells[0]=cells[1]=cells[2]=1;Check(TangoLogic.Conflicts(test,cells).SetEquals(new[]{0,1,2}),"Horizontal triples");
        cells=new int[36];cells[0]=cells[6]=cells[12]=2;Check(TangoLogic.Conflicts(test,cells).Count==3,"Vertical triples");
        cells=new int[36];foreach(int c in new[]{0,1,3,4})cells[c]=1;Check(TangoLogic.Conflicts(test,cells).Count==4,"Horizontal balance");
        cells=new int[36];foreach(int c in new[]{0,6,18,24})cells[c]=2;Check(TangoLogic.Conflicts(test,cells).Count==4,"Vertical balance");
        test.links=new[]{new TangoLink{a=0,b=1,same=true}};cells=new int[36];cells[0]=1;cells[1]=2;Check(TangoLogic.Conflicts(test,cells).Count==2,"Equal link");test.links[0].same=false;cells[1]=1;Check(TangoLogic.Conflicts(test,cells).Count==2,"Opposite link");
        string result=$"PASS: {checks} checks against the actual C# TangoPuzzle.cs. All ten unique puzzles solve by direct rules; givens, cycle, Undo, undoable Clear, atomic drag, revision-safe restore, conflicts, and answer-independent hints pass.\nUnity UI validation was not executed: local Unity licensing IPC could not initialize.\n";
        File.WriteAllText("Docs/runtime-validation.txt",result);Console.WriteLine(result);
    }
}
