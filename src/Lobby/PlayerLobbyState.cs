using Godot;
using PurrNet.Cheetah;

namespace SquareUp.Lobby;

public partial class PlayerLobbyState : SimulatedIdentity2D
{
    [Export] public Color[] ColorPalette;
    public int ColorIndex;
    public bool LobbyReady;
    
    public Color Color => ColorPalette[ColorIndex];
    
    public override void _Ready()
    {
        GD.Print("Player connected");
    }

    [On<Events.Spawned>, Local, WithOwnership]
    void SendSavedColor()
    {
        SetColor(PlayerConf.ColorIndex);
    }

    [Command, WithOwnership]
    public void SetColor(int colorIndex)
    {
        if (colorIndex < 0) return;
        if(colorIndex >= ColorPalette.Length) return;
        ColorIndex = colorIndex;
        View(() => PlayerConf.ColorIndex = colorIndex);
    }

    [Command, WithOwnership]
    public void SetReady(bool ready)
    {
        LobbyReady = ready;
    }
}