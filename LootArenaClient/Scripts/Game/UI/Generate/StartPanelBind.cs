using Godot;
using TinyFramework;

public partial class StartPanel:BasePanel
{
	private Button _TStartButton;
	private Button _TSettingButton;
	private Button _TExitButton;
	public override void OnBind(Control control)
	{
		base.OnBind(control);
		_TStartButton = GameObject.FindChild("TStartButton") as Button;
		_TSettingButton = GameObject.FindChild("TSettingButton") as Button;
		_TExitButton = GameObject.FindChild("TExitButton") as Button;
	}

}