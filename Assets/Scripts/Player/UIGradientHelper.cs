using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIGradientHelper : MonoBehaviour
{
    [SerializeField] private Image _targetImage;

    private Material _materialInstance;
    public void Awake()
    {
        _materialInstance = new Material(_targetImage.material);
        _targetImage.material = _materialInstance;
    }

    public void SetMaterialColor(Color high, Color mid , Color low)
    {
        _materialInstance.SetColor("_LowColor", low);
        _materialInstance.SetColor("_MidColor", mid);
        _materialInstance.SetColor("_HighColor", high);
    }

    public void SetMaterialColor(PlayerSkin skin)
    {
        SetMaterialColor(skin.highColor, skin.midColor, skin.lowColor);
    }

    [Header("Debug")] 
    
    [SerializeField] private PlayerSkin _testSkin;
    [NaughtyAttributes.Button]
    public void TestSet()
    {
        SetMaterialColor(_testSkin);
    }
}
