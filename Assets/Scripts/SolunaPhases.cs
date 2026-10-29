using System;

namespace Soluna
{
    public static class SolunaPhases
    {
        public const int LevelsPerPhase=50,Count=10;
        public static readonly string[] Names={"First Light","Golden Trails","Moonrise","Wide Horizons","Quiet Orbits","Starlit Paths","Celestial Weave","Nightfall","Distant Harmony","Perfect Balance"};
        public static int ForLevel(int level)=>Math.Max(0,Math.Min(Count-1,(level-1)/LevelsPerPhase));
        public static int First(int phase)=>phase*LevelsPerPhase+1;
        public static int Last(int phase)=>(phase+1)*LevelsPerPhase;
        public static bool Unlocked(int phase,Func<int,bool> completed)
        {
            if(phase<0||phase>=Count)return false;
            for(int id=1;id<First(phase);id++)if(!completed(id))return false;
            return true;
        }
    }
}
