using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// Call <see cref="InitMat"/> in Awake unless you you don't have to use awake.<br/>
/// If you use MonoBehaviour.Awake(), InitMat() won't run unless you call it.
/// </summary>
public class MaterialScript : MonoBehaviour
{
    [SerializeField] internal Image MaterialObject;

    private Material RunTimeMat;
    
    /// <summary>
    /// Call <see cref="InitMat"/> in Awake
    /// </summary>
    internal void InitMat()
    {
        RunTimeMat = Instantiate(MaterialObject.material);
        MaterialObject.material = RunTimeMat;
    }

    void Awake()
    {
        InitMat();
    }
}
