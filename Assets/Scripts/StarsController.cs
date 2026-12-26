using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StarsController : MonoBehaviour
{
    private readonly List<Image> Stars = new();
    public int Note
    {
        get => m_Note;
        set
        {
            m_Note = Math.Clamp(value, 0, 10);
        }
    }
    [Range(0, 10)]
    [SerializeField] private int m_Note = 0;
    [SerializeField] private float DISPLAY__Note = 0;

    [SerializeField] private Sprite FullStar;
    [SerializeField] private Sprite HalfStar;

    void Awake()
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            GameObject star = transform.GetChild(i).gameObject;
            star.TryGetComponent(out Image img);
            if(img)
                Stars.Add(img);
            else
                Destroy(star);
        }
    }

    void Update()
    {
        DISPLAY__Note = Note/2f;
        int i = 0;
        foreach(Image star in Stars)
        {
            star.rectTransform.localPosition = new(i*Stars[0].rectTransform.rect.width, 0);
            if(i < Mathf.FloorToInt(Note/2f))
            {
                star.gameObject.SetActive(true);
                star.sprite = FullStar;
            }
            else if(i < Mathf.CeilToInt(Note/2f))
            {
                star.gameObject.SetActive(true);
                star.sprite = HalfStar;
            }
            else
                star.gameObject.SetActive(false);
            i++;
        }
    }
}