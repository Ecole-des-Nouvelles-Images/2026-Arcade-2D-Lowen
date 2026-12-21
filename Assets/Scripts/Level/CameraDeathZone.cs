using System;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(BoxCollider2D))]
public class CameraDeathZone : MonoBehaviour
{
    [SerializeField,Tag] private string _playerTag = "Player";
    [SerializeField] private Vector2 _maxMargin;
    [SerializeField] private Vector2 _minMargin;
    [SerializeField,Required] private Camera _camera;
    private BoxCollider2D _collider;

    [SerializeField] private RectTransform _windowSize;
    [SerializeField] private Vector2 _referenceResolution;
    
    private void Start()
    {
        _collider = GetComponent<BoxCollider2D>();
        UpdateColliderSize();
    }

    public void Update()
    {
        UpdateColliderSize();
    }

    [Button]
    private void UpdateColliderSize()
    {
        float normalizedAspectRatio = _windowSize.sizeDelta.x / _windowSize.sizeDelta.y;
        float targetHeight = _camera.orthographicSize * 2 * (_windowSize.sizeDelta.y / _referenceResolution.y);
        float targetWidth = targetHeight * normalizedAspectRatio;
        Vector2 size = new Vector2(targetWidth - (_maxMargin.x + _minMargin.x), targetHeight - (_maxMargin.y + _minMargin.y));
        Vector2 offSet = new Vector2(_maxMargin.x * -1 / 2 + _minMargin.x / 2 , _maxMargin.y * -1 / 2 + _minMargin.y / 2 );
        _collider.size = size;
        _collider.offset = offSet;
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(_playerTag)) return;
        
        if (other.TryGetComponent<PlayerHealthController>(out var player))
            player.KillPlayer();
    }
}
