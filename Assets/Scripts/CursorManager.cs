using UnityEngine;

public enum PointerStates
{
    Rest,
    Hover
}

public class CursorManager : MonoBehaviour
{
    public static CursorManager main { get; private protected set; }
    [SerializeField] private Texture2D hover;
    [SerializeField] private Texture2D rest;

    private Texture2D current;

    void Awake()
    {
        if(main)
        {
            Destroy(gameObject);
            return;
        }
        else main = this;
        current = rest;
    }

    // void Start()
    // {
    //     current = rest;
    // }
    
    void Update()
    {
        #if !UNITY_EDITOR // I remove it for debugging since it spams warnings for some reason, saying the texture is wrong even it's working.
        // current.alphaIsTransparency = true;
        Cursor.SetCursor(current, new(), CursorMode.ForceSoftware);
        #endif
    }

    public void SetPointer(PointerStates state)
    {
        switch(state)
        {
            case PointerStates.Rest:
                current = rest;
                break;
            case PointerStates.Hover:
                current = hover;
                break;
        }
    }
}