using Godot;
using TinyFramework;

public partial class StartPanel:BasePanel
{
	public override void OnShow()
	{
		base.OnShow();
		_TStartButton.Pressed += OnStartButtonPressed;
		_TSettingButton.Pressed += OnSettingButtonPressed;
		_TExitButton.Pressed += OnExitButtonPressed;
		
		//AudioManager.PlayBGM("healing01.mp3");
	}

	private void OnExitButtonPressed()
	{
		GameObject.GetTree().Quit();
	}

	private void OnSettingButtonPressed()
	{
		UIManager.ShowPanel<SettingPanel>();
	}

	private void OnStartButtonPressed()
	{
		UIManager.ShowPanel<MainPanel>();
	}

	public override void OnHide()
	{
		base.OnHide();
		_TStartButton.Pressed -= OnStartButtonPressed;
		_TSettingButton.Pressed -= OnSettingButtonPressed;
		_TExitButton.Pressed -= OnExitButtonPressed;
		
	}

}
