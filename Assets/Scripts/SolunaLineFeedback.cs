using System.Collections.Generic;
using System.Linq;

namespace Soluna
{
    public sealed partial class SolunaGame
    {
        private HashSet<int> completedLines;
        private void CheckCompletedLines()
        {
            int n=Puzzle.Level.size;var valid=new HashSet<int>();var conflicts=Puzzle.ConflictCells();
            for(int line=0;line<n*2;line++)
            {
                var cells=Enumerable.Range(0,n).Select(i=>line<n?line*n+i:i*n+line-n).ToArray();
                if(cells.All(i=>Puzzle.Cells[i]!=0&&!conflicts.Contains(i))&&cells.Count(i=>Puzzle.Cells[i]==1)==n/2)valid.Add(line);
            }
            if(completedLines!=null&&!Puzzle.Solved&&valid.Except(completedLines).Any())presentation.LineComplete();
            completedLines=valid;
        }
    }
}
