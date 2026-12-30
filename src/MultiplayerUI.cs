using Godot;
using PurrNet.Cheetah;

public partial class MultiplayerUI : Control
{
    [Export] public Label RoomLabel;
    [Export] public LineEdit RoomCode;


    public override void _Ready()
    {
        Session.RoomChanged += OnRoomChanged;
        Session.Disconnected += OnDisconnected;
    }

    void OnRoomChanged(string room)
    {
        if (room != "")
        {
            RoomLabel.Text = $"Room: {room}";
        }
    }

    void OnDisconnected(DisconnectReason reason, string message)
    {
        GD.Print($"Disconnected: {reason}: {message}");
        RoomLabel.Text = message;
    }

    private void OnHostButtonPressed()
    {
        GD.Print("Hosting...");
        Session.Open();
    }

    private void OnJoinButtonPressed()
    {
        GD.Print($"Joining room {RoomCode.Text}...");
        Session.Join(RoomCode.Text.StripEdges());
    }
    
    private void OnLeaveButtonPressed()
    {
        GD.Print("Leaving...");
        Session.Leave();
    }
}
