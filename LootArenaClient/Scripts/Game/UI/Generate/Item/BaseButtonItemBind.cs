using Godot;
using TinyFramework;

public partial class BaseButtonItem:BaseItem
{
	public Button _TitemButton;
	public override void OnBind(Control control)
	{
		base.OnBind(control);
		_TitemButton = GameObject.FindChild("TitemButton") as Button;
	}

}