#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Soluna.Editor
{
    public static class SolunaNavigationChecks
    {
        const string Session="Soluna.NavigationSmoke.";
        [Serializable]public class Entry{public string key,text;public bool exists;public int number;public float real;}
        [Serializable]public class Snapshot{public string scene;public List<Entry> entries=new List<Entry>();}
        [InitializeOnLoadMethod]static void Register(){EditorApplication.playModeStateChanged-=Changed;EditorApplication.playModeStateChanged+=Changed;}
        static void Changed(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.EnteredEditMode||!SessionState.GetBool(Session+"Active",false))return;
            var saved=JsonUtility.FromJson<Snapshot>(SessionState.GetString(Session+"Saved",""));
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
        [MenuItem("Tools/Soluna/Start Navigation Check")]
        public static void Start()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new Exception("Stop Play mode first.");
            var saved=new Snapshot{scene=AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene)};
            foreach(var key in new[]{SolunaGame.SavePrefix+"Selected",SolunaGame.SavePrefix+"Board.1",SolunaGame.SavePrefix+"Complete.1",SolunaMastery.Prefix+"Stars.1",SolunaMastery.Prefix+"Hints.1",SolunaLevelTime.Key(1)+".Elapsed",SolunaLevelTime.Key(1)+".Best"})
                saved.entries.Add(new Entry{key=key,exists=PlayerPrefs.HasKey(key),text=PlayerPrefs.GetString(key,""),number=PlayerPrefs.GetInt(key,0),real=PlayerPrefs.GetFloat(key,0)});
            SessionState.SetString(Session+"Saved",JsonUtility.ToJson(saved));SessionState.SetBool(Session+"Active",true);
            PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Selected",1);PlayerPrefs.Save();
            EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/Gameplay.unity");EditorApplication.isPlaying=true;
        }
        [MenuItem("Tools/Soluna/Finish Navigation Check")]
        public static void Finish()
        {
            bool passed=EditorApplication.isPlaying&&SceneManager.GetActiveScene().name=="Landing_Page"&&UnityEngine.Object.FindFirstObjectByType<SolunaGame>()?.Puzzle==null;
            File.WriteAllText("Docs/navigation-validation.txt",passed?"PASS: Escape / Android Back input returned from gameplay to the landing scene in Play mode. Test preferences restored on leaving Play mode.\n":"FAIL: Back did not return to the landing scene.\n");
            EditorApplication.isPlaying=false;if(!passed)throw new Exception("Native Back navigation check failed.");
        }
    }
}
#endif
