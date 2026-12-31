namespace SquareUp;

using Godot;
using System.Collections.Generic;
using PurrNet.Cheetah;

public partial class Player : SimulatedIdentity2D
{
	public Color PlayerColor;

	[Local] public static readonly Dictionary<PlayerID, Player> Players = new();

	public override void _Ready()
	{
		var saved = new ConfigFile();
		if (saved.Load("user://saved.cfg") == Error.Ok)
		{
			var color = saved.GetValue("player", "color", Colors.White).AsColor();
			SetColor(color);
		}
	}

	[On<Events.Spawned>]
	void Begin()
	{
		View(() => Players.Add(OwnerId, this));
	}

	[On<Events.Destroyed>]
	void End()
	{
		View(() => Players.Remove(OwnerId));
	}

	[Command, WithOwnership]
	public void SetColor(Color color)
	{
		PlayerColor = color;
	}
}
