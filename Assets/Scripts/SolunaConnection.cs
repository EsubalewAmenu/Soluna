using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Soluna
{
    public sealed class SolunaConnection:MonoBehaviour
    {
        public const string SaveKey="Soluna.Connection.OfflineCompletions";
        private static SolunaConnection instance;
        private SolunaConnectionPolicy policy;
        private int pending;
        private bool working;
        public bool Checking=>working;
        public bool Required=>policy.RequiresConnection;
        public static SolunaConnection Instance
        {
            get
            {
                if(instance==null){instance=new GameObject("Soluna connection").AddComponent<SolunaConnection>();instance.policy=new SolunaConnectionPolicy(PlayerPrefs.GetInt(SaveKey));if(Application.isPlaying)DontDestroyOnLoad(instance.gameObject);}
                return instance;
            }
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void ResetStatic()=>instance=null;
        public void Completed(){policy.Completed(false);Save();pending++;if(!working)StartCoroutine(Process());}
        private IEnumerator Process()
        {
            working=true;
            while(pending>0){pending--;bool connected=false;yield return Probe(value=>connected=value);policy.Retried(connected);Save();}
            working=false;
        }
        public bool Retry(Action<bool> done)
        {
            if(working)return false;StartCoroutine(RetryRoutine(done));return true;
        }
        private IEnumerator RetryRoutine(Action<bool> done)
        {
            working=true;bool connected=false;yield return Probe(value=>connected=value);
            policy.Retried(connected);Save();working=false;done?.Invoke(connected);
            if(pending>0)StartCoroutine(Process());
        }
#if UNITY_EDITOR
        public bool? SimulatedConnection;
#endif
        private IEnumerator Probe(Action<bool> done)
        {
            // An actual HTTPS response distinguishes working internet from Wi-Fi with
            // a captive portal. Ad no-fill is never treated as a disconnected device.
#if UNITY_EDITOR
            if(SimulatedConnection.HasValue){done(SimulatedConnection.Value);yield break;}
#endif
            string[] endpoints={"https://connectivitycheck.gstatic.com/generate_204","https://www.google.com/generate_204"};
            foreach(string endpoint in endpoints)
            {
                using(var request=UnityWebRequest.Get(endpoint))
                {
                    request.timeout=4;request.redirectLimit=0;
                    yield return request.SendWebRequest();
                    if(request.result==UnityWebRequest.Result.Success&&request.responseCode==204){done(true);yield break;}
                }
            }
            done(false);
        }
        private void Save(){PlayerPrefs.SetInt(SaveKey,policy.OfflineCompletions);PlayerPrefs.Save();}
    }
}
