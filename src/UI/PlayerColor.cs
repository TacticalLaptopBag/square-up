using PurrNet.Cheetah;
using SquareUp.Lobby;

namespace SquareUp.UI;
using Godot;

public partial class PlayerColor : Control
{
    [Export] public TextureRect PlayerPreview;
    private PlayerLobbyState _lobbyState;

    public override void _Process(double delta)
    {
        if (_lobbyState == null)
        {
            if (!Match.TryGetLocalPlayer(out _lobbyState)) return;
        }
        
        PlayerPreview.Modulate = _lobbyState.Color;
    }

    private void OnPreviousPressed()
    {
        if (_lobbyState == null) return;
        
        var nextIndex = _lobbyState.ColorIndex - 1;
        if (nextIndex < 0)
        {
            nextIndex = _lobbyState.ColorPalette.Length - 1;
        }
        _lobbyState.SetColor(nextIndex);
    }

    private void OnNextPressed()
    {
        if (_lobbyState == null) return;
        
        var nextIndex = (_lobbyState.ColorIndex + 1) % _lobbyState.ColorPalette.Length;
        _lobbyState.SetColor(nextIndex);
    }
}
