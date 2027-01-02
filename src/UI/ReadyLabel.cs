using Godot;

namespace SquareUp.UI;

public partial class ReadyLabel : Label
{
	private GameManager _gameMan;

	public override void _Ready()
	{
		_gameMan = GetTree().GetFirstNodeInGroup("map") as GameManager;
		_gameMan!.GameStarted += OnGameStarted;
	}

	private void OnGameStarted()
	{
		Text = "FIGHT!!!";
		GetTree().CreateTimer(_gameMan.StartTime).Timeout += () =>
		{
			Visible = false;
		};
	}
}
