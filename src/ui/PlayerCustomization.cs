using PurrNet.Cheetah;

namespace SquareUp;

using Godot;

public partial class PlayerCustomization : SimulatedIdentity2D
{
	[Export] public bool IsOpponent;
	[Export] public Color[] Colors;
	[Export] public Label PlayerLabel;
	[Export] public TextureRect Preview;
	[Export] public BaseButton[] Buttons;
	[Export] public Button ReadyButton;

	private int _currentColor;
	private bool _isReady;

	private void UpdateUI()
	{
		PlayerLabel.Text = IsOpponent ? "Your Opponent" : "You";

		Preview.FlipH = IsOpponent;
		Preview.Modulate = Colors[_currentColor];

		foreach (var button in Buttons)
		{
			button.Disabled = IsOpponent;
		}

		ReadyButton.ButtonPressed = _isReady;

		if (!IsOpponent)
		{
			var saved = new ConfigFile();
			if (saved.Load("user://saved.cfg") == Error.Ok)
			{
				saved.SetValue("player", "color", Colors[_currentColor]);
				saved.Save("user://saved.cfg");
			}
		}
	}

	private void OnPreviousColorPressed()
	{
		var newCurrentColor = _currentColor - 1;
		if (newCurrentColor < 0)
		{
			newCurrentColor = Colors.Length - 1;
		}
		SetColor(newCurrentColor);
		UpdateUI();
	}

	private void OnNextColorPressed()
	{
		SetColor((_currentColor + 1) % Colors.Length);
	}

	private void OnReadyToggled(bool toggledOn)
	{
		SetReady(toggledOn);
	}

	[Command, WithOwnership]
	public void SetColor(int colorIdx)
	{
		_currentColor = colorIdx;
		View(() => UpdateUI());
	}

	[Command, WithOwnership]
	public void SetReady(bool ready)
	{
		_isReady = ready;
		View(() => UpdateUI());
	}
}
