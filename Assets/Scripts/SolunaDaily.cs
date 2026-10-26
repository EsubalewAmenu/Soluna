using System;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Soluna
{
    public static class SolunaDaily
    {
        public const string Prefix="SolunaDaily.v1.";
        public static int PoolSize=>SolunaCampaign.Levels.Length;
        public static readonly DateTime Epoch=new DateTime(2026,10,26);
        public static string Stamp(DateTime date)=>date.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture);
        public static string BoardKey(DateTime date)=>Prefix+"Board."+Stamp(date);
        public static string CompleteKey(DateTime date)=>Prefix+"Done."+Stamp(date);
        public static bool Completed(DateTime date)=>PlayerPrefs.GetInt(CompleteKey(date),0)==1;
        public static int Index(DateTime date)=>((date.Date-Epoch).Days%PoolSize+PoolSize)%PoolSize+1;
        public static SolunaLevel Level(DateTime date)
        {
            return SolunaCampaign.Levels[Index(date)-1];
        }
        public static SolunaPuzzle Load(DateTime date)
        {
            var puzzle=new SolunaPuzzle(Level(date));
            if(Completed(date)){PlayerPrefs.DeleteKey(BoardKey(date));SolunaLevelTime.Replay(SolunaLevelTime.Key(0,date));return puzzle;}
            try{puzzle.Restore(JsonUtility.FromJson<SolunaBoardState>(PlayerPrefs.GetString(BoardKey(date),"{}")));}
            catch(ArgumentException){PlayerPrefs.DeleteKey(BoardKey(date));}
            return puzzle;
        }
        public static void Complete(DateTime date)
        {
            string stamp=Stamp(date);
            var dates=PlayerPrefs.GetString(Prefix+"Dates","").Split('|').Where(s=>s.Length>0).Append(stamp).Distinct().OrderBy(s=>s);
            PlayerPrefs.SetString(Prefix+"Dates",string.Join("|",dates));
            PlayerPrefs.SetInt(CompleteKey(date),1);PlayerPrefs.Save();
            SolunaReminders.DailyCompleted();
        }
        public static int Streak(DateTime today)
        {
            var day=Completed(today)?today.Date:today.Date.AddDays(-1);int count=0;
            while(Completed(day)&&count<100000){count++;day=day.AddDays(-1);}
            return count;
        }
        public static int BestStreak()
        {
            DateTime last=DateTime.MinValue;int run=0,best=0;
            foreach(string stamp in PlayerPrefs.GetString(Prefix+"Dates","").Split('|').Distinct().OrderBy(s=>s))
            {
                DateTime day;
                if(!DateTime.TryParseExact(stamp,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out day)||!Completed(day))continue;
                run=(day-last).Days==1?run+1:1;last=day;best=Math.Max(best,run);
            }
            return best;
        }
    }
}
