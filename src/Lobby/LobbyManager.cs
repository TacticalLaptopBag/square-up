using System.Collections.Generic;
using System.Linq;
using Godot;
using PurrNet.Cheetah;

namespace SquareUp.Lobby;

public partial class LobbyManager : SimulatedIdentity2D
{
    [Export] public float ReadyTimer = 3f;
    [Export] public PackedScene[] maps;
    
    public float ReadyStartTime;
    
    private Node2D MapParent => GetNode<Node2D>("Map");

    [Simulate]
    void SimulateCheckReady()
    {
        var lobbyStates = FindAll<PlayerLobbyState>().ToList();
        if (lobbyStates.Count != 2) return;
        
        var readyPlayers = lobbyStates.Count(pls => pls.LobbyReady);
        if (readyPlayers >= lobbyStates.Count)
        {
            if (ReadyStartTime == 0)
            {
                View(() => GD.Print("All players ready, start the timer!"));
                ReadyStartTime = Match.Time;
            } else if (Match.Time - ReadyStartTime >= ReadyTimer)
            {
                StartGame(lobbyStates);
            }
        }
        else
        {
            if (ReadyStartTime != 0)
            {
                View(() => GD.Print("Player unreadied, stop the timer!"));
            }
            ReadyStartTime = 0;
        }
    }

    private void StartGame(List<PlayerLobbyState> lobbyStates)
    {
        View(() => GD.Print("Start the games!"));
        ReadyStartTime = 0;
        foreach (var lobbyState in lobbyStates)
        {
            lobbyState.LobbyReady = false;
        }

        View(() => GetNode<Control>("LobbyUI").Visible = false);
        var chosenMapIdx = GD.RandRange(0, maps.Length - 1);
        var chosenMap = maps[chosenMapIdx];
        var map = chosenMap.Instantiate();
        MapParent.AddChild(map);
    }
}