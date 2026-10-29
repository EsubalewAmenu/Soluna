using UnityEngine;
using UnityEngine.UI;

namespace Soluna
{
    public sealed partial class SolunaGame
    {
        private GameObject connectionOverlay;
        private void RecordConnectionCompletion(){if(Application.isPlaying)SolunaConnection.Instance.Completed();}
        private bool ConnectionRequired=>Application.isPlaying&&SolunaConnection.Instance.Required;
        private void TickConnectionReminder()
        {
            if(!Application.isPlaying||ads==null||ads.Busy||completionPending||!ConnectionRequired)return;
            if(SolunaConnection.Instance.Checking)return;
            ShowConnectionReminder();
        }
        private void ShowConnectionReminder()
        {
            if(connectionOverlay!=null){connectionOverlay.transform.SetAsLastSibling();return;}
            connectionOverlay=Modal("Internet connection required",new Vector2(850,540));var panel=connectionOverlay.transform.Find("Panel");
            Label("Let's reconnect",panel,42,new Vector2(750,80),new Vector2(0,160),Accent);
            var detail=Label("An internet connection is required to continue.\nTurn on Wi-Fi or mobile data, then tap Retry.\nYour puzzle progress is saved.",panel,27,new Vector2(740,180),new Vector2(0,20),Ink);
            Button retry=null;
            retry=PanelButton(panel,"Retry connection",new Vector2(620,75),new Vector2(0,-165),()=>{
                retry.interactable=false;detail.text="Checking your connection…";
                if(!SolunaConnection.Instance.Retry(connected=>{
                    if(this==null)return;
                    if(connected){DismissModal(connectionOverlay);connectionOverlay=null;ads.RetryAfterConnection();}
                    else{detail.text="We couldn't connect yet.\nCheck Wi-Fi or mobile data and try again.\nYour progress is safe.";retry.interactable=true;}
                })){detail.text="A connection check is in progress. Please try again shortly.";retry.interactable=true;}
            },Accent);
        }
    }
}
