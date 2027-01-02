/////////////////////////////////////////////////////////////////////////////////////////////////////////////////
//                                                                                                             //
//  Made By                                                                                                    //
//    #########   #########                                                #########                 ######    //
//    #:::::::#   #:::::::#                                                 #::::::#                ##::::##   //
//    #::::::::#  #:::::::#                                                 #::::::#                 ######    //
//    #:::::::::# #:::::::#      ############                               #::::::#                           //
//    #::::::::::#::::::::#                ###        ###############       #::::::#              #########    //
//    #:::::::::::::::::::#     ############ ##     ###:::::::#########     #::::::#             #:::::::#     //
//    #:::::::::::::::::::#    #:::::::::::####    #:::::::####      ###    #:::::::########     #:::::::#     //
//    #:::::::::::::::::::#   #:::######:::####    #::::::#                 #::::::::::::::##    #:::::::#     //
//    #:::::::##::::::::::#   #::#      #::####    #::::::#                 #::::::###::::::#    #:::::::#     //
//    #:::::::# ##::::::::#   #:::######:::####    #:::::::####      ###    #:::::#   #:::::#    #:::::::#     //
//    #:::::::#  ##:::::::#    #:::::::::::####     ###:::::::########      #:::::#   #:::::#    #:::::::#     //
//    #########   #########     ###########  ###      ##############        #######   #######     #########    //
///                                                                                                           ///
//          ##############                                                                                     //
//       ###::::::::::###                                                                                      //
//      ##:::::::###                                                                                           //
//     ##:::::##                                                                                               //
//      ##::::##                                                                                               //
//       ##::::::####                                                                                          //
//          ##:::::::####                                                                                      //
//              ##:::::::##                                                                                    //
//                ##::::::##                                                                                   //
//              ##::::::###                                                                                    //
//          ###::::::::##                                                                                      //
//      ###############  tem                                                                                   //
//                            *Ascii art ALSO made by NachiStem.                                               //
//                            *Yes, I got too lazy to finish at the end.                                       //
//                                                                                                             //
/////////////////////////////////////////////////////////////////////////////////////////////////////////////////

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum GameCreationStep
{
    CoverImageChoice,
    ProgramSelection,
    ChoosingName
}

public class Menu : MonoBehaviour
{
    public static readonly string[] WindowsDefault = new string[4]
    {
        "Explorer.EXE",
        "TextInputHost",
        "SystemSettings",
        "ApplicationFrameHost"
    };
    public static Process[] Processes => Process.GetProcesses().Where(p => p.MainWindowHandle != IntPtr.Zero && !WindowsDefault.Contains(p.ProcessName) && p.ProcessName != Application.productName).ToArray();


    [SerializeField] private GameBox BoxPrefab;
    [SerializeField] private Image BlackScreen;
    [SerializeField] private TMP_Text GameInfoText;
    [SerializeField] private TMP_InputField PersonalNotesInput;
    [SerializeField] private Button EditNotesButton;
    [SerializeField] private TMP_Text ENBText;
    [SerializeField] private Button DoneButton;
    [SerializeField] private Button StartTimerButton;
    [SerializeField] private TMP_Text StartTimerText;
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

    private GameBox AddGame;
    [SerializeField] private Texture2D AddGameTexture;
    [SerializeField] private TMP_Text NextText;
    [SerializeField] private Button Next;
    [SerializeField] private Button ChooseImage;
    [SerializeField] private TMP_Dropdown ProcessesDropdown;
    [SerializeField] private TMP_InputField GameNameInput;
    private GameCreationStep CurrentGameAddStep = GameCreationStep.CoverImageChoice;

    private float SettingsTransitionCurrentTime = 0.25f;
    private const float SettingTransitionTime = 0.25f;
    private float SettingsTransitionOpenX => SettingsTransitionScreen.rectTransform.rect.width;
    private float SettingsTransitionCloseX => -SettingsTransitionScreen.rectTransform.rect.width;
    private float SettingsTransitionCurrentX = 0;
            
    public bool EditingNotes { get; private protected set; } = false;
    private Vector3 ENBInitialSize;
    private float BSAlphaGoal = 0;
    private float GITAlphaGoal = 0;
    public static Transform UICanvas { get; private protected set; }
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
            SetActive(BlackScreen.gameObject, true);
            BSAlphaGoal = 0.7f;
            GITAlphaGoal = 1f;
            BlackScreen.color = new(0, 0, 0, 0);
            BlackScreen.transform.SetAsLastSibling();
            value.transform.SetAsLastSibling();
            GameInfoText.transform.SetAsLastSibling();
            
            if(value != AddGame)
                value.Open();
            else
                CurrentGameAddStep = GameCreationStep.CoverImageChoice;
            if(previousSelected)
                previousSelected.Close();
        }
    }
    
    private GameBox previousSelected;
    private GameBox m_Selected;
    private float SelectedPreviousPlaytime = 0;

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
        Application.runInBackground = true;
        UICanvas = GameObject.FindGameObjectWithTag("UICanvas").transform;
        SaveManager.LoadSave();
        int i = 0;
        foreach(GameStruct game in SaveManager.LoadedSave.games)
        {
            GameBox newbox = Instantiate(BoxPrefab);
            SetActive(newbox.gameObject, true);
            newbox.game = game;
            newbox.SetSizeX(BoxSizeX);
            Vector2 size = newbox.UnwakenRectTransform.rect.size;
            newbox.rectTransform.position = new((size.x+BoxSep)*(i % 6 + 1), 1080f - (size.y+BoxSepY) * (i/6 + 1));
            newbox.InitialPos = newbox.rectTransform.position;
            newbox.transform.SetParent(UICanvas);
            
            i++;
        }

        AddGame = Instantiate(BoxPrefab);
        AddGame.FallBackTexturePath = "AddGame";
        AddGame.SetSizeX(AddGame.RestSizeX);
        AddGame.InitialPos = new(1900 - BoxSizeX*1.5f, 50);
        AddGame.rectTransform.position = AddGame.InitialPos;
        AddGame.game = new()
        {
            DisplayName = "Add a New Game"
        };
        AddGame.transform.SetParent(UICanvas);
        
        // print(Application.version);
        BlackScreen.transform.SetAsFirstSibling();
        SetActive(BlackScreen.gameObject, false);
        // SaveManager.Save();

        // Screen.SetResolution(1920, 1080, false);

        EditNotesButton.onClick.AddListener(() =>
        {
            SetActive(PersonalNotesInput.gameObject, true);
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

        ChooseImage.onClick.AddListener(() =>
        {
            FileDialogManager.OpenDialog("Choose Image");
        });
        Next.onClick.AddListener(() =>
        {
            if(CurrentGameAddStep == GameCreationStep.ChoosingName)
            {
                GameStruct AddedGame = AddGame.game;
                AddedGame.TotalPlaytime = 0;
                AddedGame.DisplayName = GameNameInput.text;
                    
                
                
                GameBox newbox = Instantiate(BoxPrefab);
                SetActive(newbox.gameObject, true);
                newbox.game = AddedGame;
                newbox.SetSizeX(BoxSizeX);
                Vector2 size = newbox.UnwakenRectTransform.rect.size;
                newbox.SetSizeX(AddGame.rectTransform.rect.width);
                newbox.rectTransform.position = AddGame.rectTransform.position;
                newbox.InitialPos = new((size.x+BoxSep)*(SaveManager.LoadedSave.games.Count % 6 + 1), 1080f - (size.y+BoxSepY) * (SaveManager.LoadedSave.games.Count/6 + 1));
                newbox.transform.SetParent(UICanvas);

                newbox.Open(true);

                SaveManager.LoadedSave.games.Add(AddedGame);
                AddGame.game = new();
                Selected = null;

                AddGame.SetSizeX(ScaleForWidth(BoxSizeX));
                AddGame.rectTransform.position = ScaleVector(new(AddGame.InitialPos.x, AddGame.InitialPos.y - GameBox.GetSizeY(ScaleForWidth(BoxSizeX))));
            }
            else
                CurrentGameAddStep++;
        });

        GameNameInput.onSubmit.AddListener(txt =>
        {
            print("Submit");
            AddGame.game.DisplayName = txt;
        });
        GameNameInput.onDeselect.AddListener(txt =>
        {
            GameNameInput.OnSubmit(new(EventSystem.current));
        });
        GameNameInput.onEndEdit.AddListener(txt =>
        {
            GameNameInput.OnSubmit(new(EventSystem.current));
        });

        StartTimerButton.onClick.AddListener(() =>
        {
            if(!Selected || !Selected.game.OnDifferentDevice) return;
            if(!Selected.IsRunning)
                Selected.ForceStartTimer();
            else
                Selected.ForceStopTimer();
        });
    }
    #endregion
    #region ###
    #endregion
    
    #region void Update()
    void Update()
    {
        if(Application.isFocused)
        {
            if(QualitySettings.vSyncCount != 0)
                QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = Mathf.RoundToInt((float)Screen.mainWindowDisplayInfo.refreshRate.value);
            print($"{Application.targetFrameRate} | {Screen.mainWindowDisplayInfo.refreshRate.value}");
        }
        else
            Application.targetFrameRate = 5; // Lower the frame rate when unfocused to save resources.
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
            SetActive(BlackScreen.gameObject, false);
        }
        Vector2 txtpos = GameInfoText.rectTransform.position;
        if(Selected == AddGame)
        {
            RotationGoal = BackArroRotation;
            AddGame.SetSizeX(Lerp(AddGame.rectTransform.rect.width, ScaleForWidth(CenterSizeX), GameBoxLerpT, Time.deltaTime));
            Vector2 pos = AddGame.rectTransform.position;
            float halfsizey = AddGame.rectTransform.rect.height/2;
            
            Vector3 add = new(AddGame.rect.width*1.25f, 0);
            GameInfoText.rectTransform.position = LerpVector3(GameInfoText.rectTransform.position, AddGame.rectTransform.position + add, GameBoxLerpT, Time.deltaTime);


            EditNotesButton.interactable = false;
            EditNotesButton.GetComponent<RectTransform>().sizeDelta = new(Screen.width, Screen.height);
            EditNotesButton.transform.position = new(Screen.width/2, Screen.height/2);

            Graphic graphic = EditNotesButton.targetGraphic;
            graphic.color = new(graphic.color.r, graphic.color.g, graphic.color.b, 0);
            ENBText.color = new(1, 1, 1, 0);

            NextText.text = "Next";
            RectTransform ChooseImageRect = ChooseImage.GetComponent<RectTransform>();
            RectTransform ProcessesRect = ProcessesDropdown.GetComponent<RectTransform>();
            RectTransform NextRectT = Next.GetComponent<RectTransform>();
            float zero = GameInfoText.rectTransform.position.x;
            switch(CurrentGameAddStep)
            {
                case GameCreationStep.CoverImageChoice:
                    AddGame.rectTransform.position = new(Lerp(pos.x, ScaleForWidth(CenterPos.x/2), GameBoxLerpT, Time.deltaTime), Lerp(pos.y, ScaleForHeight(CenterPos.y) + halfsizey*1.5f, GameBoxLerpT, Time.deltaTime));
                    GameInfoText.text = "New Game\nThe game you want to add must be running to detect it and assign it, unless it's on another device. I can't magically detect games running on devices I don't even know exist, suprisingly.\n\nFirst, select a cover image (You can also leave it blank) (Not implemented yet, just click next):";
                    Next.transform.position = new(zero + ChooseImageRect.rect.width, txtpos.y - GameInfoText.textBounds.size.y/2 - NextRectT.rect.height/2 - 20);
                    ChooseImage.transform.position = new(zero + ChooseImageRect.rect.width/2, Next.transform.position.y);
                    SetActive(ChooseImage.gameObject, true);
                    SetActive(ProcessesDropdown.gameObject, false);
                    SetActive(GameNameInput.gameObject, false);
                    GameNameInput.text = "";
                    ProcessesDropdown.value = 0;
                    break;
                case GameCreationStep.ProgramSelection:
                    AddGame.rectTransform.position = new(Lerp(pos.x, ScaleForWidth(CenterPos.x), GameBoxLerpT, Time.deltaTime), Lerp(pos.y, ScaleForHeight(CenterPos.y) + halfsizey*1.5f, GameBoxLerpT, Time.deltaTime));
                    if(AddGame.OpenValue == 0)
                        AddGame.Open();
                    GameInfoText.text = "New Game\nNext up! Select a program to assign the game to. The play timer will increase whenever it's running  (or whenever you tell it to if it's on antoher device).";
                    
                    
                    Next.transform.position = new(zero + ProcessesRect.rect.width, txtpos.y - GameInfoText.textBounds.size.y/2 - NextRectT.rect.height/2 - 20);
                    SetActive(ProcessesDropdown.gameObject, true);
                    ProcessesDropdown.transform.position = new(zero, Next.transform.position.y);
                    if(ProcessesDropdown.options.Count-1 != Processes.Length)
                    {
                        RefreshProcessesDD();
                        // print($"Refreshed Processes! {ProcessesDropdown.options.Count} {Processes.Length}");
                    }
                    
                    SetActive(ChooseImage.gameObject, false);
                    SetActive(GameNameInput.gameObject, false);

                    AddGame.game.DisplayName = ProcessesDropdown.options[ProcessesDropdown.value].text;
                    AddGame.game.ProcessName = ProcessesDropdown.options[ProcessesDropdown.value].text;
                    AddGame.game.OnDifferentDevice = ProcessesDropdown.value == 0;
                    break;
                case GameCreationStep.ChoosingName:
                    SetActive(GameNameInput.gameObject, true);
                    if(!GameNameInput.interactable)
                        GameNameInput.interactable = true;
                    RectTransform GameNameRect = GameNameInput.GetComponent<RectTransform>();
                    GameInfoText.text = "New Game\nAnd finally, choose a display name.";
                    NextText.text = "Finish";
                    Next.transform.position = new(zero + GameNameRect.rect.width, txtpos.y - GameInfoText.textBounds.size.y/2 - NextRectT.rect.height/2 - 20);
                    if(ProcessesDropdown.gameObject.activeSelf)
                    {
                        SetActive(ProcessesDropdown.gameObject, false);
                    }
                    GameNameInput.transform.position = new(zero, Next.transform.position.y);

                    break;
            }
        }
        else
        {
            SetActive(GameNameInput.gameObject, false);
            SetActive(ChooseImage.gameObject, false);
            SetActive(ProcessesDropdown.gameObject, false);
            if(Selected)
            {
                if(Selected.game.TotalPlaytime != SelectedPreviousPlaytime)
                {
                    SetText();
                    SelectedPreviousPlaytime = Selected.game.TotalPlaytime;
                }
                if(GameNameInput.interactable)
                    GameNameInput.interactable = false;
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
            SetActive(SettingsScrollView.gameObject, true);
        } else
        {
            SettingsBackground.transform.SetAsFirstSibling();
            SetActive(SettingsScrollView.gameObject, false);
        }
        if(EditingNotes)
        {
            SetActive(StartTimerButton.gameObject, false);
            SetActive(PersonalNotesInput.gameObject, true);
            SetActive(DoneButton.gameObject, true);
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
        else if(Selected != AddGame)
        {
            SetActive(Next.gameObject, false);
            ChooseImage.transform.position = Next.transform.position;
            ProcessesDropdown.transform.position = Next.transform.position;
            GameNameInput.transform.position = Next.transform.position;

            EditNotesButton.interactable = true;
            Graphic graphic = EditNotesButton.targetGraphic;
            graphic.color = new(graphic.color.r, graphic.color.g, graphic.color.b, 1);
            ENBText.color = new(1, 1, 1, 1);
            RectTransform btnRectT = EditNotesButton.GetComponent<RectTransform>();
            EditNotesButton.transform.position = new(txtpos.x + btnRectT.rect.width/2, Mathf.Max(txtpos.y - GameInfoText.textBounds.size.y/2 - btnRectT.rect.height/2 - 20, btnRectT.rect.height/2 + 20));
            btnRectT.sizeDelta = ENBInitialSize;
            SetActive(PersonalNotesInput.gameObject, false);
            
            SetActive(DoneButton.gameObject, false);
            if(Selected && Selected.game.OnDifferentDevice)
            {
                SetActive(StartTimerButton.gameObject,  true);
                StartTimerButton.transform.position = new(btnRectT.position.x + btnRectT.rect.width, btnRectT.position.y);
                if(Selected.IsRunning)
                    StartTimerText.text = "Stop Timer";
                else
                    StartTimerText.text = "Start Timer";
            }
            else
                SetActive(StartTimerButton.gameObject, false);
        } else
            SetActive(Next.gameObject, true);

        EditNotesButton.transform.SetAsLastSibling();
        DoneButton.transform.SetAsLastSibling();
        PersonalNotesInput.transform.SetAsLastSibling();
        stars.transform.SetAsLastSibling();
        stars.RectT.position = GetStarsControllerPositionAndSetItsSize();
        SettingsBtn.transform.SetAsLastSibling();
        
        SettingsTransitionScreen.transform.SetAsLastSibling();

        Next.transform.SetAsLastSibling();
        ChooseImage.transform.SetAsLastSibling();
        ProcessesDropdown.transform.SetAsLastSibling();
        GameNameInput.transform.SetAsLastSibling();
        StartTimerButton.transform.SetAsLastSibling();
    }
    #region ###
    #endregion
    #endregion
    
    private void RefreshProcessesDD()
    {
        ProcessesDropdown.options.Clear();
        ProcessesDropdown.options.Add(new("Game is on another device."));
        
        foreach(Process process in Processes)
        {
            ProcessesDropdown.options.Add(new(process.ProcessName));
        }

        ProcessesDropdown.captionText.text = "Game is on another device.";
        ProcessesDropdown.value = 0;
    }

    void SetText()
    {
        GameInfoText.text = SaveManager.GetGameInfo(Selected.game, EditingNotes);
        if(Selected && !EditingNotes)
            stars.Note = Selected.game.Note-1;
    }

    Vector3 GetStarsControllerPositionAndSetItsSize()
    {
        if(Selected == AddGame || !Selected || (Selected.game.Note == 0 && !EditingNotes)) return new(Screen.width*2, Screen.height*2);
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

    public void SetActive(GameObject obj, bool value)
    {
        if(obj.activeSelf != value)
            obj.SetActive(value);
    }
    #region ###
    #endregion
    #endregion
}