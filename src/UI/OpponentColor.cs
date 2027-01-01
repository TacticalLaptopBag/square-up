using System.Linq;
using PurrNet.Cheetah;

namespace SquareUp.UI;

using Godot;
using Lobby;

public partial class OpponentColor : TextureRect
{
    private PlayerLobbyState _lobbyState;

    public override void _Process(double delta)
    {
        var opponent = Match.FindAll<PlayerLobbyState>().FirstOrDefault(pls => !pls.IsOwner, null);
        Modulate = opponent?.Color ?? Colors.Black;
    }
}