using Godot;
using TinyFramework;

public partial class MainPanel:BasePanel
{
	private Button _TAdventureButton;
	private Button _TeamButton;
	private Button _TavernButton;
	private Button _TaskButton;
	private Button _TArenaButton;
	public override void OnBind(Control control)
	{
		base.OnBind(control);
		_TAdventureButton = GameObject.FindChild("TAdventureButton") as Button;
		_TeamButton = GameObject.FindChild("TeamButton") as Button;
		_TavernButton = GameObject.FindChild("TavernButton") as Button;
		_TaskButton = GameObject.FindChild("TaskButton") as Button;
		_TArenaButton = GameObject.FindChild("TArenaButton") as Button;
	}

}