using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using TinyFramework;

public partial class SelectMapPanel:BasePanel
{
	private DragScroll dragScroll;
	public override void OnShow()
	{
		base.OnShow();

		dragScroll= _TDragScroll as DragScroll;
		Refresh();
	}

	private void Refresh()
	{
		//获取关卡配置
		List<MapConfig> mapConfigs = ConfigManager.GetAll<MapConfig>();

		foreach (MapConfig mapConfig in mapConfigs)
		{
			BaseButtonItem item = LoadItem<BaseButtonItem>();
			item._TitemButton.Text=mapConfig.LevelName;
			dragScroll.AddContent(item);
		}
		
		
		//获取当前进度
		//显示
	}

	public override void OnHide()
	{
		base.OnHide();
	}

}