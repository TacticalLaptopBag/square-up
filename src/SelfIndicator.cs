using Godot;
using PurrNet.Cheetah;
using SquareUp.Lobby;

namespace SquareUp;

public partial class SelfIndicator : Node2D
{
    private GameManager _gameMan;
    private PlayerController _player;
    private PlayerID _localPlayerId;
    
    public override void _Ready()
    {
        _gameMan = GetTree().GetFirstNodeInGroup("map") as GameManager;
        _player = GetParent<PlayerController>();
        if(Match.TryGetLocalPlayer<PlayerLobbyState>(out var player))
        {
            _localPlayerId = player.OwnerId;
        }
    }

    public override void _Process(double delta)
    {
        Visible = _player.OwnerId == _localPlayerId && !_gameMan.HasGameStarted;
    }
}