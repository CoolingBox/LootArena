// 文件：BaseItem.cs
// 作者：急冻雪柜
// 描述：
// 日期：2025/12/16 16:04

using Godot;

namespace TinyFramework;

public class BaseItem
{
    public Control GameObject { get; private set; }

    public virtual void OnBind(Control control)
    {
        GameObject = control;
        
    }
}