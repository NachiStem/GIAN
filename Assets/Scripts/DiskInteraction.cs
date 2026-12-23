using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(RectTransform))]
public class DiskInteraction : MaterialScript, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [SerializeField] private GameBox gamebox;
    private bool TextureSet = false;

    public bool IsBeingHovered { get; private set; } = false;
    public bool CanGrabDisk { get; private set; } = false;
    public RectTransform rectTransform { get; private protected set; }

    private bool held = false;
    private float DiskDragStartAngleDif = 0;
    private float SavedRotation = 0f;
    private float DiskVelocity = 0;
    private float PreviousRotation = 0;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        
        if(gamebox.DiskTexture != null)
        {
            MaterialObject.material.SetTexture("_DiskTex", gamebox.DiskTexture);
            TextureSet = true;
        }
    }

    void Update()
    {
        if(!TextureSet && gamebox.DiskTexture != null)
        {
            MaterialObject.material.SetTexture("_DiskTex", gamebox.DiskTexture);
            TextureSet = true;
        }

        Mouse mouse = Mouse.current;
        Vector2 MousePos = mouse.position.value;
        Vector2 c = transform.position;
        if(CanGrabDisk)
        {
            if(mouse.leftButton.wasPressedThisFrame)
            {
                held = true;
                float angle = Mathf.Atan2(c.y - MousePos.y, c.x - MousePos.x)*Mathf.Rad2Deg;
                DiskDragStartAngleDif = angle-transform.rotation.z;
                SavedRotation = transform.localEulerAngles.z;
            }
        }
        

        if(held)
        {
            DiskVelocity = 0;
            PreviousRotation = transform.localEulerAngles.z;
            transform.localEulerAngles = new(0, 0, (Mathf.Atan2(c.y - MousePos.y, c.x - MousePos.x)*Mathf.Rad2Deg) - DiskDragStartAngleDif + SavedRotation);

            if(mouse.leftButton.wasReleasedThisFrame)
            {
                held = false;
                DiskVelocity = transform.localEulerAngles.z-PreviousRotation;
            }
        }
        
        DiskVelocity *= 0.95f;
        transform.Rotate(new(0, 0, DiskVelocity));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        IsBeingHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        IsBeingHovered = false;
        CursorManager.main.SetPointer(PointerStates.Rest);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        Mouse mouse = Mouse.current;
        Vector2 mousepos = new(mouse.position.x.value, mouse.position.y.value);
        float dist = Vector2.Distance(mousepos, transform.position);
        if(!IsBeingHovered)
        {
            CursorManager.main.SetPointer(PointerStates.Rest);
            return;
        }
        
        if(dist < rectTransform.sizeDelta.x/2 && dist > rectTransform.sizeDelta.x*0.05f)
        {
            CursorManager.main.SetPointer(PointerStates.Hover);
            CanGrabDisk = true;
        }
        else
        {
            CursorManager.main.SetPointer(PointerStates.Rest);
            CanGrabDisk = false;
        }
    }
}
