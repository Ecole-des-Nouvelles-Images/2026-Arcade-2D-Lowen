using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class truccc : MonoBehaviour
{
    private Sequence _seq;
    private RectTransform _rect;

    private void Start()
    {
        _rect = GetComponent<RectTransform>();
    }

    private void OnClick(InputValue value)
    {
        _seq = DOTween.Sequence();
        _seq.Join(_rect.DOAnchorMin(new Vector2(_rect.anchorMin.x, 0),1));
        _seq.Join(_rect.DOAnchorMax(new Vector2(0.4f, 1f), 1));

        foreach (var button in transform.GetComponentsInChildren<Button>())
        {
            button.GetComponent<Trucmaisle2>().StartAnimation();
        }
    }
    
}
