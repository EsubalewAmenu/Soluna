using System;
using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    public sealed partial class SolunaGame
    {
        private GameObject completionOverlay;
        private Text shareFeedback;
        private float nextShareAt;
        public bool CompletionVisible=>completionOverlay!=null&&completionOverlay.activeSelf;
        private void ShowCompletionPopup()
        {
            if(Puzzle==null||!Puzzle.Solved||completionPending||ads.Busy||CompletionVisible)return;
            dragBoard.Cancel();
            if(completionOverlay!=null)Destroy(completionOverlay);
            completionOverlay=Modal("Level complete popup",new Vector2(880,850));var panel=completionOverlay.transform.Find("Panel");
            var sun=Box("Completion sun",panel,new Vector2(95,75),new Vector2(0,320));sun.gameObject.AddComponent<CelestialGraphic>().color=Accent;
            bool final=!IsDaily&&SelectedLevel==SolunaCampaign.Levels.Length;
            Label(final?"All available puzzles complete!":IsDaily?"Daily puzzle complete!":"Beautifully solved!",panel,40,new Vector2(800,75),new Vector2(0,225),Accent);
            string detail=IsDaily?SelectedDailyDate.Value.ToString("dd MMM yyyy")+" · "+DayCount(SolunaDaily.Streak(DateTime.Today))+" streak":final?
                "You've finished the first "+SolunaCampaign.Levels.Length+" levels. More are planned!":"Level "+SelectedLevel.ToString("00")+" complete · All lines balanced";
            Label(detail,panel,27,new Vector2(790,55),new Vector2(0,170),Ink);
            Label("Time "+SolunaLevelTime.Format(elapsedSeconds,true)+" · "+(newBestTime?"New best!":"Best "+SolunaLevelTime.Format(SolunaLevelTime.Best(timeKey),true)),panel,24,new Vector2(790,45),new Vector2(0,115),Accent);
            if(!IsDaily)
            {
                Stars(panel,SolunaMastery.Score(SolunaMastery.Hints(SelectedLevel)),new Vector2(0,60),44,60);
                Label("Best: "+SolunaMastery.Stars(SelectedLevel)+" / 3 stars · No time pressure",panel,20,new Vector2(790,30),new Vector2(0,12),Ink);
            }
            string destination=IsDaily?"Back to your puzzles  →":final?"Back to your puzzles  →":"Next Level · "+(SelectedLevel+1).ToString("00")+"  →";
            var advance=PanelButton(panel,destination,new Vector2(720,85),new Vector2(0,-60),()=>{
                if(completionPending||ads.Busy)return;
                if(!IsDaily&&SelectedLevel<SolunaCampaign.Levels.Length)OpenLevel(SelectedLevel+1);else Home();
            },Accent);advance.gameObject.name="Completion next button";advance.GetComponentInChildren<Text>().color=Color.white;
            var share=PanelButton(panel,"Share your puzzle",new Vector2(720,85),new Vector2(0,-165),ShareCompletedLevel,Color.white);share.gameObject.name="Completion share button";
            shareFeedback=Label("Invite a friend to their next logic adventure.",panel,23,new Vector2(780,105),new Vector2(0,-265),Ink);
            PanelButton(panel,"View board",new Vector2(400,60),new Vector2(0,-365),()=>{completionOverlay.SetActive(false);Refresh();},Color.white);
            next.gameObject.SetActive(false);
        }
        private void ShareCompletedLevel()
        {
            if(!CompletionVisible||!Puzzle.Solved||completionPending||ads.Busy||Time.unscaledTime<nextShareAt)return;
            nextShareAt=Time.unscaledTime+1;
            string feedback;SolunaShare.Open(SolunaShare.Text(SelectedLevel,SelectedDailyDate),out feedback);shareFeedback.text=feedback;
        }
    }
}
