using Godot;
using TinyFramework;

public partial class SelectMapPanel:BasePanel
{
	private ScrollContainer _TDragScroll;
	private Button _TItem;
	public override void OnBind(Control control)
	{
		base.OnBind(control);
		_TDragScroll = GameObject.FindChild("TDragScroll") as ScrollContainer;
		_TItem = GameObject.FindChild("TItem") as Button;
	}

}