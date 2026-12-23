using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameBox BoxPrefab;
    [SerializeField] private Image BlackScreen;
    [SerializeField] private TMP_Text GameInfoText;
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
            GameInfoText.text = SaveManager.GetGameInfo(Selected.game);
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
    }
    
    void Update()
    {
        
        BlackScreen.color = new(0, 0, 0, Lerp(BlackScreen.color.a, BSAlphaGoal, GameBoxLerpT, Time.deltaTime));
        GameInfoText.color = new(1, 1, 1, Lerp(GameInfoText.color.a, GITAlphaGoal, GameBoxLerpT, Time.deltaTime));
        if(BlackScreen.color.a == BSAlphaGoal && BSAlphaGoal == 0)
        {
            BlackScreen.gameObject.SetActive(false);
        }
        if(Selected)
        {
            Selected.SetSizeX(Lerp(Selected.rectTransform.rect.width, ScaleForWidth(CenterSizeX), GameBoxLerpT, Time.deltaTime));
            Vector2 pos = Selected.rectTransform.position;
            float halfsizey = Selected.rectTransform.rect.height/2;
            Selected.rectTransform.position = new(Lerp(pos.x, ScaleForWidth(CenterPos.x), GameBoxLerpT, Time.deltaTime), Lerp(pos.y, ScaleForHeight(CenterPos.y) + halfsizey*1.5f, GameBoxLerpT, Time.deltaTime));
            
            Vector3 add = new(Selected.rect.width*1.25f, 0);
            GameInfoText.rectTransform.position = LerpVector3(GameInfoText.rectTransform.position, Selected.rectTransform.position + add, GameBoxLerpT, Time.deltaTime);
        }
        else
        {
            Vector3 pos = GameInfoText.rectTransform.position;
            GameInfoText.rectTransform.position = LerpVector3(pos, new(Screen.width*1.25f, Screen.height/2), GameBoxLerpT, Time.deltaTime);
        }
        GameInfoText.rectTransform.sizeDelta = new(Screen.width - GameInfoText.rectTransform.position.x, Screen.height);
    }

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
}