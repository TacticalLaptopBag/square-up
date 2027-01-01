using PurrNet.Cheetah;
using SquareUp.Lobby;

namespace SquareUp.UI;

using Godot;

public partial class ReadyButton : Button
{
	private PlayerLobbyState _lobbyState;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Toggled += OnToggled;
	}

	private void OnToggled(bool toggledOn)
	{
		if (_lobbyState == null)
		{
			Match.TryGetLocalPlayer(out _lobbyState);
			if (_lobbyState == null) return;
		}
		_lobbyState.SetReady(toggledOn);
	}
}
