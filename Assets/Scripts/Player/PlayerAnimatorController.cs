using System;
using NaughtyAttributes;
using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    [Header("Refferences")]
    [SerializeField] private Animator _animator;
    [SerializeField] private PlayerController _playerController;
    [Header("Parameters")]
    [SerializeField,AnimatorParam("_animator")] private string _idle;
    [SerializeField,AnimatorParam("_animator")] private string _run;
    [SerializeField,AnimatorParam("_animator")] private string _airborn;
    [SerializeField,AnimatorParam("_animator")] private string _airRise;
    [SerializeField,AnimatorParam("_animator")] private string _airFalling;
    [SerializeField,AnimatorParam("_animator")] private string _attack;
    [SerializeField,AnimatorParam("_animator")] private string _hai;
    [SerializeField,AnimatorParam("_animator")] private string _dash;
    [Header("Settings")]
    [SerializeField] private float _verticalVelocityThreshold;


    private void FixedUpdate()
    {
        
        
        /*_animator.SetBool(_airborn,false);
        _animator.SetBool(_airRise,false);
        _animator.SetBool(_airFalling,false);
        _animator.SetBool(_attack,false);
        _animator.SetBool(_hai,false);*/
        
        
        
        
        
        
        if (!_playerController.isAlive) return;
        switch (_playerController.PlayerMovementController.playerState)
        {
            case PlayerState.Base:
                if (_playerController.PlayerMovementController.isGrounded)
                {
                    if (_playerController.PlayerMovementController.MoveInput.x != 0)
                    {
                        SetAnimator(_run);
                    }
                    else
                    {
                        SetAnimator(_idle);
                    }
                }
                else
                {
                    float verticalVelocity = _playerController.PlayerMovementController.RB.linearVelocityY;
                    if (verticalVelocity > _verticalVelocityThreshold)
                    {
                        SetAnimator(_airRise);
                    }
                    else if (verticalVelocity < -_verticalVelocityThreshold)
                    {
                        SetAnimator(_airFalling);
                    }
                    else
                    {
                        SetAnimator(_airborn);
                    }
                }
                break;
            case PlayerState.Attacking:
                SetAnimator(_attack);
                break;
            case PlayerState.Dashing:
                SetAnimator(_dash);
                break;
        }
    }

    private void SetAnimator(string param)
    {
        _animator.SetBool(_idle, _idle == param);
        _animator.SetBool(_run, _run == param);
        _animator.SetBool(_airborn, _airborn == param);
        _animator.SetBool(_airRise, _airRise == param);
        _animator.SetBool(_airFalling, _airFalling == param);
        _animator.SetBool(_attack, _attack == param);
        _animator.SetBool(_hai, _hai == param);
        _animator.SetBool(_dash, _dash == param);
    }
}
