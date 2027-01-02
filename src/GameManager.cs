using Godot;
using PurrNet.Cheetah;
using SquareUp.Lobby;

namespace SquareUp;

public struct GameStartedEvent : IEvent
{
    
}

public partial class GameManager : SimulatedIdentity2D
{
    [Export] public float StartTime = 2f;
    [Export] public PackedScene PlayerScene;
    public bool HasGameStarted;

    private float _startTimer;
    
    [Signal]
    public delegate void GameStartedEventHandler();
    [Signal]
    public delegate void PlayerDiedEventHandler(PlayerLobbyState player);

    [On<Events.Spawned>]
    void SpawnPlayers()
    {
        var spawns = new[]
        {
            GetNode<Node2D>("LeftPlayerSpawn"),
            GetNode<Node2D>("RightPlayerSpawn"),
        };
        var nextSpawnPoint = 0;
        foreach (var player in Match.AllPlayers<PlayerLobbyState>())
        {
            var spawnPoint = spawns[nextSpawnPoint];
            var character = PlayerScene.Instantiate<PlayerController>();
            AddChild(character);
            
            character.GlobalPosition = spawnPoint.GlobalPosition;
            character.Enabled = false;
            if (nextSpawnPoint == 1)
            {
                character.InputDirection = -1;
            }

            character.GiveOwnership(player.OwnerId);
            
            nextSpawnPoint = (nextSpawnPoint + 1) % spawns.Length;
        }
    }
    
    [On<Events.Spawned>]
    void BeginStartTimer()
    {
        // Start the start timer
        _startTimer = StartTime;
    }

    [On<PlayerDiedEvent>, Local]
    void OnPlayerDied(PlayerDiedEvent e)
    {
        if (Match.TryGetPlayer(e.PlayerId, out PlayerLobbyState player))
        {
            EmitSignalPlayerDied(player);
        }
    }

    [Simulate]
    void SimulateStartTimer()
    {
        if (_startTimer <= 0) return;
        _startTimer -= Match.DeltaTime;

        if (_startTimer <= 0)
        {
            Match.Send(new GameStartedEvent());
            View(() => EmitSignalGameStarted());
            HasGameStarted = true;
        }
    }
}
