using UnityEngine;
using UnityEngine.UI;
using System.IO;
using DTO = System.DateTimeOffset;
using Process = System.Diagnostics.Process;
using IntPtr = System.IntPtr;
using System.Data.Common;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(AudioSource), typeof(SpriteRenderer), typeof(RectTransform))]
public class GameBox : MonoBehaviour
{
    public RectTransform rectTransform { get; private protected set; }
    public Rect rect => rectTransform != null ? rectTransform.rect : new();
    public RectTransform UnwakenRectTransform => GetComponent<RectTransform>();
    public Texture2D CoverTexture;
    public Texture2D DiskTexture;
    public string FallBackTexturePath = "dot";

    public Vector3 InitialPos = new();
    
    [System.NonSerialized] public GameStruct game;
    public float OpenValue = 0f;

    public const float ThicknessRatio = 0.25f;
    public const float DiskRatio = 13.5f/12;
    public const float DiskRatioFromDisk = 12/13.5f;

    public float RestSizeX = Menu.BoxSizeX;

    [SerializeField] private RectTransform Cover;
    [SerializeField] private RectTransform ThicknessPart;
    [SerializeField] private RectTransform MiddlePart;
    [SerializeField] private Image CoverImage;
    [SerializeField] private Image Disk;

    private float OpenValueGoal = 0f;
    private float StateChangedTimer = 0f;
    private readonly float StateChangeDuration = 0.25f;
    private float StateChangeProgressSave = 0f;
    private float PreviousOpenValueGoal = 0f;

    public Color BoxColor = Color.aliceBlue;

    private AudioSource[] audiosrc;
    private AudioSource openSFX;
    private AudioSource closeSFX;
    private float openSFXTime = 0;
    private float closeSFXTime = 0;

    public bool IsRunning { get; private protected set; } = false;
    private long StartUnix = 0;
    private float StartPlaytime = 0;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        audiosrc = GetComponents<AudioSource>();
        foreach(AudioSource src in audiosrc)
        {
            if(src.clip.name == "BoxClosingSfx")
                closeSFX = src;
            else if(src.clip.name == "BoxOpeningSfx")
                openSFX = src;
        }
        if(!openSFX || !closeSFX)
        {
            Debug.LogError($"Missing {(openSFX == null ? "Open SFX" : "")}{(openSFX == null && closeSFX == null ? " and " : "")}{(closeSFX == null ? "Close SFX" : "")}. Destroying instance.");
            Destroy(gameObject);
            return;
        }
    }
    
    private static int Next_ID = 0;
    private int id = 0;
    void Start()
    {
        id = Next_ID;
        Next_ID++;
        try
        {
            CoverTexture = new(2, 2)
            {
                filterMode = FilterMode.Point
            };
            CoverTexture.LoadImage(File.ReadAllBytes(game.CoverImagePath));
        } catch
        {
            CoverTexture = Resources.Load<Texture2D>(FallBackTexturePath);
        }
        try
        {
            DiskTexture = new(2, 2)
            {
                filterMode = FilterMode.Point
            };
            DiskTexture.LoadImage(File.ReadAllBytes(game.DiskImagePath));
        } catch
        {
            DiskTexture = CoverTexture;
        }
        
        //// That was before making the GPUHungryDisk shader \\\\
        // Texture2D DiskTex = GenerateDiskTexture(CoverTexture);
        // Disk.sprite = Sprite.Create(DiskTex, new(0, 0, DiskTex.width, DiskTex.height), new(0, 0), DiskTex.width*DiskRatio);
        // Disk.SetNativeSize();
        ////\\\\

        CoverImage.sprite = Sprite.Create(CoverTexture, new(0, 0, CoverTexture.width, CoverTexture.height), new(0, 0));
        MiddlePart.gameObject.SetActive(false);

        RefreshDuration = id*0.5f;
    }
    
    private float ProcessesRefreshTime = 0;
    private float RefreshDuration;
    private const float FinalRefreshDuration = 5;
    private Process[] processes;
    void Update()
    {
        long unix = DTO.Now.ToUnixTimeSeconds();
        if(!game.OnDifferentDevice && !string.IsNullOrEmpty(game.ProcessName))
        {
            ProcessesRefreshTime += Time.deltaTime;
            if(ProcessesRefreshTime >= RefreshDuration)
            {
                ProcessesRefreshTime = 0;
                RefreshDuration = FinalRefreshDuration;
                // print($"Refreshed ({id})");
                processes = Process.GetProcessesByName(game.ProcessName);
            }
            
            bool haswindow = false;
            if(processes is not null)
                foreach(Process p in processes)
                {
                    if(p.MainWindowHandle != IntPtr.Zero)
                    {
                        haswindow = true;
                        break;
                    }
                }
            bool RunningNow = haswindow;
            if(IsRunning)
            {
                // print($"{game.ProcessName} is running");
                if(RunningNow)
                    game.TotalPlaytime = StartPlaytime + (unix-StartUnix);
                if(!RunningNow)
                {
                    IsRunning = false;
                }
            }
            else if(RunningNow)
            {
                StartPlaytime = game.TotalPlaytime;
                StartUnix = unix;
                IsRunning = true;
            }
        } else
        {
            if(IsRunning)
            {
                game.TotalPlaytime = StartPlaytime + (unix-StartUnix);
            }
        }
        
        if(openSFX.time < openSFXTime)
            openSFX.time = openSFXTime;
        if(closeSFX.time < closeSFXTime)
            closeSFX.time = closeSFXTime;
        if(openSFX.isPlaying && openSFX.time >= openSFXTime + 1 - Time.deltaTime*2) // I substract Time.deltaTime*2 in case it overshoots and starts the next part of the audio, making an ugly audible artifact
            openSFX.Stop();
        if(closeSFX.isPlaying && closeSFX.time >= closeSFXTime + 1 - Time.deltaTime*2) // Same here
            closeSFX.Stop();
    
        
        if((rectTransform.position != Menu.ScaleVector(InitialPos) || rectTransform.rect.width != Menu.ScaleForWidth(RestSizeX)) && Menu.main.Selected != this)
        {
            if(OpenValueGoal != 0)
                Close();
            Vector2 pos = rectTransform.position;
            rectTransform.position = new(Menu.Lerp(pos.x, Menu.ScaleForWidth(InitialPos.x), Menu.GameBoxLerpT, Time.deltaTime), Menu.Lerp(pos.y, Menu.ScaleForHeight(InitialPos.y), Menu.GameBoxLerpT, Time.deltaTime));
            SetSizeX(Menu.Lerp(rectTransform.rect.width, Menu.ScaleForWidth(RestSizeX), Menu.GameBoxLerpT, Time.deltaTime));
        }

        StateChangedTimer += Time.deltaTime;

        Vector2 ThicknessSize = new(ThicknessRatio*OpenValue*rectTransform.sizeDelta.x, rectTransform.sizeDelta.y);

        // Vector2 MiddleOne = new(ThicknessRatio*(0.5f-Mathf.Abs(-0.5f+OpenValue))*rectTransform.sizeDelta.x, rectTransform.sizeDelta.y);
        if(OpenValue != OpenValueGoal)
            RunAnim();
        Cover.localScale = new((1-OpenValue-0.5f)/0.5f, 1);
        CoverImage.rectTransform.localScale = new(0.95f, 0.95f);
        Cover.localPosition = new(-ThicknessSize.x, 0);
        if(OpenValue > 0.5f)
            CoverImage.gameObject.SetActive(false);
        else
            CoverImage.gameObject.SetActive(true);

        
        ThicknessPart.sizeDelta = ThicknessSize;
        ThicknessPart.localPosition = new(-ThicknessSize.x/2, 0);

        Disk.rectTransform.sizeDelta = new(rectTransform.rect.width*DiskRatioFromDisk, rectTransform.rect.width*DiskRatioFromDisk);

        // MiddlePart.sizeDelta = MiddleOne;
        // MiddlePart.localPosition = new(Cover.localScale.x*rectTransform.rect.width, 0);
        // print($"{MiddlePart.localPosition.x} | {Cover.localScale.x}*{rectTransform.rect.width}");
    }

    void OnDrawGizmos()
    {
        GetComponent<Image>().color = BoxColor;
        Cover.GetComponent<Image>().color = BoxColor;
        ThicknessPart.GetComponent<Image>().color = BoxColor;
        MiddlePart.GetComponent<Image>().color = BoxColor;
    }

    public void Open(bool skip = false)
    {
        if(skip)
        {
            PreviousOpenValueGoal = OpenValueGoal;
            OpenValueGoal  = 0.9f;
            OpenValue  = 0.9f;
            StateChangedTimer = StateChangeDuration;
        }
        PreviousOpenValueGoal = OpenValueGoal;
        OpenValueGoal = 0.9f;
        StateChangeProgressSave = OpenValue/OpenValueGoal;
        StateChangedTimer = 0f;

        openSFXTime = Random.Range(0, Mathf.FloorToInt(openSFX.clip.length));
        openSFX.time = openSFXTime;
        if(openSFX.isPlaying)
            openSFX.Stop();
        openSFX.Play();
    }

    public void Close()
    {
        PreviousOpenValueGoal = OpenValueGoal;
        StateChangeProgressSave = 1-OpenValue/OpenValueGoal;
        OpenValueGoal = 0;
        StateChangedTimer = 0f;
    }

    public void ForceStartTimer()
    {
        if(IsRunning) return;
        StartUnix = DTO.UtcNow.ToUnixTimeSeconds();
        StartPlaytime = game.TotalPlaytime;
        IsRunning = true;
    }

    public void ForceStopTimer()
    {
        if(!IsRunning) return;
        IsRunning = false;
    }

    public void ToggleOpenState()
    {
        if(OpenValueGoal == 0)
            Open();
        else
            Close();
    }

    private void RunAnim()
    {
        if(OpenValue == OpenValueGoal) return;
        OpenValue = Mathf.Lerp(PreviousOpenValueGoal, OpenValueGoal, StateChangedTimer/StateChangeDuration + StateChangeProgressSave);
        if(Mathf.Abs(OpenValue-OpenValueGoal) < 0.01)
        {
            OpenValue = OpenValueGoal;
            if(OpenValueGoal == 0)
            {
                closeSFXTime = Random.Range(0, Mathf.FloorToInt(closeSFX.clip.length));
                closeSFX.time = closeSFXTime;
                if(closeSFX.isPlaying)
                    closeSFX.Stop();
                closeSFX.Play();
            }
        }
    }
    

    // I leave it here even though I don't use it anymore as a souvenir
    // private Texture2D GenerateDiskTexture(Texture2D tex)
    // {
    //     Texture2D newTex = new(250, 250)
    //     {
    //         filterMode = FilterMode.Point,
    //     };
    //     float RatioW = tex.width/newTex.width;
    //     float RatioH = tex.height/newTex.height;
    //     for(int y = 0; y < newTex.height; y++)
    //     for(int x = 0; x < newTex.width; x++)
    //     {
    //         float cx = newTex.width/2f;
    //         float cy = newTex.height/2f;
    //         float dist = Mathf.Sqrt(Mathf.Pow(x - cx, 2) + Mathf.Pow(y - cy, 2));
    //         if(dist < newTex.width/2 - 0.02*newTex.width && dist > newTex.width*0.15)
    //             newTex.SetPixel(x, y, GetAverageColorFromArea(tex, new(x*RatioW, y*RatioH, RatioW, RatioH)));
    //         else if (dist < newTex.width/2 + 0.01*newTex.width && dist > newTex.width*0.3)
    //             newTex.SetPixel(x, y, new Color(1, 1, 1, 0.5f));
    //         else if (dist > newTex.width*0.1 - 0.03*newTex.width && dist < newTex.width*0.3)
    //             newTex.SetPixel(x, y, new Color(1, 1, 1, 0.5f));
    //         else
    //             newTex.SetPixel(x, y, new Color(0, 0, 0, 0));
    //     }
    //     newTex.Apply();
    //     return newTex;
    // }

    // private Color GetAverageColorFromArea(Texture2D tex, Rect area)
    // {
    //     List<float> R = new();
    //     List<float> G = new();
    //     List<float> B = new();

    //     for(int y = 0; y < area.height; y++)
    //     for(int x = 0; x < area.width; x++)
    //     {
    //         Color pix = tex.GetPixel((int)area.x + x, (int)area.y + y);
    //         R.Add(pix.r);
    //         G.Add(pix.g);
    //         B.Add(pix.b);
    //     }

    //     return new Color(R.ToArray().Sum()/R.Count, G.ToArray().Sum()/G.Count, B.ToArray().Sum()/B.Count);
    // }

    public void SetSizeX(float v)
    {
        rectTransform.sizeDelta = new(v, v*23f/16f);
    }

    public void SetSizeY(float v)
    {
        rectTransform.sizeDelta = new(v*16f/23f, v);
    }


    public static float GetSizeX(float y)
    {
        return y*16f/23f;
    }

    public static float GetSizeY(float x)
    {
        return x*23f/16f;
    }
}