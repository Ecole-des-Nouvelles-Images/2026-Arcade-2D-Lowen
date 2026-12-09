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
        
        [SerializeField] private ParticleSystem _bubbleExplodeParticles;
        private float _bubbleLife;

        [SerializeField] private LayerMask _playerLayer;
        private Transform _playerTransform;
        private Collider2D _playerCollider;
        private bool _playerIsInBubbleCenter;
        
        [Range(0.1f,1)] private float knockbackForce; 
        
        private void Start()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _renderer = GetComponent<SpriteRenderer>();
            //doit dépendre de là ou le joueur la lancé 
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_bubbleLife < 0.5f) return;
            if (!other.gameObject.CompareTag("Player")) return;
            
            _seq = DOTween.Sequence();
            _playerTransform = other.transform;
                
            other.transform.SetParent(transform);
            other.gameObject.GetComponent<PlayerMovementController>().FreezePlayer(true);
            _seq.Append(other.transform.DOLocalMove(new Vector2(0,0), 0.5f).SetEase(Ease.OutElastic).OnComplete(()=> _playerIsInBubbleCenter = true));
        }

        private void Update()
        {
            _bubbleLife += Time.deltaTime;
            if (_bubbleLife >= 3 && _renderer.enabled)  
                DestroyBubble();
            if (_bubbleLife >= 5)
                Destroy(gameObject);

            if (!_renderer.enabled) return;
            
            _playerCollider = Physics2D.OverlapBox(new Vector2(transform.position.x, transform.position.y + 1.25f), new Vector2(3,1),180 , _playerLayer );
            if (_playerCollider)
            {
                _playerCollider.attachedRigidbody.AddForce(new Vector2(0, 10), ForceMode2D.Impulse);
                DestroyBubble(); 
            }

            if (_playerIsInBubbleCenter)
                _playerTransform.localPosition = new Vector2(0, 0);
        }

        private void DestroyBubble()
        {
            
            _renderer.enabled = false;
            _collider.enabled = false;
            _bubbleExplodeParticles.Play();
            
            if (!_playerTransform) return;
            _playerTransform.SetParent(null);
            
            var playerMovementController = _playerTransform.GetComponent<PlayerMovementController>();
            playerMovementController.FreezePlayer(false); 
            playerMovementController.Knockback(15, playerMovementController.MoveInput);
        }

        public void Launch(Vector2 moveInput, Vector2 playerVelocity)
        {
            var playerInputMove = GetComponent<PlayerMovementController>().MoveInput;
            playerVelocity = moveInput;
        }
    }
}