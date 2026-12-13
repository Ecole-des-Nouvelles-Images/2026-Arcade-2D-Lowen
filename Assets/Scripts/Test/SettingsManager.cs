using DG.Tweening;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private Transform _backButton;

    private Sequence _seq;
    
    [SerializeField] private RectTransform _graphicsRect;
    [SerializeField] private RectTransform _audioRect;
    [SerializeField] private RectTransform _controlRect;

    private bool _playingAnimation;

    public void Graphics()
    {

        _seq.Kill();
        _seq = DOTween.Sequence();
        


        _seq.Append(_audioRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
        _seq.Append(_controlRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
        
        _playingAnimation = true;
        
        _seq.Append(_graphicsRect.DOScaleX(1, 0.25f).SetEase(Ease.OutElastic).OnComplete(()=> _playingAnimation = false));
        

    }

    public void Audio()
    {
        _seq.Kill();
  
        _seq = DOTween.Sequence();
        


        _seq.Append(_graphicsRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));
        _seq.Append(_controlRect.DOScaleX(0, 0.1f).SetEase(Ease.OutCirc));   
        
        _playingAnimation = true;
        
        _seq.Append(_audioRect.DOScaleX(1, 0.25f).SetEase(Ease.OutElastic).OnComplete(()=> _playingAnimation = false));
    }

    public void Control()
    {
            
        _seq = DOTween.Sequence();

        _seq.Append(_controlRect.DOPunchRotation(new Vector3(0, 0, 90), 0.5f, 1000));
        // _seq = DOTween.Sequence();
        // _seq.Append(_graphicsRect.DOScaleX(0, 0.25f).SetEase(Ease.OutCirc));
        // _seq.Join(_audioRect.DOScaleX(0, 0.25f).SetEase(Ease.OutCirc));
        //
        // _seq.Append(_controlRect.DOScaleX(1, 0.5f).SetEase(Ease.OutElastic));
        //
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
