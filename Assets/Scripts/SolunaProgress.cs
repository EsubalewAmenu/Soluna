using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soluna
{
    public static class SolunaProgress
    {
        public static void Reset(bool rescheduleReminders=true)
        {
            for(int id=1;id<=SolunaCampaign.Levels.Length;id++)
            {
                foreach(string key in new[]{SolunaGame.SavePrefix+"Complete."+id,SolunaGame.SavePrefix+"Board."+id,
                    SolunaMastery.Prefix+"Stars."+id,SolunaMastery.Prefix+"Hints."+id,
                    SolunaLevelTime.Key(id)+".Elapsed",SolunaLevelTime.Key(id)+".Best"})PlayerPrefs.DeleteKey(key);
            }
            var dates=new HashSet<string>(PlayerPrefs.GetString(SolunaDaily.Prefix+"Dates","").Split('|'));
            // Previous versions only offered today's puzzle, so this also clears old unfinished daily boards.
            for(var day=SolunaDaily.Epoch.Date;day<=DateTime.Today;day=day.AddDays(1))dates.Add(SolunaDaily.Stamp(day));
            dates.Add(SolunaDaily.Stamp(DateTime.Today));
            foreach(string stamp in dates)
                foreach(string suffix in new[]{"Board."+stamp,"Done."+stamp,"Time."+stamp+".Elapsed","Time."+stamp+".Best"})PlayerPrefs.DeleteKey(SolunaDaily.Prefix+suffix);
            PlayerPrefs.DeleteKey(SolunaDaily.Prefix+"Dates");PlayerPrefs.DeleteKey(SolunaGame.SavePrefix+"Selected");PlayerPrefs.Save();
            if(rescheduleReminders)SolunaReminders.DailyCompleted();
        }
    }
}
