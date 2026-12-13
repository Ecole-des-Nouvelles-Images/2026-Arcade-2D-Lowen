using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace Level
{
    public class LevelManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LevelInstantiator _instantiator;
        [SerializeField] private CameraAutoScroll _cameraAutoScroll;
        [SerializeField] private List<Transform> _playersRespawnPositions;
        
        [Header("Fade Animation")]
        [SerializeField] private List<Transform> _transitionsElement;

        [SerializeField] private Ease _inEase; 
        [SerializeField] private Ease _outEase; 
        [SerializeField] private Vector2 _transitionDirection;
        [SerializeField] private float  _transitionDistance;

        private Sequence _fadeSequence;
        
        public void FadeIn(float time)
        {
            if(_fadeSequence != null)  _fadeSequence.Kill();
            _fadeSequence = DOTween.Sequence();
            foreach (Transform trans in _transitionsElement)
            {
                trans.localPosition = _transitionDirection * _transitionDistance;
                _fadeSequence.Join(trans.DOLocalMove(Vector3.zero, time).SetEase(_inEase));
            }
        }
    
        public void FadeOut(float time)
        {
            if(_fadeSequence != null)  _fadeSequence.Kill();
            _fadeSequence = DOTween.Sequence();
            foreach (Transform trans in _transitionsElement)
            {
                trans.localPosition = Vector3.zero;
                _fadeSequence.Join(trans.DOLocalMove(_transitionDirection * _transitionDistance, time).SetEase(_outEase));
            }
        }
    
        public Vector3 GetSpawnPosition(int index)
        {
            return _playersRespawnPositions[index % _playersRespawnPositions.Count].position;
        }

        public void OnDrawGizmos()
        {
            Color color = Color.green;
            foreach (Transform transform in _playersRespawnPositions)
            {
                Gizmos.color = color;
                Gizmos.DrawSphere(transform.position, 0.5f);
                Color.RGBToHSV(color, out float h, out float s, out float v);
                h += 0.15f;
                color = Color.HSVToRGB(h, s, v);
            }
        }

        public void Reset()
        {
            _instantiator.Reset();
            _cameraAutoScroll.Reset();
        }

        public void StartLevel()
        {
            _cameraAutoScroll.enabled = true;
            _instantiator.enabled = true;
        }
        public void Stop()
        {
            _cameraAutoScroll.enabled = false;
            _instantiator.enabled = false;
        }
    }
}
