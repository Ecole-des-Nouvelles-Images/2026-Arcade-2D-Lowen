using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIPlayerMenu : MonoBehaviour
{
    [SerializeField] private Dictionary<PlayerSkin,Sprite> _spritesPerSkin;
    [SerializeField] private Image _image;
    [SerializeField] private RawImage _selectionPreview;
    
    public RawImage SelectionPreview => _selectionPreview;

    public void SetCosmetiquePreset(CosmetiquePreset cosmetiquePreset)
    {
        if (_spritesPerSkin.TryGetValue(cosmetiquePreset.playerSkin, out Sprite sprite))
        {
            _image.sprite = sprite;
        }
        else
        {
            _image.sprite = null;
            _image.color = Color.magenta;
        }
    }
}
