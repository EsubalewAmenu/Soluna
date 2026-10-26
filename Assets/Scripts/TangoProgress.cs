using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tango
{
    public static class TangoProgress
    {
        public static void Reset(bool rescheduleReminders=true)
        {
            for(int id=1;id<=TangoCampaign.Levels.Length;id++)
            {
                foreach(string key in new[]{TangoGame.SavePrefix+"Complete."+id,TangoGame.SavePrefix+"Board."+id,
                    TangoMastery.Prefix+"Stars."+id,TangoMastery.Prefix+"Hints."+id,
                    TangoLevelTime.Key(id)+".Elapsed",TangoLevelTime.Key(id)+".Best"})PlayerPrefs.DeleteKey(key);
            }
            var dates=new HashSet<string>(PlayerPrefs.GetString(TangoDaily.Prefix+"Dates","").Split('|'));
            // Previous versions only offered today's puzzle, so this also clears old unfinished daily boards.
            for(var day=TangoDaily.Epoch.Date;day<=DateTime.Today;day=day.AddDays(1))dates.Add(TangoDaily.Stamp(day));
            dates.Add(TangoDaily.Stamp(DateTime.Today));
            foreach(string stamp in dates)
                foreach(string suffix in new[]{"Board."+stamp,"Done."+stamp,"Time."+stamp+".Elapsed","Time."+stamp+".Best"})PlayerPrefs.DeleteKey(TangoDaily.Prefix+suffix);
            PlayerPrefs.DeleteKey(TangoDaily.Prefix+"Dates");PlayerPrefs.DeleteKey(TangoGame.SavePrefix+"Selected");PlayerPrefs.Save();
            if(rescheduleReminders)TangoReminders.DailyCompleted();
        }
    }
}
