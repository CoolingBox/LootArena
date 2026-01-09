using Godot;
using TinyFramework;

public partial class MainPanel:BasePanel
{
	public override void OnShow()
	{
		base.OnShow();
		_TAdventureButton.Pressed += OnAdventureButtonPressed;
		_TArenaButton.Pressed += OnArenaButtonPressed;
		_TaskButton.Pressed += OnTaskButtonPressed;
		_TeamButton.Pressed += OnTeamButtonPressed;
		_TavernButton.Pressed += OnTavernButtonPressed;
		
	}

	private void OnAdventureButtonPressed()
	{
		ShowPanel<SelectMapPanel>();
	}

	private void OnTavernButtonPressed()
	{
		
	}

	private void OnTeamButtonPressed()
	{
		
	}

	private void OnTaskButtonPressed()
	{
		
	}

	private void OnArenaButtonPressed()
	{
		
	}
	

	public override void OnHide()
	{
		base.OnHide();
		_TAdventureButton.Pressed -= OnAdventureButtonPressed;
		_TArenaButton.Pressed -= OnArenaButtonPressed;
		_TaskButton.Pressed -= OnTaskButtonPressed;
		_TeamButton.Pressed -= OnTeamButtonPressed;
		_TavernButton.Pressed -= OnTavernButtonPressed;
	}
}