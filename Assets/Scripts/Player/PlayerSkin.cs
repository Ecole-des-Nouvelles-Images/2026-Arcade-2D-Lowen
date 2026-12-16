using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(menuName = "Create PlayerSkin", fileName = "PlayerSkin", order = 0)]
public class PlayerSkin : ScriptableObject
{
    [ShowAssetPreview(64, 64)]
    public Sprite head;
    [ShowAssetPreview(64, 64)]
    public Sprite leftLeg;
    [ShowAssetPreview(64, 64)]
    public Sprite rightLeg;
    [ShowAssetPreview(64, 64)]
    public Sprite leftArm;
    [ShowAssetPreview(64, 64)]
    public Sprite rightArm;
    [ShowAssetPreview(64, 64)]
    public Sprite torso;
    
    public Color highColor = Color.white;
    public Color midColor = Color.white;
    public Color lowColor = Color.white;
}