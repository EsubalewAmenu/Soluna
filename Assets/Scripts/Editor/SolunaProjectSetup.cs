using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Soluna.Editor
{
    public static class SolunaProjectSetup
    {
        [MenuItem("Tools/Soluna/Apply Initial App Settings (1.0.0)")]
        public static void Apply()
        {
            PlayerSettings.productName="Soluna";
            PlayerSettings.companyName="Soluna Games";
            PlayerSettings.bundleVersion="1.0.0";
            PlayerSettings.Android.bundleVersionCode=1;
            PlayerSettings.iOS.buildNumber="1";
            foreach(var target in new[]{NamedBuildTarget.Android,NamedBuildTarget.iOS,NamedBuildTarget.Standalone})
                PlayerSettings.SetApplicationIdentifier(target,"com.herma.solunagame");
            PlayerSettings.Android.useCustomKeystore=false;
            PlayerSettings.Android.keystoreName="";
            PlayerSettings.Android.keyaliasName="";
            PlayerSettings.iOS.appleDeveloperTeamID="";
            AssetDatabase.SaveAssets();
            Debug.Log("Soluna initial identity applied: 1.0.0 (1), com.herma.solunagame.");
        }
    }
}
