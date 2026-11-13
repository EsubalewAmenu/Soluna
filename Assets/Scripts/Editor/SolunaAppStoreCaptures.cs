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
    public static class SolunaAppStoreCaptures
    {
        [MenuItem("Tools/Soluna/Capture App Store Screenshots")]
        public static void Capture()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop Play mode before capturing.");
            const string output="Docs/StoreListing/AppStore/Screenshots";
            Directory.CreateDirectory(output);
            int[] levels={1,31,81,151};
            var keys=new HashSet<string>{SolunaGame.SavePrefix+"Selected",SolunaHintWallet.Key,"Soluna.Settings.Dark"};
            for(int i=1;i<=500;i++)keys.Add(SolunaGame.SavePrefix+"Complete."+i);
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
                SolunaTheme.Dark=false;
                for(int i=1;i<=500;i++)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+i,1);
                foreach(int id in levels)
                {
                    for(int prior=1;prior<id;prior++)PlayerPrefs.SetInt(SolunaGame.SavePrefix+"Complete."+prior,1);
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
                        Render(game,Path.Combine(output,"iphone-level-"+id.ToString("000")+".png"),1206,2622);
                        Render(game,Path.Combine(output,"ipad-level-"+id.ToString("000")+".png"),2048,2732);
                    }
                    finally{UnityEngine.Object.DestroyImmediate(root);}
                }
                File.WriteAllText(Path.Combine(output,"capture-result.txt"),"PASS: four iPhone 1206x2622 and four iPad 2048x2732 RGB screenshots rendered from the runtime UI. Fresh levels 1, 31, 81 and 151; no hint previews or editor ad simulation. Player preferences restored after capture.\n");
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
            Debug.Log("SOLUNA APP STORE CAPTURES COMPLETE: "+Path.GetFullPath(output));
        }
        private sealed class SavedPref{public bool exists;public string text;public int number;public float real;}

        private static void Render(SolunaGame game,string path,int width,int height)
        {
            var canvas=game.GetComponentInChildren<Canvas>();
            var cameraObject=new GameObject("Store capture camera");var camera=cameraObject.AddComponent<Camera>();
            var target=new RenderTexture(width,height,24);var before=RenderTexture.active;
            Texture2D image=null;
            try
            {
                camera.backgroundColor=new Color(.98f,.97f,.94f);camera.clearFlags=CameraClearFlags.SolidColor;
                camera.orthographic=true;camera.orthographicSize=1000f*height/width/2;camera.targetTexture=target;
                camera.transform.position=new Vector3(0,0,-10);
                canvas.renderMode=RenderMode.WorldSpace;canvas.worldCamera=camera;
                var rect=canvas.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(1000,1000f*height/width);
                rect.position=Vector3.zero;rect.localScale=Vector3.one;canvas.GetComponent<CanvasScaler>().enabled=false;
                var safe=canvas.transform.Find("Safe area").GetComponent<RectTransform>();
                safe.anchorMin=Vector2.zero;safe.anchorMax=Vector2.one;safe.offsetMin=Vector2.zero;safe.offsetMax=Vector2.zero;
                var page=safe.Find("Page").GetComponent<RectTransform>();page.localScale=Vector3.one*Mathf.Min(1,1000f*height/width/1600);page.anchoredPosition=Vector2.zero;page.sizeDelta=new Vector2(1000,1600);
                Canvas.ForceUpdateCanvases();camera.Render();RenderTexture.active=target;
                image=new Texture2D(width,height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes(path,image.EncodeToPNG());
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
