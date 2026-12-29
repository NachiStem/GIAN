using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class AutomaticScrollViewSettingsAdjustScript : MonoBehaviour
{
    ScrollRect view;
    public float Spacing = 10;
    [SerializeField] private RectTransform Content;
    private int childCount = 0;
    private int screenw = Screen.width;
    private int screenh = Screen.height;
    public float ScrollSensitivity = 30;

    void Awake()
    {
        view = GetComponent<ScrollRect>();
        UpdateChildren();
        childCount = Content.childCount;
    }

    void Update()
    {
        view.scrollSensitivity = Menu.ScaleForHeight(ScrollSensitivity);
        UpdateChildren();
        // if(Content.childCount != childCount || screenw != Screen.width || screenh != Screen.height)
        // {
        //     print("Update!");
        //     UpdateChildren();
        //     childCount = Content.childCount;
        //     screenw = Screen.width;
        //     screenh = Screen.height;
        // }
    }

    void UpdateChildren()
    {
        float height = 0;
        for(int i = 0; i < Content.childCount; i++)
        {
            if(!Content.GetChild(i).TryGetComponent(out RectTransform child)) continue;
            if(!child.gameObject.activeSelf) continue;
            if(child.anchorMin.x == 0 && child.anchorMax.x == 1)
            {
                child.sizeDelta = new(0, child.sizeDelta.y);
                child.localPosition = new(0, -height - child.rect.height/2);
            }
            else
                child.localPosition = new(child.localPosition.x, -height - child.rect.height/2);

            height += child.sizeDelta.y + Menu.ScaleForHeight(Spacing);
        }

        Content.sizeDelta = new(0, height);
    }
}
