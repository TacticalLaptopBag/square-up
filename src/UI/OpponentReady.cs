using System.Linq;
using Godot;
using PurrNet.Cheetah;
using SquareUp.Lobby;

namespace SquareUp.UI;

public partial class OpponentReady : Button
{
    private PlayerLobbyState _lobbyState;
    
    public override void _Ready()
    {
        ToggleMode = true;
        MouseFilter = MouseFilterEnum.Ignore;
    }

    public override void _Process(double delta)
    {
        var opponent = Match.FindAll<PlayerLobbyState>().FirstOrDefault(pls => !pls.IsOwner, null);
        SetPressedNoSignal(opponent?.LobbyReady ?? false);
    }
}