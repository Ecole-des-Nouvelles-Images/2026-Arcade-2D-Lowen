using UnityEngine;

[CreateAssetMenu(menuName = "Create PlayerSkin", fileName = "PlayerSkin", order = 0)]
public class PlayerSkin : ScriptableObject
{
    public Sprite head;
    public Sprite leftLeg;
    public Sprite rightLeg;
    public Sprite leftArm;
    public Sprite rightArm;
    public Sprite torso;
}