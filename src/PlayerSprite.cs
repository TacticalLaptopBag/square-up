using Godot;
using PurrNet.Cheetah;
using SquareUp.Lobby;

namespace SquareUp;

public partial class PlayerSprite : AnimatedSprite2D
{
	public override void _Process(double delta)
	{
		if (Match.TryGetPlayer(GetParent<PlayerController>().OwnerId, out PlayerLobbyState player))
		{
			Modulate = player.Color;
		}
	}
}
