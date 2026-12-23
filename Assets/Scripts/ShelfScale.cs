using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ShelfScale : MonoBehaviour
{
    private Image img;
    [SerializeField] private Rect InitialRect;
    [SerializeField] private int ShelfIndexY = 0;
    private float ScrWidth = 0;
    private float ScrHeight = 0;

    void Awake()
    {
        img = GetComponent<Image>();
        // InitialRect = img.rectTransform.rect;
        ScrWidth = Screen.width;
        ScrHeight = Screen.height;

        RescaleRect();
    }

    void Update()
    {
        if(ScrWidth != Screen.width || ScrHeight != Screen.height)
        {
            RescaleRect();
            ScrWidth = Screen.width;
            ScrHeight = Screen.height;
        }
    }

    void RescaleRect()
    {
        Vector3 mid = ScreenMiddle();
        img.rectTransform.sizeDelta = Menu.ScaleVector(InitialRect.size);
        img.rectTransform.position = new Vector3(Menu.ScaleForWidth(InitialRect.x) + mid.x, Menu.GetShelfY(ShelfIndexY));
        // print($"Changed {img.rectTransform.position.y}");
    }

    Vector3 ScreenMiddle()
    {
        return new(Screen.width/2f, Screen.height/2f);
    }
}