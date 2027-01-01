using PurrNet.Cheetah;

namespace SquareUp.UI;

using Godot;
using Lobby;

public partial class Countdown : Label
{
	private LobbyManager _lobbyMan;

	public override void _Ready()
	{
		_lobbyMan = GetTree().GetFirstNodeInGroup("lobby") as LobbyManager;
	}

	public override void _Process(double delta)
	{
		Visible = _lobbyMan.ReadyStartTime > 0;
		
		var endTime = _lobbyMan.ReadyStartTime + _lobbyMan.ReadyTimer;
		var remainingTime = endTime - Match.Time;
		Text = Mathf.CeilToInt(remainingTime).ToString();
	}
}
