//  
//  
//  
//  
//  
//  
//  
//  
//  
//  
//  
//  
//  

using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameBox BoxPrefab;
    [SerializeField] private Image BlackScreen;
    [SerializeField] private TMP_Text GameInfoText;
    [SerializeField] private TMP_InputField PersonalNotesInput;
    [SerializeField] private Button EditNotesButton;
    [SerializeField] private TMP_Text ENBText;
    [SerializeField] private Button DoneButton;
    [SerializeField] private StarsController stars;
    
    [SerializeField] Transform SettingsContent;
    [SerializeField] private Image SettingsBackground;
    [SerializeField] private Image SettingPrefab;
    [SerializeField] private TMP_Text CategoryPrefab;
    [SerializeField] private Image SettingsTransitionScreen;

    [SerializeField] private Image SettingsImage;
    [SerializeField] private Button SettingsBtn;
    [SerializeField] private Sprite CogWheel;
    [SerializeField] private Sprite BackArrow;
    private Transform SettingsScrollView => SettingsContent.parent.parent;
    private float RotationGoal = 0f;
    private float CurrentAbsRotation = 0f; // Absolute Rotation as in it's not between 0 and 360, allowing me to Lerp it to make multiple full rotations without it being %'d to 360 and therefore infinite.
    private const float CogWheelRotation = 22.5f;
    private const float BackArroRotation = 2925f;

    private float SettingsTransitionCurrentTime = 0.25f;
    private const float SettingTransitionTime = 0.25f;
    private float SettingsTransitionOpenX => SettingsTransitionScreen.rectTransform.rect.width;
    private float SettingsTransitionCloseX => -SettingsTransitionScreen.rectTransform.rect.width;
    private float SettingsTransitionCurrentX = 0;
            
    public bool EditingNotes { get; private protected set; } = false;
    private Vector3 ENBInitialSize;
    private float BSAlphaGoal = 0;
    private float GITAlphaGoal = 0;
    public static GameObject UICanvas { get; private protected set; }
    public static Menu main;

    public const float GameBoxLerpT = 0.05f;
    
    /// <summary>
    /// Note that this is based on 1920x1080p resolution.<br></br>
    /// Use <see cref="ScaleForWidth(float)"/> or <see cref="ScaleForHeight(float)"/> to get the correct one for current resolution.
    /// </summary>
    private const float BoxSep = 50;
    private const float BoxSepY = 80;
    
    /// <summary>
    /// Note that this is based on 1920x1080p resolution.<br></br>
    /// Use <see cref="ScaleForWidth(float)"/> or <see cref="ScaleForHeight(float)"/> to get the correct one for current resolution.
    /// </summary>
    private Vector2 CenterPos = new(600, 0);

    /// <summary>
    /// Note that this is based on 1920x1080p resolution.<br></br>
    /// Use <see cref="ScaleForWidth(float)"/> to get the correct one for current resolution.
    /// </summary>
    public const float CenterSizeX = 500;
    
    public bool SettingsOpen
    {
        get => m_SettingsOpen;
        set
        {
            if(value != m_SettingsOpen)
                SettingsTransitionCurrentTime = 0;
            m_SettingsOpen = value;
        }
    }

    private bool m_SettingsOpen = false;
    public GameBox Selected
    {
        get => m_Selected;
        set
        {
            previousSelected = m_Selected;
            m_Selected = value;
            if(!value)
            {
                BlackScreen.transform.SetAsFirstSibling();
                // GameInfoText.transform.SetAsFirstSibling();
                BSAlphaGoal = 0;
                GITAlphaGoal = 0;
                return;
            }
            SetText();
            BlackScreen.gameObject.SetActive(true);
            BSAlphaGoal = 0.7f;
            GITAlphaGoal = 1f;
            BlackScreen.color = new(0, 0, 0, 0);
            BlackScreen.transform.SetAsLastSibling();
            value.transform.SetAsLastSibling();
            GameInfoText.transform.SetAsLastSibling();

            value.Open();
            if(previousSelected)
                previousSelected.Close();
        }
    }
    
    private GameBox previousSelected;
    private GameBox m_Selected;

    /// <summary>
    /// Note that this is based on 1920x1080p resolution.<br></br>
    /// Use <see cref="ScaleForWidth(float)"/> to get the correct one for current resolution.
    /// </summary>
    public const float BoxSizeX = 200;

    void Awake()
    {
        if(main)
        {
            Destroy(gameObject);
            return;
        }

        main = this;
        GameInfoText.text = "";
    }
    
    #region void Start()
    void Start()
    {
        UICanvas = GameObject.FindGameObjectWithTag("UICanvas");
        SaveManager.LoadSave();
        int i = 0;
        foreach(GameStruct game in SaveManager.LoadedSave.games)
        {
            GameBox newbox = Instantiate(BoxPrefab);
            if(!newbox.gameObject.activeSelf)
                newbox.gameObject.SetActive(true);
            newbox.game = game;
            newbox.SetSizeX(BoxSizeX);
            Vector2 size = newbox.UnwakenRectTransform.rect.size;
            newbox.rectTransform.position = new((size.x+BoxSep)*(i % 6 + 1), 1080f - (size.y+BoxSepY) * (i/6 + 1));
            newbox.InitialPos = newbox.rectTransform.position;
            newbox.transform.SetParent(UICanvas.transform);
            
            i++;
        }
        
        print(Application.version);
        BlackScreen.transform.SetAsFirstSibling();
        BlackScreen.gameObject.SetActive(false);
        // SaveManager.Save();

        // Screen.SetResolution(1920, 1080, false);

        EditNotesButton.onClick.AddListener(() =>
        {
            EditingNotes = true;
            GameInfoText.text = SaveManager.GetGameInfo(Selected.game, true);
            PersonalNotesInput.ActivateInputField();
        });
        DoneButton.onClick.AddListener(() =>
        {
            EditingNotes = false;
            SetText();
            PersonalNotesInput.DeactivateInputField();
            CurrentAbsRotation += 720;
        });
        PersonalNotesInput.onDeselect.AddListener((txt) =>
        {
            print("Deselect");
            if(Selected)
            {
                if(string.IsNullOrWhiteSpace(txt))
                    Selected.game.PersonalNotes = "";
                else
                    Selected.game.PersonalNotes = txt.TrimEnd().TrimStart();
            }
        });
        PersonalNotesInput.onSelect.AddListener((txt) =>
        {
            print("Select");
            PersonalNotesInput.pointSize = GameInfoText.fontSize;
            if(Selected)
            {
                PersonalNotesInput.text = Selected.game.PersonalNotes;
            }
            else
                EventSystem.current.SetSelectedGameObject(null);
        });
        PersonalNotesInput.onEndEdit.AddListener((txt) =>
        {
            EventSystem.current.SetSelectedGameObject(null);
            print("End edit");
        });

        ENBInitialSize = EditNotesButton.GetComponent<RectTransform>().rect.size;


        SettingsBtn.onClick.AddListener(() =>
        {
            if(EditingNotes)
            {
                DoneButton.OnPointerClick(new(EventSystem.current));
            }
            else if(Selected)
                Selected = null;
            else
                SettingsOpen = !SettingsOpen;
            EventSystem.current.SetSelectedGameObject(null);
        });
        CreateSettingItems();

        
        SettingsBackground.sprite = GetWallpaper();
        SettingsBackground.color = (Color)SaveManager.GetSetting(SaveManager.SV_WallpaperColor).Value;
        SaveManager.GetSetting(SaveManager.SV_WallpaperColor).Changed.AddListener(value =>
        {
            SettingsBackground.color = (Color)value;
        });
        SaveManager.GetSetting(SaveManager.SV_Wallpaper).Changed.AddListener(value =>
        {
            SettingsBackground.sprite = GetWallpaper();
            print("Changed");
        });
    }
    #endregion
    #region ###
    #endregion
    
    #region void Update()
    void Update()
    {
        CurrentAbsRotation = Lerp(CurrentAbsRotation, RotationGoal, 0.01f, Time.deltaTime);
        if(CurrentAbsRotation > BackArroRotation/2)
            SettingsImage.sprite = BackArrow;
        else
            SettingsImage.sprite = CogWheel;

        SettingsImage.transform.rotation = Quaternion.Euler(0, 0, CurrentAbsRotation);


        BlackScreen.color = new(0, 0, 0, Lerp(BlackScreen.color.a, BSAlphaGoal, GameBoxLerpT, Time.deltaTime));
        GameInfoText.color = new(1, 1, 1, Lerp(GameInfoText.color.a, GITAlphaGoal, GameBoxLerpT, Time.deltaTime));
        if(BlackScreen.color.a == BSAlphaGoal && BSAlphaGoal == 0)
        {
            BlackScreen.gameObject.SetActive(false);
        }
        if(Selected)
        {
            RotationGoal = BackArroRotation;
            Selected.SetSizeX(Lerp(Selected.rectTransform.rect.width, ScaleForWidth(CenterSizeX), GameBoxLerpT, Time.deltaTime));
            Vector2 pos = Selected.rectTransform.position;
            float halfsizey = Selected.rectTransform.rect.height/2;
            Selected.rectTransform.position = new(Lerp(pos.x, ScaleForWidth(CenterPos.x), GameBoxLerpT, Time.deltaTime), Lerp(pos.y, ScaleForHeight(CenterPos.y) + halfsizey*1.5f, GameBoxLerpT, Time.deltaTime));
            
            Vector3 add = new(Selected.rect.width*1.25f, 0);
            GameInfoText.rectTransform.position = LerpVector3(GameInfoText.rectTransform.position, Selected.rectTransform.position + add, GameBoxLerpT, Time.deltaTime);
        }
        else
        {
            RotationGoal = CogWheelRotation;
            Vector3 pos = GameInfoText.rectTransform.position;
            GameInfoText.rectTransform.position = LerpVector3(pos, new(Screen.width*1.25f, Screen.height/2), GameBoxLerpT, Time.deltaTime);
        }
        GameInfoText.rectTransform.sizeDelta = new(Screen.width - GameInfoText.rectTransform.position.x, Screen.height);
        
        SettingsTransitionCurrentTime += Time.deltaTime;
        if(SettingsOpen)
        {
            RotationGoal = BackArroRotation;
            SettingsTransitionCurrentX = SettingsTransitionCloseX + (SettingsTransitionOpenX-SettingsTransitionCloseX) * Mathf.Clamp01(SettingsTransitionCurrentTime/SettingTransitionTime);
        } else
        {
            SettingsTransitionCurrentX = SettingsTransitionOpenX + (SettingsTransitionCloseX-SettingsTransitionOpenX) * Mathf.Clamp01(SettingsTransitionCurrentTime/SettingTransitionTime);
        }
        SettingsTransitionScreen.rectTransform.position = new(SettingsTransitionCurrentX, 0);

        if(SettingsTransitionCurrentX > Screen.width/2 - SettingsTransitionScreen.rectTransform.rect.width/2)
        {
            SettingsBackground.transform.SetAsLastSibling();
            SettingsScrollView.gameObject.SetActive(true);
        } else
        {
            SettingsBackground.transform.SetAsFirstSibling();
            SettingsScrollView.gameObject.SetActive(false);
        }

        Vector2 txtpos = GameInfoText.rectTransform.position;
        if(EditingNotes)
        {
            RectTransform doneRectT = DoneButton.GetComponent<RectTransform>();
            RectTransform inputRectT = PersonalNotesInput.GetComponent<RectTransform>();
            EditNotesButton.transform.position = new(Screen.width/2, Screen.height/2);
            ENBText.color = new(0, 0, 0, 0);
            EditNotesButton.GetComponent<RectTransform>().sizeDelta = new(Screen.width, Screen.height);
            EditNotesButton.interactable = false;
            Graphic graphic = EditNotesButton.targetGraphic;
            graphic.color = new(graphic.color.r, graphic.color.g, graphic.color.b, 0);
            inputRectT.sizeDelta = new(GameInfoText.rectTransform.rect.width, Mathf.Clamp(PersonalNotesInput.textComponent.textBounds.size.y + PersonalNotesInput.pointSize, PersonalNotesInput.pointSize*3, Screen.height - txtpos.y - GameInfoText.textBounds.size.y));
            PersonalNotesInput.transform.position = new(txtpos.x + inputRectT.sizeDelta.x/2, txtpos.y - GameInfoText.textBounds.size.y/2 - inputRectT.rect.height/2);
            PersonalNotesInput.transform.localScale = new(1, 1, 1);

            doneRectT.position = new(inputRectT.position.x, Mathf.Max(inputRectT.position.y-inputRectT.sizeDelta.y, doneRectT.rect.height/2 + 20));
        }
        else
        {
            EditNotesButton.interactable = true;
            Graphic graphic = EditNotesButton.targetGraphic;
            graphic.color = new(graphic.color.r, graphic.color.g, graphic.color.b, 1);
            ENBText.color = new(1, 1, 1, 1);
            RectTransform btnRectT = EditNotesButton.GetComponent<RectTransform>();
            EditNotesButton.transform.position = new(txtpos.x + btnRectT.rect.width/2, Mathf.Max(txtpos.y - GameInfoText.textBounds.size.y/2 - btnRectT.rect.height/2 - 20, btnRectT.rect.height/2 + 20));
            btnRectT.sizeDelta = ENBInitialSize;
            PersonalNotesInput.transform.position = new(Screen.width*2, Screen.height*2);
            PersonalNotesInput.transform.localScale = new();

            DoneButton.transform.position = new(Screen.width*2, Screen.height*2);
        }

        EditNotesButton.transform.SetAsLastSibling();
        DoneButton.transform.SetAsLastSibling();
        PersonalNotesInput.transform.SetAsLastSibling();
        stars.transform.SetAsLastSibling();
        stars.RectT.position = GetStarsControllerPositionAndSetItsSize();
        SettingsBtn.transform.SetAsLastSibling();
        
        SettingsTransitionScreen.transform.SetAsLastSibling();
    }
    #region ###
    #endregion
    #endregion

    void SetText()
    {
        GameInfoText.text = SaveManager.GetGameInfo(Selected.game);
        if(Selected)
            stars.Note = Selected.game.Note-1;
    }

    Vector3 GetStarsControllerPositionAndSetItsSize()
    {
        if(!Selected || (Selected.game.Note == 0 && !EditingNotes)) return new(Screen.width*2, Screen.height*2);
        string old = GameInfoText.text;
        Bounds firstBounds = GameInfoText.textBounds;
        GameInfoText.text = SaveManager.GetGameInfoForSCPosition(Selected.game);
        GameInfoText.ForceMeshUpdate();
        Vector3 size = GameInfoText.textBounds.size;
        GameInfoText.text = old;
        stars.RectT.sizeDelta = new(stars.RectT.sizeDelta.x, GameInfoText.fontSize);
        if(EditingNotes)
            return new(GameInfoText.rectTransform.position.x, GameInfoText.rectTransform.position.y + firstBounds.max.y - size.y + GameInfoText.fontSize/2f);
        else
            return new(GameInfoText.rectTransform.position.x, GameInfoText.rectTransform.position.y + firstBounds.max.y - size.y - GameInfoText.fontSize/2f);
    }

    public void SetNote(int note)
    {
        if(!Selected) return;
        Selected.game.Note = note;
    }

    public Sprite GetWallpaper()
    {
        SettingStruct wallpapersetting = SaveManager.GetSetting(SaveManager.SV_Wallpaper);
        wallpapersetting.Value ??= SaveManager.GetDefaultSetting(SaveManager.SV_Wallpaper).Value;
        
        Sprite FromResources = Resources.Load<Sprite>($"Wallpapers/{(string)wallpapersetting.Value}");
        if(!FromResources)
        {
            if(!File.Exists((string)wallpapersetting.Value))
            {
                wallpapersetting.Value = SaveManager.GetDefaultSetting(SaveManager.SV_Wallpaper).Value;
                FromResources = Resources.Load<Sprite>($"Wallpapers/{(string)wallpapersetting.Value}");
                return FromResources;
            }
            Texture2D tex = new(1, 1)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat
            };
            tex.LoadImage(File.ReadAllBytes((string)wallpapersetting.Value));
            return Sprite.Create(tex, new(0, 0, tex.width, tex.height), new());
        }
        return FromResources;
    }

    private void CreateSettingItems()
    {
        for(int i = 0; i < SettingsContent.childCount; i++)
        {
            Destroy(SettingsContent.GetChild(i).gameObject);
        }
        foreach(string categ in SaveManager.GetCategories())
        {
            TMP_Text categItem = Instantiate(CategoryPrefab);
            categItem.text = categ;
            categItem.transform.SetParent(SettingsContent);

            foreach(SettingStruct setting in SaveManager.GetCategorySettings(categ))
            {
                Image settingItem = Instantiate(SettingPrefab);
                settingItem.GetComponent<SettingItemScript>().setting = setting;
                settingItem.transform.SetParent(SettingsContent);
            }
        }
    }

    
    #region Useful Stuff
    public static float Lerp(float a, float b, float t, float dt)
    {
        if(Mathf.Abs(a-b) < 0.0001)
            return b;
        return a + (b-a) * (1 - Mathf.Pow(t, dt));
    }

    public static Vector3 LerpVector3(Vector3 a, Vector3 b, float t, float dt, bool includeZ = false)
    {
        if(includeZ)
            return new(Lerp(a.x, b.x, t, dt), Lerp(a.y, b.y, t, dt), Lerp(a.z, b.z, t, dt));
        return new(Lerp(a.x, b.x, t, dt), Lerp(a.y, b.y, t, dt));
    }

    public static float ScaleForWidth(float v)
    {
        return v/1920f * Screen.width;
    }

    public static float ScaleForHeight(float v)
    {
        return v/1080f * Screen.height;
    }

    public static Vector3 ScaleVector(Vector3 v)
    {
        return new(ScaleForWidth(v.x), ScaleForHeight(v.y), v.z);
    }

    public static float GetInitialBoxY(int i)
    {
        return 1080f - (GameBox.GetSizeY(BoxSizeX)+BoxSepY) * (i/5 + 1);
    }

    public static float GetShelfY(int i)
    {
        return ScaleForHeight(GetInitialBoxY(i*5))  - GameBox.GetSizeY(ScaleForWidth(BoxSizeX))/2;
    }
    #region ###
    #endregion
    #endregion
}