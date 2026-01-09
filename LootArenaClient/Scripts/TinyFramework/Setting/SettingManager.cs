// 文件：SettingManager.cs
// 作者：急冻雪柜
// 描述：
// 日期：2025/11/20 16:36

namespace TinyFramework;

public class SettingManager:Singleton<SettingManager>
{
    public static SettingData Data=new SettingData();

    public override void Init()
    {
        base.Init();
        Data=SaveManager.Load<SettingData>();
    }
}