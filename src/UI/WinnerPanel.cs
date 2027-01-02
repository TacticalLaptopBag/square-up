using Godot;
using PurrNet.Cheetah;
using SquareUp.Lobby;

namespace SquareUp.UI;

public partial class WinnerPanel : PanelContainer
{
	[Export] public bool ShowOnWin;
	
	public override void _Ready()
	{
		var gameMan = GetTree().GetFirstNodeInGroup("map") as GameManager;
		gameMan.PlayerDied += OnPlayerDied;
	}

	private void OnPlayerDied(PlayerLobbyState deadPlayer)
	{
		if (Match.TryGetLocalPlayer(out PlayerLobbyState localPlayer))
		{
			if (ShowOnWin)
			{
				Visible = deadPlayer.OwnerId != localPlayer.OwnerId;
			}
			else
			{
				Visible = deadPlayer.OwnerId == localPlayer.OwnerId;
			}
		}
	}
}
