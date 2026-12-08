using DG.Tweening;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private Transform _backButton;

    private Sequence _seq;
    
    private void SettingsStart()
    {
        _seq = DOTween.Sequence();
        _backButton.gameObject.SetActive(true);
    }

    public void SettingsEnd()
    {
        _seq.Join(transform.DOScale(0f,0.5f).SetEase(Ease.OutCirc));
    }

    public void Fullscreen()
    {
       Screen.fullScreen = !Screen.fullScreen;
    }

    public void Leave()
    {
        Application.Quit();
    }
}
