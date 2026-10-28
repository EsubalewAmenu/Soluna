using System;
using System.Collections.Generic;
using System.Linq;

namespace Soluna
{
    // Linked groups have two orientations. Budgets count only members on the
    // active line, even when the rest of a group bends into other lines.
    public static class SolunaLinkedLogic
    {
        private sealed class Graph
        {
            public List<int>[] neighbors;
            public int[] group,parity;
            public List<List<int>> members=new List<List<int>>();
            public List<int[]> options=new List<int[]>();
        }
        private static Graph Build(SolunaLevel level,int[] cells)
        {
            var graph=new Graph{neighbors=Enumerable.Range(0,cells.Length).Select(_=>new List<int>()).ToArray(),group=Enumerable.Repeat(-1,cells.Length).ToArray(),parity=new int[cells.Length]};
            foreach(var link in level.links){graph.neighbors[link.a].Add(link.b);graph.neighbors[link.b].Add(link.a);}
            for(int root=0;root<cells.Length;root++)
            {
                if(graph.group[root]>=0)continue;
                int id=graph.members.Count;var members=new List<int>();var queue=new Queue<int>();queue.Enqueue(root);graph.group[root]=id;
                while(queue.Count>0)
                {
                    int cell=queue.Dequeue();members.Add(cell);
                    foreach(int other in graph.neighbors[cell])
                    {
                        var link=level.links.First(e=>(e.a==cell&&e.b==other)||(e.b==cell&&e.a==other));
                        int parity=graph.parity[cell]^(link.same?0:1);
                        if(graph.group[other]>=0){if(graph.parity[other]!=parity)return null;}
                        else{graph.group[other]=id;graph.parity[other]=parity;queue.Enqueue(other);}
                    }
                }
                int[] options=new[]{1,2}.Where(v=>members.All(i=>cells[i]==0||cells[i]==(graph.parity[i]==0?v:3-v))).ToArray();
                if(options.Length==0)return null;
                graph.members.Add(members);graph.options.Add(options);
            }
            return graph;
        }
        private static string Position(int cell,int n)=>"R"+(cell/n+1)+"C"+(cell%n+1);
        public static bool PathDeduction(SolunaLevel level,int[] cells,out int cell,out int value,out string reason)
        {
            cell=-1;value=0;reason="";
            var graph=Build(level,cells);if(graph==null)return false;
            for(int anchor=0;anchor<cells.Length;anchor++)
            {
                if(cells[anchor]==0)continue;
                var paths=new Dictionary<int,List<int>>{{anchor,new List<int>{anchor}}};var queue=new Queue<int>();queue.Enqueue(anchor);
                while(queue.Count>0)
                {
                    int current=queue.Dequeue();
                    foreach(int other in graph.neighbors[current])
                    {
                        if(paths.ContainsKey(other))continue;
                        var path=new List<int>(paths[current]);path.Add(other);paths[other]=path;queue.Enqueue(other);
                        if(cells[other]!=0||path.Count<3)continue;
                        int flips=0;
                        for(int p=1;p<path.Count;p++)if(!level.links.First(e=>(e.a==path[p-1]&&e.b==path[p])||(e.b==path[p-1]&&e.a==path[p])).same)flips++;
                        cell=other;value=flips%2==0?cells[anchor]:3-cells[anchor];
                        reason=Position(cell,level.size)+" must be a "+(value==1?"sun":"moon")+". Linked path "+string.Join(" → ",path.Select(i=>Position(i,level.size)))+" has "+flips+" × signs: "+(flips%2==0?"endpoints match.":"endpoints differ.");
                        return true;
                    }
                }
            }
            return false;
        }
        public static bool BudgetDeduction(SolunaLevel level,int[] cells,out int cell,out int value,out string reason)
        {
            cell=-1;value=0;reason="";
            if(SolunaLogic.Conflicts(level,cells).Count>0)return false;
            var graph=Build(level,cells);if(graph==null)return false;
            int n=level.size;
            for(int axis=0;axis<2;axis++)for(int line=0;line<n;line++)
            {
                int[] indices=Enumerable.Range(0,n).Select(p=>axis==0?line*n+p:p*n+line).ToArray();
                int[] groups=indices.Select(i=>graph.group[i]).Distinct().ToArray();
                int[] reserved=groups.Where(g=>graph.options[g].Length==2&&indices.Count(i=>graph.group[i]==g)>=2).ToArray();
                if(reserved.Length==0)continue;
                var masks=new int[n];var assignment=new int[graph.members.Count];
                Action<int,int> visit=null;
                visit=(k,suns)=>
                {
                    if(suns>n/2)return;
                    if(k==groups.Length)
                    {
                        if(suns!=n/2)return;
                        for(int p=0;p<n;p++){int i=indices[p],v=assignment[graph.group[i]];masks[p]|=1<<(graph.parity[i]==0?v:3-v);}
                        return;
                    }
                    int group=groups[k];
                    foreach(int v in graph.options[group])
                    {
                        assignment[group]=v;
                        int count=indices.Count(i=>graph.group[i]==group&&(graph.parity[i]==0?v:3-v)==1);
                        visit(k+1,suns+count);
                    }
                };
                visit(0,0);
                for(int p=0;p<n;p++)if(cells[indices[p]]==0&&(masks[p]==2||masks[p]==4))
                {
                    cell=indices[p];value=masks[p]==2?1:2;
                    string members=string.Join("/",indices.Where(i=>reserved.Contains(graph.group[i])).Select(i=>Position(i,n)));
                    reason=Position(cell,n)+" must be a "+(value==1?"sun":"moon")+". Linked groups "+members+" must fit "+n/2+" of each in "+(axis==0?"row ":"column ")+(line+1)+". Count only group cells in this line.";
                    return true;
                }
            }
            return false;
        }
    }
}
