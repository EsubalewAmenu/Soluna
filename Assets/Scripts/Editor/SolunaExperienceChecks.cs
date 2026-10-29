#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Soluna.Editor
{
    // Runs real AudioSource and connection/retry coroutines, preserving player saves.
    public static class SolunaExperienceChecks
    {
        const string Session="Soluna.ExperienceChecks.";
        static int stage,checks;static double deadline;static SolunaGame game;static SolunaConnection connection;
        static void Check(bool value,string reason){checks++;if(!value)throw new Exception(reason);}
        static FieldInfo Field(Type type,string name)=>type.GetField(name,BindingFlags.NonPublic|BindingFlags.Instance);
        static void Change()=>typeof(SolunaGame).GetMethod("Changed",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,new object[]{null});
        [InitializeOnLoadMethod]static void Register(){EditorApplication.playModeStateChanged-=State;EditorApplication.playModeStateChanged+=State;}
        static void State(PlayModeStateChange state)
        {
            if(!SessionState.GetBool(Session+"Active",false))return;
            if(state==PlayModeStateChange.EnteredPlayMode){stage=0;checks=0;deadline=EditorApplication.timeSinceStartup+30;EditorApplication.update+=Tick;}
            if(state==PlayModeStateChange.EnteredEditMode)
            {
                EditorApplication.update-=Tick;
                var saved=JsonUtility.FromJson<SolunaNavigationChecks.Snapshot>(SessionState.GetString(Session+"Saved",""));
                foreach(var p in saved.entries)
                {
                    if(!p.exists)PlayerPrefs.DeleteKey(p.key);
                    else if(p.key.Contains("Board."))PlayerPrefs.SetString(p.key,p.text);
                    else if(p.key.EndsWith(".Elapsed")||p.key.EndsWith(".Best"))PlayerPrefs.SetFloat(p.key,p.real);
                    else PlayerPrefs.SetInt(p.key,p.number);
                }
                PlayerPrefs.Save();EditorSceneManager.playModeStartScene=string.IsNullOrEmpty(saved.scene)?null:AssetDatabase.LoadAssetAtPath<SceneAsset>(saved.scene);
                SessionState.EraseBool(Session+"Active");SessionState.EraseString(Session+"Saved");
            }
        }
        [MenuItem("Tools/Soluna/Check Themes Sound and Connection")]
        public static void Start()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Stop Play mode first.");
            var saved=new SolunaNavigationChecks.Snapshot{scene=AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)};
            foreach(string key in new[]{SolunaGame.SavePrefix+"Selected",SolunaGame.SavePrefix+"Board.1",SolunaGame.SavePrefix+"Complete.1",SolunaMastery.Prefix+"Stars.1",SolunaMastery.Prefix+"Hints.1",SolunaLevelTime.Key(1)+".Elapsed",SolunaLevelTime.Key(1)+".Best",SolunaFeedback.Prefix+"Sound",SolunaConnection.SaveKey})
                saved.entries.Add(new SolunaNavigationChecks.Entry{key=key,exists=PlayerPrefs.HasKey(key),text=PlayerPrefs.GetString(key,""),number=PlayerPrefs.GetInt(key,0),real=PlayerPrefs.GetFloat(key,0)});
            SessionState.SetString(Session+"Saved",JsonUtility.ToJson(saved));SessionState.SetBool(Session+"Active",true);
            PlayerPrefs.DeleteKey(SolunaGame.SavePrefix+"Board.1");PlayerPrefs.DeleteKey(SolunaGame.SavePrefix+"Complete.1");PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Selected",1);PlayerPrefs.SetInt(SolunaConnection.SaveKey,0);SolunaFeedback.Sound=true;PlayerPrefs.Save();
            EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Gameplay.unity");EditorApplication.isPlaying=true;
        }
        static void Tick()
        {
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Experience check timed out.");
                if(stage==0)
                {
                    game=UnityEngine.Object.FindFirstObjectByType<SolunaGame>();if(game==null||game.Puzzle==null)return;
                    var feedback=game.GetComponent<SolunaFeedback>();var sourceField=Field(typeof(SolunaFeedback),"source");
                    int blank=Array.FindIndex(game.Puzzle.Cells,v=>v==0);int n=game.Puzzle.Level.size;
                    game.GetComponentsInChildren<Button>().First(b=>b.name=="R"+(blank/n+1)+" C"+(blank%n+1)).onClick.Invoke();
                    Check(sourceField.GetValue(feedback)==null,"A cell tap must stay silent.");
                    game.Puzzle.Clear();Change();
                    int row=Enumerable.Range(0,n).First(r=>Enumerable.Range(r*n,n).Count(i=>!game.Puzzle.IsGiven(i))>=2);
                    foreach(int i in Enumerable.Range(row*n,n).Where(i=>!game.Puzzle.IsGiven(i)))game.Puzzle.Paint(i,game.Puzzle.Level.solution[i]);
                    Change();var source=(AudioSource)sourceField.GetValue(feedback);
                    Check(source!=null&&source.isPlaying,"A newly balanced row must play its chime.");source.Stop();Change();
                    Check(!source.isPlaying,"Unchanged balanced rows must not repeat their chime.");
                    game.Puzzle.Clear();Change();source.Stop();
                    int column=Enumerable.Range(0,n).First(c=>Enumerable.Range(0,n).Count(r=>!game.Puzzle.IsGiven(r*n+c))>=2);
                    foreach(int i in Enumerable.Range(0,n).Select(r=>r*n+column).Where(i=>!game.Puzzle.IsGiven(i)))game.Puzzle.Paint(i,game.Puzzle.Level.solution[i]);Change();
                    Check(source.isPlaying,"A newly balanced column must play its chime.");
                    game.Puzzle.Clear();Change();source.Stop();SolunaFeedback.Sound=false;
                    foreach(int i in Enumerable.Range(row*n,n).Where(i=>!game.Puzzle.IsGiven(i)))game.Puzzle.Paint(i,game.Puzzle.Level.solution[i]);Change();
                    Check(!source.isPlaying,"Muted line completion must stay silent.");SolunaFeedback.Sound=true;
                    foreach(int i in Enumerable.Range(0,n*n).Where(i=>!game.Puzzle.IsGiven(i)))game.Puzzle.Paint(i,game.Puzzle.Level.solution[i]);Change();
                    Check(game.Puzzle.Solved&&source.isPlaying,"Puzzle completion must play its celebration.");
                    // Keep the normal completion callback active; wait for its simulated ad before testing the gate.
                    stage=1;return;
                }
                if(stage==1)
                {
                    connection=SolunaConnection.Instance;if(connection.Checking||!game.CompletionVisible)return;
                    connection.SimulatedConnection=false;
                    // Reset only this test fixture, then count actual service completions.
                    Field(typeof(SolunaConnection),"policy").SetValue(connection,new SolunaConnectionPolicy());
                    for(int i=0;i<4;i++)connection.Completed();Check(!connection.Required,"Four offline levels must remain playable.");
                    connection.Completed();stage=2;return;
                }
                if(connection.Checking)return;
                if(stage==2)
                {
                    Check(connection.Required&&PlayerPrefs.GetInt(SolunaConnection.SaveKey)==5,"Five offline wins must persist the requirement.");
                    typeof(SolunaGame).GetMethod("TickConnectionReminder",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(game,null);
                    var overlay=(GameObject)Field(typeof(SolunaGame),"connectionOverlay").GetValue(game);Check(overlay!=null&&overlay.activeSelf,"Offline gate did not appear.");
                    game.HandleBack();Check(overlay.activeSelf,"Back must not bypass required connection.");
                    overlay.GetComponentsInChildren<Button>().Single().onClick.Invoke();stage=3;return;
                }
                if(stage==3)
                {
                    Check(connection.Required,"Failed Retry must keep the connection requirement.");
                    var overlay=(GameObject)Field(typeof(SolunaGame),"connectionOverlay").GetValue(game);
                    Check(overlay.GetComponentsInChildren<Button>().Single().interactable,"Failed Retry must re-enable the button.");
                    connection.SimulatedConnection=true;overlay.GetComponentsInChildren<Button>().Single().onClick.Invoke();stage=4;return;
                }
                if(stage==4)
                {
                    Check(!connection.Required&&PlayerPrefs.GetInt(SolunaConnection.SaveKey)==0,"Successful Retry must reset the persisted count.");
                    Check(Field(typeof(SolunaGame),"connectionOverlay").GetValue(game)==null,"Successful Retry must dismiss the gate.");
                    File.WriteAllText("Docs/experience-validation.txt","PASS: "+checks+" Play-mode checks: silent cell taps, row and column chimes, no repeated unchanged-line chime, mute, puzzle celebration, four/five offline boundary, persisted count, visible gate, Back protection, failed Retry recovery, successful Retry dismissal. Player preferences restored on exit.\n");
                    EditorApplication.update-=Tick;EditorApplication.isPlaying=false;
                }
            }
            catch(Exception error)
            {
                File.WriteAllText("Docs/experience-validation.txt","FAIL: "+error+"\n");EditorApplication.update-=Tick;EditorApplication.isPlaying=false;Debug.LogException(error);
            }
        }
    }
}
#endif
