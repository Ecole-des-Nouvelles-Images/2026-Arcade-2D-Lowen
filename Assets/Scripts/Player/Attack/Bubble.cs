using System;
using DG.Tweening;
using UnityEngine;

namespace Player.Attack
{
    public class Bubble : MonoBehaviour
    {
        private Rigidbody2D _rb;
        private Collider2D _collider;
        private SpriteRenderer _renderer;
        private Sequence _seq;
        
        [SerializeField] private ParticleSystem _destroyParticles;

        [SerializeField] private LayerMask _playerLayer;

        private bool _playerIsInBubbleCenter;
        
        private Transform _playerPos;
        
        private Collider2D _playerCollider;

        private float _bubbleLife;
        
        
        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _renderer = GetComponent<SpriteRenderer>();
            //doit dépendre de là ou le joueur la lancé 
            _rb.linearVelocityX = -1;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                _seq = DOTween.Sequence();
                _playerPos = other.transform;
                
                other.transform.SetParent(transform);
                other.gameObject.GetComponent<PlayerMovementController>().FreezePlayer(true);
                _seq.Append(other.transform.DOLocalMove(new Vector2(0,0), 0.5f).SetEase(Ease.OutElastic).OnComplete(()=> _playerIsInBubbleCenter = true));
            }
        }

        private void Update()
        {
            _bubbleLife += Time.deltaTime;

            if (_bubbleLife >= 3 && _renderer.enabled)  
                DestroyBubble();
            
            if (_renderer.enabled)
            {
                _playerCollider = Physics2D.OverlapBox(new Vector2(transform.position.x, transform.position.y + 1.25f), new Vector2(3,1),180 , _playerLayer );
                if (_playerCollider)
                {
                    var XSpeed = _playerCollider.GetComponent<Rigidbody2D>().linearVelocityX;
                    Debug.Log(XSpeed);
                    _playerCollider.GetComponent<PlayerMovementController>().Knockback(10, XSpeed > 0 ? new Vector2(XSpeed, Mathf.Abs(XSpeed *2)) : new Vector2(0, 1));

                    DestroyBubble();
                }
            
                if (_playerIsInBubbleCenter)
                    _playerPos.localPosition = new Vector2(0,0);
            }

        }

        private void DestroyBubble()
        {
            _destroyParticles.Play();
            if (_playerPos) _playerPos.GetComponent<PlayerMovementController>().FreezePlayer(false);
            if (_playerPos) _playerPos.GetComponent<PlayerMovementController>().Knockback(20, new Vector2(_playerPos.GetComponent<PlayerMovementController>().MoveInput.x, _playerPos.GetComponent<PlayerMovementController>().MoveInput.y));
            _renderer.enabled = false;
            _collider.enabled = false;
        }
    }
}
    