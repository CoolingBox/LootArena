using Godot;
using TinyFramework;

public partial class SettingPanel:BasePanel
{
	private ProgressBar _TBGMBar;
	private HSlider _TBGMSlider;
	private ProgressBar _TSFXBar;
	private HSlider _TSFXSlider;
	private Button _TSaveButton;
	private Button _TestButton;
	public override void OnBind(Control control)
	{
		base.OnBind(control);
		_TBGMBar = GameObject.FindChild("TBGMBar") as ProgressBar;
		_TBGMSlider = GameObject.FindChild("TBGMSlider") as HSlider;
		_TSFXBar = GameObject.FindChild("TSFXBar") as ProgressBar;
		_TSFXSlider = GameObject.FindChild("TSFXSlider") as HSlider;
		_TSaveButton = GameObject.FindChild("TSaveButton") as Button;
		_TestButton = GameObject.FindChild("TestButton") as Button;
	}

}