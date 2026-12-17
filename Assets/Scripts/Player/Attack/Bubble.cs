using System;
using DG.Tweening;
using UnityEngine;

namespace Player.Attack
{
    public class Bubble : ProjectileLogic
    {
        private Rigidbody2D _rb;
        private Collider2D _collider;
        private SpriteRenderer _renderer;
        private Sequence _seq;
        
        [SerializeField] private ParticleSystem _bubbleExplodeParticles;
        private float _bubbleLife;

        [SerializeField] private LayerMask _playerLayer;
        private PlayerMovementController _trappedPlayer;
        private Collider2D _playerCollider;
        private bool _playerIsInBubbleCenter;
        private bool _catchPlayer;
        
        [Range(0.1f,1)] private float knockbackForce; 
        
        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        public override void Launch(PlayerMovementController player)
        {
            _rb.linearVelocity = player.MoveInput.magnitude == 0 ? 
                new Vector2(player.xMoveInputMemory,0)
                : player.MoveInput;
            
            if(player.MoveInput.magnitude != 0)
                transform.position = new Vector2(transform.position.x, transform.position.y) +
                                     new Vector2(player.MoveInput.x * 2.5f,
                                         player.MoveInput.y * 3) * 2;
            
            else
                transform.position = new Vector2(transform.position.x, transform.position.y) 
                                     + new Vector2(player.xMoveInputMemory * 2.5f, 0) * 2;
            
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (_catchPlayer|| !other.gameObject.CompareTag("Player") || _bubbleLife < 0.5f ) return;
            
            _catchPlayer = true;
            _seq = DOTween.Sequence();
            _trappedPlayer = other.GetComponent<PlayerMovementController>();
                
            other.transform.SetParent(transform);
            _trappedPlayer.FreezePlayer(true);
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
            
            //launch
            _playerCollider = Physics2D.OverlapBox(new Vector2(transform.position.x, transform.position.y + 1.25f), new Vector2(3,1),180 , _playerLayer);
            if (_playerCollider)
            {
                _playerCollider.attachedRigidbody.AddForce(new Vector2(0, 10), ForceMode2D.Impulse);
                DestroyBubble(); 
            }

            if (_playerIsInBubbleCenter)
                _trappedPlayer.transform.localPosition = new Vector2(0, 0);
        }

        private void DestroyBubble()
        {
            
            _renderer.enabled = false;
            _collider.enabled = false;
            _bubbleExplodeParticles.Play();
            
            if (!_trappedPlayer) return;
            _trappedPlayer.transform.SetParent(null);
            _trappedPlayer.FreezePlayer(false); 
            _trappedPlayer.Knockback(15, _trappedPlayer.MoveInput);
        }
    }
}