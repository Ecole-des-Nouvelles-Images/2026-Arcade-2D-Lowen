using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Level;
using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

public class GameManger : MonoBehaviourSingleton<GameManger>
{
    [Header("Player Color Setting")]
    [SerializeField] private Color _baseColor;
    [SerializeField] private float _hueOffsetPerPlayer;
    [SerializeField] private PlayerController _playerPrefab;
    [SerializeField] private List<PlayerSkin> _playerSkins;

    [Header("Level Fading")] 
    [SerializeField] private float _animationTime;    
    
    [Header("References")]
    [SerializeField] private LevelManager _activeLevel;
    [SerializeField] private CinemachineCamera _baseCamera;
    [SerializeField] private bool _changeLevelOnGameEnd;
    [SerializeField] private bool _autoRestart;
    
    [SerializeField] private List<LevelManager> _levels; 
    [SerializeField] private List<UIPlayerHealth> _playerHealthsUI;
    [Header("Player Memory")]
    [SerializeField, ReadOnly] private List<PlayerController> _players = new(); // Players that are playing the game
    [SerializeField, ReadOnly]
    private Dictionary<PlayerController, bool> _playerStatus = new(); // Show the status of the player : true = alive / false = dead
    [SerializeField, ReadOnly]
    private List<PlayerController> _queuedPlayer = new(); // Players that want to join the game
    [SerializeField, ReadOnly]
    private List<PlayerController> _afkPlayers = new(); // Players that haven't played an input or had there device deconected.
    [SerializeField, ReadOnly]
    private List<PlayerController> _disabledPlayers = new(); // Players that got kicked for AFK or Device deconection.
    [SerializeField, ReadOnly]
    private Dictionary<PlayerInput, PlayerController> _playerInputControllerLink = new();// Link the player input to the controller
    
    private Dictionary<PlayerController,UIPlayerHealth> _playerLinkUIPlayerHealths= new ();
    
    [SerializeField, ReadOnly] private int _activePlayerCount;

    [SerializeField] private WindowResize _windowResize;
    
    public bool isGameRunning = false;

    private void Awake()
    {
        PlayerDeviceStorage.OnPlayerConnected.AddListener(player => RegisterPlayer(player));

    }

    private void Start()
    {
        CheckForStaticPlayers();
    }

    public void CheckForStaticPlayers()
    {
        foreach(KeyValuePair<GameObject,StaticPlayer> valuePair in StaticPlayer.Players)
        {
            StaticPlayer staticPlayer = valuePair.Value;
            
            RegisterPlayer(staticPlayer.PlayerInput,staticPlayer.PlayerController);
            Destroy(staticPlayer);
        }
    }

    public bool IsSkinIndexUsed(PlayerSkin skin)
    {
        foreach (PlayerController player in _playerStatus.Keys.ToList())
        {
            if (skin == player.CosmetiqueController.CurrentPlayerSkin) return true;
        }

        return false;
    }

    public void RegisterPlayer(PlayerInput player,PlayerController playerController = null)
    {
        if (_playerInputControllerLink.ContainsKey(player)) return;
        PlayerController pc = playerController;
        if(!playerController)
        {
            pc = player.GetComponent<PlayerController>();
        }
        _playerInputControllerLink.Add(player, pc);
        _playerStatus.Add(pc, false);
        pc.onPlayerDeath.AddListener(PlayerDeath);

        int skinIndex = Random.Range(0, _playerSkins.Count-1);
        if(!pc.CosmetiqueController.CurrentPlayerSkin)
        {
            while (IsSkinIndexUsed(_playerSkins[skinIndex]))
            {
                skinIndex++;
                if (skinIndex < 0) skinIndex = _playerSkins.Count - 1;
                if (skinIndex > _playerSkins.Count - 1)
                {
                    Debug.LogWarning("Not enough Skin");
                }
            }
            pc.CosmetiqueController.SetPlayerSkin(_playerSkins[skinIndex]);
        }
        
        foreach (UIPlayerHealth uiPlayerHealth in _playerHealthsUI)
        {
            if (!uiPlayerHealth.IsLinked)
            {
                uiPlayerHealth.Link(pc.PlayerHealthController);
                //uiPlayerHealth.SetColor(color);
                break;
            }
        }
        
        if (isGameRunning)
        {
            _queuedPlayer.Add(pc);
        }
        else
        {
            _players.Add(pc);
            if (_players.Count >= 2)
            {
                DOTween.Sequence().AppendInterval(0.5f).OnComplete(() =>
                {
                    GlobalReset();
                    LevelStart();
                });
            }
            else if(_players.Count > 0)
            {
                Debug.Log($"{_players.Count} / 2 players to start the game");
                // prompt for other players to join
            }
        }
    }
    public void LevelStart()
    {
        foreach (PlayerController player in _queuedPlayer)
        {
            _players.Add(player);
            player.ResetPlayer();
            _playerStatus[player] = true;
        }
        foreach (PlayerController player in _players)
        {
            player.FreezePlayer(false);
            _playerStatus[player] = true;
        }
        
        _queuedPlayer.Clear();
        _activePlayerCount = _players.Count;
        
        isGameRunning = true;
        for (int i  = 0; i < _players.Count; i++)
        {
            _players[i].RespawnPlayer(_activeLevel.GetSpawnPosition(i));
        }
        _activeLevel.StartLevel();
        _baseCamera.Priority.Value = 0;
        _windowResize.LevelStart(true);
    }
    private Sequence endGameSequence;
    public void GameEnd()
    {
        _windowResize.LevelEnd(false);
        
        if (!isGameRunning) return;
        Debug.Log("Game End");
        
        foreach (PlayerController player in _players)
        {
            player.FreezePlayer(true);
        }
        
        isGameRunning = false;

        if(endGameSequence != null) endGameSequence.Kill();
        endGameSequence = DOTween.Sequence();
        
        _activeLevel.FadeOut(_animationTime/2f);
        endGameSequence.AppendInterval(_animationTime / 2f);
        endGameSequence.AppendCallback(GlobalReset);
        
        if(_autoRestart && _players.Count >= 2)
        {
            endGameSequence.AppendCallback(() =>
            {
                if (_changeLevelOnGameEnd) SwitchLevel();
                _activeLevel.FadeIn(_animationTime/2f);
            });

            endGameSequence.AppendInterval(_animationTime/2f).OnComplete(LevelStart);
        }
        
    }

    public void GlobalReset()
    {
        _activeLevel.Stop();
        _baseCamera.Priority.Value = 2;
        _activeLevel.Reset();
        foreach (PlayerController player in _players)
        {
            player.ResetPlayer();
            _playerStatus[player] = true;
        }

        foreach (UIPlayerHealth playerHealth in _playerHealthsUI)
        {
            playerHealth.UpdateHealth();
        }
        _activePlayerCount = _players.Count;
    }
    
    public void SwitchLevel()
    {
        throw new NotImplementedException();
    }

    private void PlayerDeath(PlayerController player)
    {
        if (!_players.Contains(player)) return;
        if(_playerStatus[player])
        {
            _activePlayerCount--;
            _playerStatus[player] = false;
        }
        if (_activePlayerCount == 1)
        {
            PlayerController winner = null;
            foreach(PlayerController p in _players)
            {
                if (_playerStatus[p])
                {
                    winner = p;
                    break;
                }
            }
            if (winner)
            {
                Debug.Log($"The winner is {winner.gameObject.name}");
                GameEnd();
            }
        }
    }
    
    //j'ai pas de manette lowen j'ai ajouté pour ça 
    [Button]
    public void AddPlayer()
    {
        var addedplayer = Instantiate(_playerPrefab);
        _players.Add(addedplayer); 
        LevelStart();
    }
}