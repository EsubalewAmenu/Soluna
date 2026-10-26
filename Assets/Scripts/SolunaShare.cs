using System;
using System.Globalization;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Soluna
{
    public static class SolunaShare
    {
        public const string AndroidAppUrl="";
        public static string AppUrl
        {
            get
            {
#if UNITY_IOS
                return SolunaStore.IosUrl(SolunaStore.Load().iosAppId);
#else
                return AndroidAppUrl;
#endif
            }
        }
        public static string Text(int level,DateTime? daily=null)
        {
            string achievement=daily.HasValue?"I solved the "+daily.Value.ToString("dd MMM yyyy",CultureInfo.InvariantCulture)+" daily challenge":
                level==SolunaCampaign.Levels.Length?"I completed all "+SolunaCampaign.Levels.Length+" puzzles":"I solved Level "+level;
            string message=achievement+" in Soluna! Can you find balance between sun and moon?";
            return string.IsNullOrEmpty(AppUrl)?message:message+"\nPlay with me:\n"+AppUrl;
        }
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        [return: MarshalAs(UnmanagedType.I1)] private static extern bool SolunaShareText(string text);
#endif
        public static bool Open(string text,out string feedback)
        {
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))
                using(var intent=new AndroidJavaObject("android.content.Intent","android.intent.action.SEND"))
                {
                    intent.Call<AndroidJavaObject>("setType","text/plain").Dispose();
                    intent.Call<AndroidJavaObject>("putExtra","android.intent.extra.TEXT",text).Dispose();
                    intent.Call<AndroidJavaObject>("putExtra","android.intent.extra.SUBJECT","Soluna").Dispose();
                    using(var intents=new AndroidJavaClass("android.content.Intent"))
                    using(var chooser=intents.CallStatic<AndroidJavaObject>("createChooser",intent,"Share your puzzle"))activity.Call("startActivity",chooser);
                }
                feedback="Choose an app to share your puzzle.";return true;
#elif UNITY_IOS && !UNITY_EDITOR
                if(!SolunaShareText(text)){feedback="Sharing is unavailable right now. Please try again.";return false;}
                feedback="Choose an app to share your puzzle.";return true;
#else
                GUIUtility.systemCopyBuffer=text;feedback="Message and game link copied. Paste them into your favorite app.";return true;
#endif
            }
            catch(Exception ex)
            {
                Debug.LogWarning("Soluna sharing: "+ex.Message);
                feedback="Couldn't open sharing. Please try again.";return false;
            }
        }
    }
}
