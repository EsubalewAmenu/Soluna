#if UNITY_EDITOR
using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Soluna.Editor
{
    public static class SolunaRedesignChecks
    {
        [Serializable]public class Pref {public bool exists;public string text;public int number;public float real;}
        static int assertions;
        static void Check(bool value,string message){assertions++;if(!value)throw new Exception(message);}
        static void Select(int id)=>typeof(SolunaGame).GetProperty("SelectedLevel").SetValue(null,id);
        static FieldInfo Field(string name)=>typeof(SolunaGame).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance);
        static SolunaGame Build(bool gameplay,int id=1)
        {
            Select(id);var go=new GameObject("Soluna redesign test");var game=go.AddComponent<SolunaGame>();game.Build(gameplay);return game;
        }
        static void Render(SolunaGame game,string name)=>SolunaValidation.Render(game,"Docs/Previews/redesign-"+name+".png");
        [MenuItem("Tools/Soluna/Preview Redesign")]
        public static void Preview()
        {
            Check(!EditorApplication.isPlayingOrWillChangePlaymode,"Stop Play mode before running UI checks.");assertions=0;
            Directory.CreateDirectory("Docs/Previews");
            int oldLevel=SolunaGame.SelectedLevel;var oldDaily=SolunaGame.SelectedDailyDate;
            var keys=new List<string>{SolunaGame.SavePrefix+"Selected",SolunaHintWallet.Key,"Soluna.Settings.Dark"};
            for(int id=1;id<=500;id++)keys.AddRange(new[]{SolunaGame.SavePrefix+"Complete."+id,SolunaGame.SavePrefix+"Board."+id,SolunaMastery.Prefix+"Stars."+id,SolunaMastery.Prefix+"Hints."+id,SolunaLevelTime.Key(id)+".Elapsed",SolunaLevelTime.Key(id)+".Best"});
            var saved=keys.ToDictionary(k=>k,k=>new Pref{exists=PlayerPrefs.HasKey(k),text=PlayerPrefs.GetString(k,""),number=PlayerPrefs.GetInt(k,0),real=PlayerPrefs.GetFloat(k,0)});
            var ads=SolunaAds.Instance;var cadenceField=typeof(SolunaAds).GetField("cadence",BindingFlags.NonPublic|BindingFlags.Instance);var oldCadence=cadenceField.GetValue(ads);bool oldUnavailable=ads.SimulateUnavailable,oldLogging=Debug.unityLogger.logEnabled;
            var games=new List<SolunaGame>();
            try
            {
                Debug.unityLogger.logEnabled=false;typeof(SolunaGame).GetProperty("SelectedDailyDate").SetValue(null,null);
                for(int id=1;id<=500;id++){PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,0);PlayerPrefs.DeleteKey(SolunaGame.SavePrefix+"Board."+id);PlayerPrefs.SetInt(SolunaMastery.Prefix+"Stars."+id,0);PlayerPrefs.SetInt(SolunaMastery.Prefix+"Hints."+id,0);PlayerPrefs.DeleteKey(SolunaLevelTime.Key(id)+".Elapsed");PlayerPrefs.DeleteKey(SolunaLevelTime.Key(id)+".Best");}
                PlayerPrefs.SetInt(SolunaHintWallet.Key,30);SolunaTheme.Dark=false;
                var home=Build(false);games.Add(home);
                Check(home.VisiblePhase==0,"A fresh player must start on phase one.");
                Check(home.GetComponentsInChildren<Button>().Count(b=>b.name.StartsWith("Level ")&&b.name.EndsWith(" button"))==50,"Only fifty levels should be instantiated.");
                Check(!SolunaGame.Unlocked(51),"Phase two unlocked too early.");
                Color lightBackground=home.GetComponentInChildren<Canvas>().GetComponent<Image>().color;
                Render(home,"home-fresh");
                var resume=home.GetComponentsInChildren<Button>().First(b=>b.name=="Continue puzzles button").GetComponent<RectTransform>();
                var daily=home.GetComponentsInChildren<Button>().First(b=>b.name=="Daily puzzle button").GetComponent<RectTransform>();
                Check(resume.anchoredPosition.y==daily.anchoredPosition.y,"Continue and Daily should share one row.");
                Check(home.GetComponentsInChildren<Button>().All(b=>b.name!="Ad privacy button"),"Ad privacy must live in Settings.");
                home.GetComponentsInChildren<Button>().First(b=>b.name=="Settings button").onClick.Invoke();
                var dark=home.GetComponentsInChildren<Button>().First(b=>b.GetComponentInChildren<Text>()?.text.StartsWith("Dark mode")==true);
                dark.onClick.Invoke();Color darkBackground=home.GetComponentInChildren<Canvas>().GetComponent<Image>().color;Check(darkBackground!=lightBackground,"Theme must change the canvas background.");Check(SolunaTheme.Dark,"Theme toggle did not persist dark mode.");Render(home,"settings-dark");home.HandleBack();Render(home,"home-dark");
                dark=null;home.GetComponentsInChildren<Button>().First(b=>b.name=="Settings button").onClick.Invoke();
                home.GetComponentsInChildren<Button>().First(b=>b.GetComponentInChildren<Text>()?.text.StartsWith("Dark mode")==true).onClick.Invoke();home.HandleBack();
                Check(!SolunaTheme.Dark,"Theme toggle did not return to light mode.");
                home.GetComponentsInChildren<Button>().First(b=>b.name=="Phase keys button").onClick.Invoke();Render(home,"phase-keys");
                home.HandleBack();Check(home.transform.GetComponentsInChildren<Text>().All(t=>t.text!="Ten phases. One journey."),"Back did not close phase overlay.");
                for(int id=1;id<=49;id++){PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,1);PlayerPrefs.SetInt(SolunaMastery.Prefix+"Stars."+id,1);}
                Check(!SolunaGame.Unlocked(51),"A phase must require all fifty wins.");
                PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete.50",1);PlayerPrefs.SetInt(SolunaMastery.Prefix+"Stars.50",1);Check(SolunaGame.Unlocked(51),"Phase key not granted after fifty wins.");
                UnityEngine.Object.DestroyImmediate(home.gameObject);home=Build(false);games.Add(home);
                Check(home.SelectPhase(1)&&home.VisiblePhase==1,"Unlocked road cannot be selected.");Render(home,"phase-two");
                for(int id=1;id<=500;id++){PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,1);PlayerPrefs.SetInt(SolunaMastery.Prefix+"Stars."+id,1);}
                UnityEngine.Object.DestroyImmediate(home.gameObject);home=Build(false);games.Add(home);
                for(int phase=0;phase<10;phase++)Check(home.SelectPhase(phase),"Earlier roads must remain replayable.");
                home.ScrollToCurrent();Canvas.ForceUpdateCanvases();
                var finalTile=home.GetComponentsInChildren<Button>().First(b=>b.name=="Level 500 button");
                Check(finalTile.GetComponentsInChildren<SolunaUiGraphic>().First(g=>g.name=="Star 1 earned").color!=finalTile.GetComponent<SolunaUiGraphic>().color,"Earned stars must contrast with the current gold node.");
                Render(home,"phase-ten");
                home.gameObject.SetActive(false);
                for(int id=1;id<=500;id++)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,0);
                var game=Build(true);games.Add(game);
                Check(game.GetComponentsInChildren<Text>().All(t=>t.text!="FIXED"),"Fixed labels should be replaced by corner dots.");
                Check(game.GetComponentsInChildren<CelestialGraphic>().All(g=>g.rectTransform.rect.width>=800f/game.Puzzle.Level.size*.83f),"Board symbols should use larger bounds.");
                Check(game.GetComponentInChildren<Canvas>().GetComponent<Image>().color==lightBackground,"Light home and gameplay must share their background.");
                var buttons=game.GetComponentsInChildren<Button>();
                foreach(string name in new[]{"Undo button","Clear button","Hint button","Settings button","‹  Home button"})
                    Check(buttons.First(b=>b.name==name).GetComponentInChildren<SolunaIconGraphic>()!=null,"Missing vector icon: "+name);
                var help=buttons.First(b=>b.name=="How to play  › button").GetComponent<RectTransform>();var undo=buttons.First(b=>b.name=="Undo button").GetComponent<RectTransform>();
                Check(help.anchoredPosition.y-help.rect.height/2>undo.anchoredPosition.y+undo.rect.height/2+20,"Help and actions need breathing room.");
                var moon=CelestialGraphic.MoonPoint(.5f,1,true);var outer=CelestialGraphic.MoonPoint(.5f,1,false);
                Check(moon.x<.1f&&moon.x>outer.x,"Moon cutout must curve inward.");
                Check(Vector2.Distance(CelestialGraphic.MoonPoint(0,1,false),CelestialGraphic.MoonPoint(0,1,true))<.001f,"Moon tips must meet.");
                Render(game,"play-4x4");buttons.First(b=>b.name=="How to play  › button").onClick.Invoke();
                Check(game.GetComponentsInChildren<CelestialGraphic>().Length>game.Puzzle.Cells.Length+15,"Rules need visual symbol examples.");Render(game,"visual-rules");game.HandleBack();
                var tapLevel=game.Puzzle.Level;
                int moonCell=Enumerable.Range(0,tapLevel.givens.Length).First(i=>
                {
                    if(tapLevel.givens[i]!=0||tapLevel.solution[i]!=2)return false;
                    var trial=(int[])tapLevel.givens.Clone();trial[i]=1;return SolunaLogic.Conflicts(tapLevel,trial).Count>0;
                });
                var cycle=buttons.First(b=>b.name=="R"+(moonCell/tapLevel.size+1)+" C"+(moonCell%tapLevel.size+1));
                cycle.onClick.Invoke();Check(game.Puzzle.Cells[moonCell]==1&&game.Puzzle.ConflictCells().Count>0&&!game.ConflictFeedbackVisible,"First sun tap must not flash red on a moon cell.");
                cycle.onClick.Invoke();Check(game.Puzzle.Cells[moonCell]==2&&!game.ConflictFeedbackVisible,"A quick second tap must settle on moon without red feedback.");
                Field("conflictDue").SetValue(game,Time.unscaledTime-1);typeof(SolunaGame).GetMethod("Update",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,null);
                Check(!game.ConflictFeedbackVisible&&game.Puzzle.ConflictCells().Count==0,"Resolved transient conflict must never appear later.");
                buttons.First(b=>b.name=="Clear button").onClick.Invoke();
                var cells=game.Puzzle.Level;int bad=-1;
                foreach(int i in Enumerable.Range(0,cells.givens.Length).Where(i=>cells.givens[i]==0))
                {
                    game.Puzzle.Paint(i,3-cells.solution[i]);if(game.Puzzle.ConflictCells().Count>0){bad=i;break;}game.Puzzle.Clear();
                }
                Check(bad>=0,"Conflict fixture must break a rule.");
                typeof(SolunaGame).GetMethod("Changed",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,new object[]{null});
                Check(!game.ConflictFeedbackVisible,"A tap must not flash red immediately.");Render(game,"conflict-grace");
                Field("conflictDue").SetValue(game,Time.unscaledTime-1);
                typeof(SolunaGame).GetMethod("Update",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,null);
                Check(game.ConflictFeedbackVisible,"A persistent conflict must eventually be shown.");Render(game,"conflict-settled");
                int credits=SolunaHintWallet.Credits;buttons.First(b=>b.name=="Hint button").onClick.Invoke();Check(SolunaHintWallet.Credits==credits,"Checking a rule error must be free.");
                game.gameObject.SetActive(false);
                for(int id=1;id<=500;id++)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,1);
                var wide=Build(true,160);games.Add(wide);Render(wide,"play-8x8");
                wide.GetComponentsInChildren<Button>().First(b=>b.name=="Settings button").onClick.Invoke();
                wide.GetComponentsInChildren<Button>().First(b=>b.GetComponentInChildren<Text>()?.text.StartsWith("Dark mode")==true).onClick.Invoke();wide.HandleBack();
                Check(wide.GetComponentInChildren<Canvas>().GetComponent<Image>().color==darkBackground,"Dark home and gameplay must share their background.");
                Render(wide,"play-8x8-dark");
                wide.GetComponentsInChildren<Button>().First(b=>b.name=="How to play  › button").onClick.Invoke();Render(wide,"rules-dark");wide.HandleBack();
                typeof(SolunaGame).GetMethod("ShowConnectionReminder",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(wide,null);Render(wide,"connection-dark");
                var connectionOverlay=(GameObject)Field("connectionOverlay").GetValue(wide);UnityEngine.Object.DestroyImmediate(connectionOverlay);
                SolunaTheme.Dark=false;foreach(var binding in wide.GetComponentsInChildren<SolunaThemeColor>(true))binding.Apply();
                typeof(SolunaGame).GetMethod("Refresh",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(wide,null);
                int wideBad=-1;
                foreach(int i in Enumerable.Range(0,wide.Puzzle.Cells.Length).Where(i=>!wide.Puzzle.IsGiven(i)))
                {
                    wide.Puzzle.Paint(i,3-wide.Puzzle.Level.solution[i]);if(wide.Puzzle.ConflictCells().Count>0){wideBad=i;break;}wide.Puzzle.Clear();
                }
                Check(wideBad>=0,"Paid-hint level must have an error fixture.");
                typeof(SolunaGame).GetMethod("Changed",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(wide,new object[]{null});
                credits=SolunaHintWallet.Credits;wide.GetComponentsInChildren<Button>().First(b=>b.name=="Hint button").onClick.Invoke();
                Check(wide.ConflictFeedbackVisible&&SolunaHintWallet.Credits==credits,"Rule-error checking on a paid-hint level must be immediate and free.");
                wide.gameObject.SetActive(false);
                cadenceField.SetValue(ads,new SolunaCompletionCadence(Time.realtimeSinceStartupAsDouble));ads.SimulateUnavailable=false;ads.Enter(2);
                Check(ads.BannerReservedPixels>0,"Banner not restored on entering play.");int closed=0;
                ads.ShowCompletion(2,()=>closed++);Check(!ads.Busy&&closed==1,"First quick win should continue immediately.");
                ads.ShowCompletion(2,()=>closed++);Check(ads.Busy&&ads.BannerPixels==0,"Second quick win should open completion ad and hide banner.");
                ads.FinishEditorAd(false);Check(!ads.Busy&&closed==2&&ads.CompletionsSinceFullscreen==0&&ads.BannerReservedPixels>0,"Closing ad must restore game and banner.");
                ads.SimulateUnavailable=true;ads.ShowCompletion(2,()=>closed++);ads.ShowCompletion(2,()=>closed++);Check(!ads.Busy&&ads.CompletionsSinceFullscreen==2,"Unavailable ad must retain its due opportunity.");
                ads.SimulateUnavailable=false;ads.ShowCompletion(2,()=>closed++);Check(ads.Busy,"Next completion should retry an unavailable ad.");ads.FinishEditorAd(false);
                ads.Enter(0);Check(ads.BannerReservedPixels==0,"Home should not reserve a hidden banner.");
                File.WriteAllText("Docs/redesign-validation.txt","PASS: "+assertions+" redesign checks. Light/dark theme toggles, compact home cards, larger symbols and fixed dots, settings-only Ad privacy, crescent geometry, 50-level roads and phase keys, replay access, vector action icons, help spacing, visual rule examples, delayed conflict feedback, free error hints, completion-ad cadence, unavailable retry, banner hide/restore and modal Back passed. Phone-native ad fill still requires device verification.\n");
            }
            finally
            {
                foreach(var game in games)if(game!=null)UnityEngine.Object.DestroyImmediate(game.gameObject);
                if(ads.Busy)ads.FinishEditorAd(false);ads.SimulateUnavailable=oldUnavailable;cadenceField.SetValue(ads,oldCadence);ads.Enter(0);
                foreach(var item in saved){if(!item.Value.exists)PlayerPrefs.DeleteKey(item.Key);else if(item.Key.Contains("Board."))PlayerPrefs.SetString(item.Key,item.Value.text);else if(item.Key.EndsWith(".Elapsed")||item.Key.EndsWith(".Best"))PlayerPrefs.SetFloat(item.Key,item.Value.real);else PlayerPrefs.SetInt(item.Key,item.Value.number);}
                PlayerPrefs.Save();Select(oldLevel);typeof(SolunaGame).GetProperty("SelectedDailyDate").SetValue(null,oldDaily);Debug.unityLogger.logEnabled=oldLogging;
            }
            Debug.Log("SOLUNA REDESIGN CHECKS PASSED: "+assertions);
        }
    }
}
#endif
