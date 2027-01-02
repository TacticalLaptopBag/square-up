using Godot;
using PurrNet.Cheetah;

namespace SquareUp.UI;

public partial class RoomCode : Label
{
	public override void _Process(double delta)
	{
		Text = Session.Room;
	}
}
