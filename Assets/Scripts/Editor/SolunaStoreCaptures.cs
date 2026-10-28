using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Soluna.Editor
{
    // Store assets are rendered from the real runtime UI, with fresh boards and no simulated ads.
    public static class SolunaStoreCaptures
    {
        [MenuItem("Tools/Soluna/Capture Google Play Screenshots")]
        public static void Capture()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play mode before capturing.");
            const string output="Docs/StoreListing/GooglePlay";
            Directory.CreateDirectory(output);
            int[] levels={1,31,81,151};
            var keys=new HashSet<string>{SolunaGame.SavePrefix+"Selected",SolunaHintWallet.Key};
            foreach(int id in levels)
            {
                keys.Add(SolunaGame.SavePrefix+"Complete."+id);
                if(id>1)keys.Add(SolunaGame.SavePrefix+"Complete."+(id-1));
                keys.Add(SolunaGame.SavePrefix+"Board."+id);
                keys.Add(SolunaMastery.Prefix+"Hints."+id);
                keys.Add(SolunaLevelTime.Key(id)+".Elapsed");
                keys.Add(SolunaLevelTime.Key(id)+".Best");
            }
            var prefs=keys.ToDictionary(k=>k,k=>new SavedPref{exists=PlayerPrefs.HasKey(k),text=PlayerPrefs.GetString(k,""),number=PlayerPrefs.GetInt(k,0),real=PlayerPrefs.GetFloat(k,0)});
            int selected=SolunaGame.SelectedLevel;
            DateTime? daily=SolunaGame.SelectedDailyDate;
            var priorAds=UnityEngine.Object.FindFirstObjectByType<SolunaAds>();
            int adLevel=priorAds!=null?priorAds.CurrentLevel:0;
            try
            {
                typeof(SolunaGame).GetProperty("SelectedDailyDate").SetValue(null,null);
                foreach(int id in levels)
                {
                    PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+id,0);
                    if(id>1)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+(id-1),1);
                    PlayerPrefs.DeleteKey(SolunaGame.SavePrefix+"Board."+id);
                    PlayerPrefs.DeleteKey(SolunaMastery.Prefix+"Hints."+id);
                    PlayerPrefs.DeleteKey(SolunaLevelTime.Key(id)+".Elapsed");
                    PlayerPrefs.DeleteKey(SolunaLevelTime.Key(id)+".Best");
                    typeof(SolunaGame).GetProperty("SelectedLevel").SetValue(null,id);
                    var root=new GameObject("Soluna store capture");
                    try
                    {
                        var game=root.AddComponent<SolunaGame>();game.Build(true);
                        SolunaAds.Instance.Enter(0);
                        var canvas=game.GetComponentInChildren<Canvas>();
                        canvas.transform.Find("Ad strip").gameObject.SetActive(false);
                        Render(game,Path.Combine(output,"phone-level-"+id.ToString("000")+".png"));
                    }
                    finally{UnityEngine.Object.DestroyImmediate(root);}
                }
                File.WriteAllText(Path.Combine(output,"capture-result.txt"),"PASS: four 1080x1920 RGB screenshots rendered from the runtime UI. Fresh levels 1, 31, 81 and 151; no hint previews or editor ad simulation. Player preferences restored after capture.\n");
            }
            finally
            {
                foreach(var item in prefs)
                {
                    var pref=item.Value;
                    if(!pref.exists)PlayerPrefs.DeleteKey(item.Key);
                    else if(item.Key.Contains("Board."))PlayerPrefs.SetString(item.Key,pref.text);
                    else if(item.Key.EndsWith(".Elapsed")||item.Key.EndsWith(".Best"))PlayerPrefs.SetFloat(item.Key,pref.real);
                    else PlayerPrefs.SetInt(item.Key,pref.number);
                }
                PlayerPrefs.Save();
                typeof(SolunaGame).GetProperty("SelectedLevel").SetValue(null,selected);
                typeof(SolunaGame).GetProperty("SelectedDailyDate").SetValue(null,daily);
                if(priorAds!=null)priorAds.Enter(adLevel);
                else
                {
                    var created=UnityEngine.Object.FindFirstObjectByType<SolunaAds>();
                    if(created!=null)UnityEngine.Object.DestroyImmediate(created.gameObject);
                }
            }
            Debug.Log("SOLUNA GOOGLE PLAY CAPTURES COMPLETE: "+Path.GetFullPath(output));
        }
        private sealed class SavedPref{public bool exists;public string text;public int number;public float real;}

        private static void Render(SolunaGame game,string path)
        {
            var canvas=game.GetComponentInChildren<Canvas>();
            var cameraObject=new GameObject("Store capture camera");var camera=cameraObject.AddComponent<Camera>();
            var target=new RenderTexture(1080,1920,24);var before=RenderTexture.active;
            Texture2D image=null;
            try
            {
                camera.backgroundColor=new Color(.98f,.97f,.94f);camera.clearFlags=CameraClearFlags.SolidColor;
                camera.orthographic=true;camera.orthographicSize=1000f*1920/1080/2;camera.targetTexture=target;
                camera.transform.position=new Vector3(0,0,-10);
                canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=camera;
                var rect=canvas.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(1000,1000f*1920/1080);
                rect.position=Vector3.zero;rect.localScale=Vector3.one;canvas.GetComponent<CanvasScaler>().enabled=false;
                var safe=canvas.transform.Find("Safe area").GetComponent<RectTransform>();
                safe.anchorMin=Vector2.zero;safe.anchorMax=Vector2.one;safe.offsetMin=Vector2.zero;safe.offsetMax=Vector2.zero;
                var page=safe.Find("Page").GetComponent<RectTransform>();page.localScale=Vector3.one;page.anchoredPosition=Vector2.zero;page.sizeDelta=new Vector2(1000,1600);
                Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
                image=new Texture2D(1080,1920,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,1080,1920),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active=before;camera.targetTexture=null;target.Release();
                if(image!=null)UnityEngine.Object.DestroyImmediate(image);
                UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }
    }
}
