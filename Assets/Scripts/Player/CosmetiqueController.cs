using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

public class CosmetiqueController : MonoBehaviour
{
    [Header("Body References")]
    [SerializeField] private SpriteRenderer _headRenderer;
    [SerializeField] private SpriteRenderer _torsoRenderer;
    [SerializeField] private SpriteRenderer _leftArmRenderer;
    [SerializeField] private SpriteRenderer _rightArmRenderer;
    [SerializeField] private SpriteRenderer _leftLegRenderer;
    [SerializeField] private SpriteRenderer _rightLegRenderer;


    [Header("Debug")] 
    [SerializeField] private PlayerSkin _testSkin;
    
    
    public void SetPlayerSkin(PlayerSkin skin)
    {
        _headRenderer.sprite = skin.head;
        _torsoRenderer.sprite = skin.torso;
        _leftArmRenderer.sprite = skin.leftArm;
        _rightArmRenderer.sprite = skin.rightArm;
        _leftLegRenderer.sprite = skin.leftLeg;
        _rightLegRenderer.sprite = skin.rightLeg;
    }

    public void SetPlayerPreset(CosmetiquePreset preset)
    {
        if(preset.playerSkin) SetPlayerSkin(preset.playerSkin);
    }
    
    [Button]
    public void PutOnTestSkin()
    {
        SetPlayerSkin(_testSkin);
    }
}