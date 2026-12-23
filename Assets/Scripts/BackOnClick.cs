
using UnityEngine;
using UnityEngine.EventSystems;

public class BackOnClick : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        Menu.main.Selected = null;
    }
}