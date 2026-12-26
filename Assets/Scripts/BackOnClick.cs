
using UnityEngine;
using UnityEngine.EventSystems;

public class BackOnClick : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if(!Menu.CanGoBack) return;
        Menu.main.Selected = null;
    }
}