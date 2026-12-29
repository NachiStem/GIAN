using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum StarControllerStyle
{
    SmoothAnimation,
    Sprite
}

[RequireComponent(typeof(RectTransform))]
public class StarsController : MonoBehaviour, IPointerMoveHandler, IPointerClickHandler, IPointerExitHandler
{
    private readonly List<Image> Stars = new();
    public int Note
    {
        get => m_Note;
        set
        {
            m_Note = Math.Clamp(value, 0, 10);
            RenderNote = m_Note;
        }
    }
    [Range(0, 10)]
    [SerializeField] private int m_Note = 0;
    [SerializeField] private int RenderNote = 0;
    [SerializeField] private float DEBUG_Note = 0;

    [SerializeField] private Sprite FullStar;
    [SerializeField] private Sprite HalfStar;
    [SerializeField] private Transform BackgroundStars;
    [SerializeField] private Button ClearNoteButton;

    private StarControllerStyle Style => (StarControllerStyle)SaveManager.GetSetting("Star Controller Style").Value;
    private float CurrentSmoothPercent = 0;
    private float CurrentSmoothGoal = 0;

    public RectTransform RectT { get; private protected set; }

    void Awake()
    {
        RectT = GetComponent<RectTransform>();
        for(int i = 0; i < transform.childCount; i++)
        {
            GameObject star = transform.GetChild(i).gameObject;
            if(star.transform == BackgroundStars || star == ClearNoteButton.gameObject)
                continue;
            star.TryGetComponent(out Image img);
            if(img)
                Stars.Add(img);
            else
                Destroy(star);
        }

        ClearNoteButton.onClick.AddListener(() =>
        {
            Menu.main.SetNote(0);
            Note = 0;
        });
    }
    
    private StarControllerStyle  prevStyle = StarControllerStyle.Sprite;
    void Update()
    {
        #if UNITY_EDITOR
        DEBUG_Note = Note/2f;
        #endif
        if(BackgroundStars.transform.childCount != Stars.Count)
        {
            Debug.LogError($"Mismatch between stars count and Background Stars count! ({Stars.Count} != {BackgroundStars.transform.childCount})");
            return;
        }
        int i = 0;
        float width = 0;
        foreach(Image star in Stars)
        {
            star.rectTransform.localPosition = new(i*Stars[0].rectTransform.rect.width, 0);
            Image bgStar = BackgroundStars.transform.GetChild(i).GetComponent<Image>();
            bgStar.rectTransform.localPosition = star.rectTransform.localPosition;
            if(Style == StarControllerStyle.Sprite)
            {
                Sprite old = star.sprite;
                star.material.SetFloat("_FillPercent", 1);
                if(i < Mathf.FloorToInt(RenderNote/2f))
                {
                    star.gameObject.SetActive(true);
                    star.sprite = FullStar;
                }
                else if(i < Mathf.CeilToInt(RenderNote/2f))
                {
                    star.gameObject.SetActive(true);
                    star.sprite = HalfStar;
                }
                else
                    star.gameObject.SetActive(false);
                
                if(star.sprite != old)
                    star.GetComponent<MaterialScript>().ResetTexture();
            }
            else
            {
                if(prevStyle != Style)
                {
                    star.sprite = FullStar;
                    star.GetComponent<MaterialScript>().ResetTexture();
                }
                star.gameObject.SetActive(true);
                star.material.SetFloat("_FillPercent", (CurrentSmoothPercent - ((float)i/Stars.Count))/(1f/Stars.Count));
            }
            width += star.rectTransform.rect.width;
            i++;
        }
        CurrentSmoothPercent = Menu.Lerp(CurrentSmoothPercent, CurrentSmoothGoal, 0.001f, Time.deltaTime);

        RectT.sizeDelta = new(width, RectT.sizeDelta.y);
        prevStyle = Style;
        CurrentSmoothGoal = (RenderNote/2f + 1/32f)/5f;

        if(Menu.main.EditingNotes)
            ClearNoteButton.gameObject.SetActive(true);
        else
            ClearNoteButton.gameObject.SetActive(false);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        float posx = eventData.position.x - RectT.position.x;
        if(!Menu.main.EditingNotes || posx > RectT.rect.width) return;
        RenderNote = (int)(posx/RectT.rect.width * 11);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(!Menu.main.EditingNotes) return;
        Note = RenderNote;
        Menu.main.SetNote(Note+1);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        RenderNote = Note;
    }
}