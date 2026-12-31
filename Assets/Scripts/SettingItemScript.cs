using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingItemScript : MonoBehaviour
{
    [NonSerialized] public SettingStruct setting;
    
    [SerializeField] private TMP_InputField field;
    [SerializeField] private Toggle toggle;
    [SerializeField] private TMP_Dropdown dropdown;
    [SerializeField] private Image ColorSelector;
    [SerializeField] private TMP_Text SettingName;

    void Start()
    {
        SettingName.text = setting.Name;
        bool done = true;
        switch(setting.Type.Name)
        {
            case nameof(String):
                toggle.gameObject.SetActive(false);
                dropdown.gameObject.SetActive(false);
                field.gameObject.SetActive(true);
                ColorSelector.gameObject.SetActive(false);

                field.contentType = TMP_InputField.ContentType.Standard;
                field.text = (string)setting.Value;

                field.onSubmit.AddListener(txt =>
                {
                    setting.Value = txt;
                });
                break;
            case nameof(Single):
                toggle.gameObject.SetActive(false);
                dropdown.gameObject.SetActive(false);
                field.gameObject.SetActive(true);
                ColorSelector.gameObject.SetActive(false);

                field.contentType = TMP_InputField.ContentType.DecimalNumber;
                field.text = (string)setting.Value;

                field.onSubmit.AddListener(txt =>
                {
                    if(setting.Type != typeof(double))
                        setting.Value = float.Parse(txt);
                    else
                        setting.Value = double.Parse(txt);
                });
                break;
            case nameof(Double):
                goto case nameof(Single);
            case nameof(Int32):
                toggle.gameObject.SetActive(false);
                dropdown.gameObject.SetActive(false);
                field.gameObject.SetActive(true);
                ColorSelector.gameObject.SetActive(false);

                field.contentType = TMP_InputField.ContentType.IntegerNumber;
                field.text = (string)setting.Value;

                field.onSubmit.AddListener(txt =>
                {
                    setting.Value = int.Parse(txt);
                });
                break;
            case nameof(Color):
                toggle.gameObject.SetActive(false);
                dropdown.gameObject.SetActive(false);
                field.gameObject.SetActive(false);
                ColorSelector.gameObject.SetActive(true);

                ColorSelector.color = (Color)setting.Value;
                break;
            case nameof(Boolean):
                toggle.gameObject.SetActive(true);
                dropdown.gameObject.SetActive(false);
                field.gameObject.SetActive(false);
                ColorSelector.gameObject.SetActive(false);
                toggle.isOn = (bool)setting.Value;

                toggle.onValueChanged.AddListener(value =>
                {
                    setting.Value = value;
                });
                break;
            default:
                done = false;
                break;
        }

        if(!done)
        {
            if(setting.Type.IsEnum)
            {
                toggle.gameObject.SetActive(false);
                dropdown.gameObject.SetActive(true);
                field.gameObject.SetActive(false);
                ColorSelector.gameObject.SetActive(false);

                dropdown.options.Clear();
                int i = 0;
                foreach(string v in Enum.GetNames(setting.Type))
                {
                    if(Enum.Parse(setting.Type, v) == setting.Value)
                        dropdown.value = i;
                    string spaced = "";
                    foreach(char chr in v)
                    {
                        if(char.IsUpper(chr))
                            spaced += ' ';
                        spaced += chr;
                    }
                    if(spaced.StartsWith(' '))
                        spaced = spaced[1..];
                    dropdown.options.Add(new(spaced));
                    i++;
                }

                dropdown.onValueChanged.AddListener(i =>
                {
                    setting.Value = Enum.Parse(setting.Type, dropdown.options[i].text.Replace(" ", ""));
                });
            }
        }
    }

    void Update()
    {
        if(setting.Type.IsEnum)
        {
            for(int i = 0; i < dropdown.transform.childCount; i++)
            {
                Transform Child = dropdown.transform.GetChild(i);
                if(Child.name != "Dropdown List") continue;

                RectTransform rectTransform = Child.GetComponent<RectTransform>();
                
                RectTransform Content = Child.GetChild(0).GetChild(0).GetComponent<RectTransform>();
                rectTransform.sizeDelta = new(rectTransform.sizeDelta.x, Mathf.Min(500, Content.rect.height + 20));
            }
        }
    }

}