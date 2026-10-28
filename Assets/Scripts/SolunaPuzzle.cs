using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Soluna
{
    [Serializable] public sealed class SolunaLink { public int a, b; public bool same; }
    [Serializable] public sealed class SolunaBoardState { public int revision; public int[] cells; }
    [Serializable] public sealed class SolunaLevel
    {
        public int id, size, revision;
        public string title, introduction, focus;
        // 0 = empty, 1 = sun, 2 = moon. Givens are a full board-shaped array.
        public int[] givens, solution;
        public SolunaLink[] links = new SolunaLink[0];
        public void Validate()
        {
            if(id<1 || size<4 || size>12 || size%2!=0 || revision<1 || givens==null || givens.Length!=size*size ||
                solution==null || solution.Length!=size*size || givens.Any(v=>v<0||v>2) || solution.Any(v=>v<1||v>2))
                throw new ArgumentException("Invalid Soluna level data.");
            if(links==null)links=new SolunaLink[0];
            var edges=new HashSet<string>();
            foreach(var link in links)
            {
                if(link==null || link.a<0 || link.b<0 || link.a>=givens.Length || link.b>=givens.Length ||
                    Math.Abs(link.a/size-link.b/size)+Math.Abs(link.a%size-link.b%size)!=1 ||
                    !edges.Add(Math.Min(link.a,link.b)+":"+Math.Max(link.a,link.b)))
                    throw new ArgumentException("Links must join distinct adjacent cells exactly once.");
            }
            if(givens.Where((v,i)=>v!=0&&v!=solution[i]).Any() || SolunaLogic.Conflicts(this,solution).Count>0)
                throw new ArgumentException("Stored solution violates clues or rules.");
            if(CountSolutions()!=1)throw new ArgumentException("Puzzle must have exactly one solution.");
            var board=(int[])givens.Clone();int cell,value;string reason;
            while(SolunaLogic.Deduction(this,board,out cell,out value,out reason))board[cell]=value;
            if(board.Any(v=>v==0))throw new ArgumentException("Campaign puzzles must be solvable with explained logical deductions.");
        }
        public int CountSolutions(int limit=2)=>SolunaLogic.Count(this,givens,limit);
    }
    public static class SolunaCampaign
    {
        public const int PlannedLevelCount=500;
        public const int ReleasedLevelCount=500;
        private static SolunaLevel[] cached;
        public static SolunaLevel[] Levels
        {
            get
            {
                if(cached!=null)return cached;
                var levels=Resources.LoadAll<TextAsset>("SolunaLevels").Select(a=>JsonUtility.FromJson<SolunaLevel>(a.text)).OrderBy(l=>l.id).ToArray();
                if(levels.Length!=ReleasedLevelCount)throw new ArgumentException("Campaign asset count does not match its release catalog.");
                for(int i=0;i<levels.Length;i++){if(levels[i].id!=i+1)throw new ArgumentException("Campaign IDs must be consecutive.");levels[i].Validate();}
                return cached=levels;
            }
        }
    }
    public static class SolunaLogic
    {
        public static HashSet<int> Conflicts(SolunaLevel level,int[] cells)
        {
            int n=level.size;var bad=new HashSet<int>();
            for(int axis=0;axis<2;axis++)for(int line=0;line<n;line++)
            {
                var indices=Enumerable.Range(0,n).Select(p=>axis==0?line*n+p:p*n+line).ToArray();
                for(int v=1;v<=2;v++)
                    if(indices.Count(i=>cells[i]==v)>n/2)foreach(int i in indices.Where(i=>cells[i]==v))bad.Add(i);
                for(int p=0;p<n-2;p++)
                    if(cells[indices[p]]!=0&&cells[indices[p]]==cells[indices[p+1]]&&cells[indices[p]]==cells[indices[p+2]])
                        for(int j=0;j<3;j++)bad.Add(indices[p+j]);
            }
            foreach(var link in level.links)
                if(cells[link.a]!=0&&cells[link.b]!=0&&((cells[link.a]==cells[link.b])!=link.same)){bad.Add(link.a);bad.Add(link.b);}
            return bad;
        }
        // Candidate checks only inspect the four published rules, never the authored solution.
        public static int Mask(SolunaLevel level,int[] cells,int cell)
        {
            int mask=0,old=cells[cell];
            for(int v=1;v<=2;v++){cells[cell]=v;if(Conflicts(level,cells).Count==0)mask|=1<<v;}
            cells[cell]=old;return mask;
        }
        public static bool Deduction(SolunaLevel level,int[] cells,out int cell,out int value,out string reason)
        {
            if(level.id>=261&&(level.focus=="parity"||level.focus=="finale"||(level.id>=311&&level.focus=="chains"))&&SolunaLinkedLogic.PathDeduction(level,cells,out cell,out value,out reason))return true;
            for(int i=0;i<cells.Length;i++)if(cells[i]==0)
            {
                int mask=Mask(level,cells,i);
                if(mask!=2&&mask!=4)continue;
                cell=i;value=mask==2?1:2;
                cells[i]=3-value;reason=Violation(level,cells);cells[i]=0;
                reason="R"+(i/level.size+1)+" C"+(i%level.size+1)+" must be a "+(value==1?"sun":"moon")+". "+reason;
                return true;
            }
            if(level.id>=261&&SolunaLinkedLogic.BudgetDeduction(level,cells,out cell,out value,out reason))return true;
            if(LineDeduction(level,cells,out cell,out value,out reason))return true;
            cell=-1;value=0;reason="Look for a pair, a gap, a completed count, a link, or agreement among legal line patterns.";return false;
        }
        // Enumerate one line only. This proves agreement from the published rules;
        // it never reads the authored answer or searches full-board solutions.
        public static bool LineDeduction(SolunaLevel level,int[] cells,out int cell,out int value,out string reason)
        {
            cell=-1;value=0;reason="";
            if(Conflicts(level,cells).Count>0)return false;
            int n=level.size;
            for(int axis=0;axis<2;axis++)for(int line=0;line<n;line++)
            {
                int[] indices=Enumerable.Range(0,n).Select(p=>axis==0?line*n+p:p*n+line).ToArray();
                if(indices.All(i=>cells[i]!=0))continue;
                var options=LinePatterns(level,cells,axis,line);
                if(options.Count==0){cell=-1;value=0;reason="";return false;} // No inference on an inconsistent board.
                if(cell>=0)continue;
                for(int p=0;p<n;p++)if(cells[indices[p]]==0)
                {
                    int agreed=options[0][p];
                    if(options.Any(pattern=>pattern[p]!=agreed))continue;
                    cell=indices[p];value=agreed;
                    string name=(axis==0?"row ":"column ")+(line+1);
                    reason="R"+(cell/n+1)+" C"+(cell%n+1)+" must be a "+(value==1?"sun":"moon")+". "+
                        "All legal patterns for "+name+" agree here ("+options.Count+" remaining). Balance, triples, clues, links and crossing cells filter the patterns.";
                    break;
                }
            }
            return cell>=0;
        }
        public static List<int[]> LinePatterns(SolunaLevel level,int[] cells,int axis,int line)
        {
            int n=level.size;
            if(axis<0||axis>1||line<0||line>=n)throw new ArgumentOutOfRangeException();
            var results=new List<int[]>();
            int[] trial=(int[])cells.Clone();
            for(int bits=0;bits<(1<<n);bits++)
            {
                int suns=0;var pattern=new int[n];bool matches=true;
                for(int p=0;p<n;p++)
                {
                    int i=axis==0?line*n+p:p*n+line;
                    int symbol=(bits&(1<<p))==0?1:2;pattern[p]=symbol;if(symbol==1)suns++;
                    if(cells[i]!=0&&cells[i]!=symbol){matches=false;break;}
                    trial[i]=symbol;
                }
                if(!matches||suns!=n/2||Conflicts(level,trial).Count>0)continue;
                results.Add(pattern);
            }
            return results;
        }
        private static string Violation(SolunaLevel level,int[] cells)
        {
            foreach(var link in level.links)
                if(cells[link.a]!=0&&cells[link.b]!=0&&((cells[link.a]==cells[link.b])!=link.same))
                    return link.same?"The = link requires matching symbols.":"The × link requires opposite symbols.";
            int n=level.size;
            for(int axis=0;axis<2;axis++)for(int line=0;line<n;line++)
            {
                var values=Enumerable.Range(0,n).Select(p=>cells[axis==0?line*n+p:p*n+line]).ToArray();
                string name=(axis==0?"Row ":"Column ")+(line+1);
                for(int p=0;p<n-2;p++)if(values[p]!=0&&values[p]==values[p+1]&&values[p]==values[p+2])
                    return "The opposite symbol would make three identical symbols in "+name.ToLowerInvariant()+".";
                if(values.Count(v=>v==1)>n/2||values.Count(v=>v==2)>n/2)return name+" needs exactly "+n/2+" suns and "+n/2+" moons.";
            }
            return "Follow the balance and adjacency rules.";
        }
        public static int Count(SolunaLevel level,int[] initial,int limit=2)
        {
            if(limit<1)return 0;
            int[] cells=(int[])initial.Clone();return Search(level,cells,limit);
        }
        private static int Search(SolunaLevel level,int[] cells,int limit)
        {
            if(Conflicts(level,cells).Count>0)return 0;
            var forced=new List<int>();int target=-1,mask=0;
            for(int i=0;i<cells.Length;i++)if(cells[i]==0)
            {
                int options=Mask(level,cells,i);
                if(options==0){foreach(int f in forced)cells[f]=0;return 0;}
                if(options==2||options==4){cells[i]=options==2?1:2;forced.Add(i);i=-1;target=-1;}
                else{target=i;mask=options;}
            }
            int count=0;
            if(target<0)count=1;
            else for(int v=1;v<=2&&count<limit;v++)if((mask&(1<<v))!=0)
            {cells[target]=v;count+=Search(level,cells,limit-count);cells[target]=0;}
            foreach(int f in forced)cells[f]=0;return count;
        }
    }
    public sealed class SolunaPuzzle
    {
        public SolunaLevel Level {get;}
        public int[] Cells {get;private set;}
        private readonly Stack<SolunaBoardState> history=new Stack<SolunaBoardState>();
        private SolunaBoardState stroke;
        private bool strokeRecorded;
        public bool CanUndo=>history.Count>0;
        public int FilledCount=>Cells.Count(v=>v!=0);
        public bool Solved=>FilledCount==Cells.Length&&ConflictCells().Count==0;
        public SolunaPuzzle(SolunaLevel level){Level=level;Cells=(int[])level.givens.Clone();}
        public bool IsGiven(int cell)=>cell>=0&&cell<Cells.Length&&Level.givens[cell]!=0;
        public bool CanCycle(int cell)=>cell>=0&&cell<Cells.Length&&!IsGiven(cell)&&!Solved;
        public void Cycle(int cell)
        {if(!CanCycle(cell)||stroke!=null)return;history.Push(Capture());Cells[cell]=(Cells[cell]+1)%3;}
        public void BeginMarkStroke(){if(stroke==null){stroke=Capture();strokeRecorded=false;}}
        public bool Paint(int cell,int value)
        {
            if(value<0||value>2||!CanCycle(cell)||Cells[cell]==value)return false;
            if(stroke==null)history.Push(Capture());else if(!strokeRecorded){history.Push(stroke);strokeRecorded=true;}
            Cells[cell]=value;return true;
        }
        public void EndMarkStroke(){stroke=null;strokeRecorded=false;}
        public void Undo(){EndMarkStroke();if(CanUndo)Cells=(int[])history.Pop().cells.Clone();}
        public void Clear()
        {
            EndMarkStroke();if(Cells.SequenceEqual(Level.givens))return;
            history.Push(Capture());Cells=(int[])Level.givens.Clone();
        }
        public SolunaBoardState Capture()=>new SolunaBoardState{revision=Level.revision,cells=(int[])Cells.Clone()};
        public bool Restore(SolunaBoardState state)
        {
            if(state==null||state.revision!=Level.revision||state.cells==null||state.cells.Length!=Cells.Length||
                state.cells.Any(v=>v<0||v>2)||Level.givens.Where((v,i)=>v!=0&&state.cells[i]!=v).Any())return false;
            EndMarkStroke();Cells=(int[])state.cells.Clone();history.Clear();return true;
        }
        public HashSet<int> ConflictCells()=>SolunaLogic.Conflicts(Level,Cells);
        public string Guidance(out int highlighted){highlighted=-1;return Level.introduction;}
        public string ConflictExplanation()=>ConflictCells().Count>0?"Check the red cells: balance each line, avoid triples, and follow every link.":"";
        public sealed class HintGroup
        {
            public int[] Cells;public int Value;public string Message;
            public string Explain(int remaining)=>Message;
        }
        public HintGroup GroupedHint()
        {
            string message;int cell=-1,value=0;
            if(ConflictCells().Count>0)message="The red cells break a rule. Change one or use Undo. This check is free.";
            else if(SolunaLogic.Count(Level,Cells,1)==0)message="These entries leave no legal completion. Use Undo or Clear to reconsider. This check is free.";
            else if(Solved)message="Every row and column is balanced. Well done!";
            else SolunaLogic.Deduction(Level,Cells,out cell,out value,out message);
            return new HintGroup{Cells=cell<0?new int[0]:new[]{cell},Value=value,Message=message};
        }
    }
}
