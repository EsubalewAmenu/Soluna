using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using Debug = UnityEngine.Debug;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Soluna.Editor
{
    public static class SolunaAndroidBuild
    {
        [Serializable] private sealed class Signing {public string keystorePath,alias,storePassword,keyPassword;}
        [MenuItem("Tools/Soluna/Build Google Play AAB and Symbols")]
        public static void Build()
        {
            string output=Environment.GetEnvironmentVariable("SOLUNA_RELEASE_OUTPUT");
            if(string.IsNullOrEmpty(output))output=Path.GetFullPath("Builds/GooglePlay");
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output,"build-result.txt"),"RUNNING\nPreparing signed Soluna AAB and native symbols.\n");
            try{BuildRelease(output);}
            catch(Exception error)
            {
                File.WriteAllText(Path.Combine(output,"build-result.txt"),"FAILED\n"+error.Message+"\nSee the Unity editor log for details.\n");
                throw;
            }
        }
        private static void BuildRelease(string output)
        {
            // Symbols and Gradle packaging both need temporary disk space.
            long freeBytes=new DriveInfo(Path.GetPathRoot(output)).AvailableFreeSpace;
            if(freeBytes<1536L*1024*1024)throw new BuildFailedException("Not enough free disk space to package Android: "+(freeBytes/(1024*1024))+" MiB available; free at least 1.5 GiB and retry.");
            SolunaValidation.Run();
            string signingFile=Environment.GetEnvironmentVariable("SOLUNA_SIGNING_FILE");
            if(string.IsNullOrEmpty(signingFile))signingFile=Path.GetFullPath("Keystore/soluna-signing.local.json");
            if(!File.Exists(signingFile))throw new BuildFailedException("Missing local Soluna upload signing file.");
            var signing=JsonUtility.FromJson<Signing>(File.ReadAllText(signingFile));
            if(signing==null||!File.Exists(signing.keystorePath)||string.IsNullOrEmpty(signing.storePassword))
                throw new BuildFailedException("Incomplete upload signing configuration.");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.herma.solunagame");
            PlayerSettings.productName="Soluna";
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/SolunaIcon.png");
            if(icon!=null)PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64|AndroidArchitecture.ARMv7;
            PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevel36;
            PlayerSettings.Android.useCustomKeystore=true;PlayerSettings.Android.keystoreName=signing.keystorePath;
            PlayerSettings.Android.keyaliasName=signing.alias;PlayerSettings.Android.keystorePass=signing.storePassword;
            PlayerSettings.Android.keyaliasPass=signing.keyPassword;
            EditorPrefs.SetBool("JdkUseEmbedded",true);EditorPrefs.SetBool("SdkUseEmbedded",true);
            EditorPrefs.SetBool("NdkUseEmbedded",true);EditorPrefs.SetBool("GradleUseEmbedded",true);
            EditorUserBuildSettings.buildAppBundle=true;EditorUserBuildSettings.development=false;
            EditorUserBuildSettings.allowDebugging=false;EditorUserBuildSettings.connectProfiler=false;
#pragma warning disable CS0618
            // Public symbols retain native function names without the much larger full debug payload.
            EditorUserBuildSettings.androidCreateSymbols=AndroidCreateSymbols.Public;
#pragma warning restore CS0618
            int version=Math.Max(1,PlayerSettings.Android.bundleVersionCode);
            PlayerSettings.Android.bundleVersionCode=version;
            string name="Soluna_v"+PlayerSettings.bundleVersion+"_"+version+".aab";
            File.WriteAllText(Path.Combine(output,"build-result.txt"),"RUNNING\nBuilding "+name+". Do not upload until verified.\n");
            AssetDatabase.SaveAssets();
            DateTime buildStarted=DateTime.UtcNow;
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                target=BuildTarget.Android,locationPathName=Path.Combine(output,name),options=BuildOptions.None
            });
            if(report.summary.result!=BuildResult.Succeeded)
            {
                string errors=string.Join("\n",report.steps.SelectMany(step=>step.messages)
                    .Where(message=>message.type==LogType.Error||message.type==LogType.Exception).Select(message=>message.content).Distinct());
                throw new BuildFailedException("Soluna Android build: "+report.summary.result+"\n"+errors);
            }
            string java=Path.Combine(EditorApplication.applicationContentsPath,"../..","PlaybackEngines/AndroidPlayer/OpenJDK/bin/java");
            string bundletool=Path.Combine(EditorApplication.applicationContentsPath,"../..","PlaybackEngines/AndroidPlayer/Tools/bundletool-all-1.17.2.jar");
            string bundle=Path.Combine(output,name);
            Run(java,"-jar "+Quote(bundletool)+" validate --bundle="+Quote(bundle));
            string manifest=Run(java,"-jar "+Quote(bundletool)+" dump manifest --bundle="+Quote(bundle)+" --module=base");
            SolunaAndroidManifest.Verify(manifest,version);
            File.WriteAllText(Path.Combine(output,"AndroidManifest.verified.xml"),manifest);
            string symbols=Path.Combine(output,Path.GetFileNameWithoutExtension(name)+".symbols.zip");
            string generatedSymbols=Directory.GetFiles(output,"*.symbols.zip").Where(file=>File.GetLastWriteTimeUtc(file)>=buildStarted.AddSeconds(-2))
                .OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
            if(generatedSymbols==null)throw new BuildFailedException("Fresh native symbols ZIP is missing from "+output);
            if(Path.GetFullPath(generatedSymbols)!=Path.GetFullPath(symbols))File.Copy(generatedSymbols,symbols,true);
            if(new FileInfo(symbols).Length==0)throw new BuildFailedException("Native symbols ZIP is empty: "+symbols);
            using(var archive=System.IO.Compression.ZipFile.OpenRead(symbols))
                foreach(string architecture in new[]{"arm64-v8a","armeabi-v7a"})
                    if(!archive.Entries.Any(e=>e.FullName.Contains(architecture+"/")&&e.FullName.Contains("libil2cpp")&&e.Length>0))
                        throw new BuildFailedException("Symbols ZIP is missing IL2CPP symbols for "+architecture);

            File.WriteAllText(Path.Combine(output,"build-result.txt"),"BUNDLE_VALIDATED\nPackage: com.herma.solunagame\nVersion: "+PlayerSettings.bundleVersion+" ("+version+")\nBundle: "+name+"\nSymbols: "+Path.GetFileName(symbols)+"\nSymbol type: native function names (public)\nArchitectures: ARM64, ARMv7\nTarget SDK: 36\nSigned with Soluna upload key.\n");
            Debug.Log("Soluna Google Play build succeeded: "+name);
        }
        static string Quote(string value)=>"\""+value.Replace("\"","\\\"")+"\"";
        static string Run(string file,string arguments)
        {
            var start=new ProcessStartInfo(file,arguments){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,CreateNoWindow=true};
            using(var process=Process.Start(start))
            {
                var errors=process.StandardError.ReadToEndAsync();string output=process.StandardOutput.ReadToEnd();process.WaitForExit();
                if(process.ExitCode!=0)throw new BuildFailedException("Release verification failed: "+errors.Result);
                return output;
            }
        }

    }
}
