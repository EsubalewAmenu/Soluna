using UnityEngine;
using UnityEngine.EventSystems;

namespace Soluna
{
    public sealed class SolunaCellDrag : MonoBehaviour,IInitializePotentialDragHandler,IBeginDragHandler,IDragHandler,IEndDragHandler
    {
        public SolunaBoardDrag Board;
        public void OnInitializePotentialDrag(PointerEventData data){data.useDragThreshold=true;}
        public void OnBeginDrag(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left)return;
            data.eligibleForClick=false;
            Board.Begin(data.pointerId,data.pressPosition,data.position,data.pressEventCamera);
        }
        public void OnDrag(PointerEventData data)
        {
            if(data.button==PointerEventData.InputButton.Left)Board.Move(data.pointerId,data.position,data.pressEventCamera);
        }
        public void OnEndDrag(PointerEventData data)
        {
            if(data.button!=PointerEventData.InputButton.Left)return;
            data.eligibleForClick=false;Board.Move(data.pointerId,data.position,data.pressEventCamera);Board.End(data.pointerId);
        }
    }
}
