// 文件：Singleton.cs
// 作者：急冻雪柜
// 描述：单例基类
// 日期：2025/11/15 1:46

using Godot;

namespace TinyFramework;

/// <summary>
/// 普通单例
/// </summary>
public class Singleton<T> where T : new()
{
    private static T _instance;

    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new T();
            }

            return _instance;
        }
    }

    public virtual void Init()
    {
        GD.PrintRich($"[color=Cyan]{this.GetType().Name} 启动[/color]");
    }

    public virtual void UnInit()
    {
        GD.PrintRich($"[color=Cyan]{this.GetType().Name} 关闭[/color]");
    }
}

/// <summary>
/// 单例节点
/// </summary>
public partial class SingletonNode<T> : Node where T :Node, new()
{
    public static T Instance;

    public override void _EnterTree()
    {
        base._EnterTree();
        Instance = this as T;
    }

    public override void _ExitTree()
    {
        UnInit();
        base._ExitTree();
    }

    public virtual void Init()
    {
        GD.PrintRich($"[color=Cyan]{this.GetType().Name} 启动[/color]");
    }

    public virtual void UnInit()
    {
        GD.PrintRich($"[color=Cyan]{this.GetType().Name} 关闭[/color]");
    }

    /// <summary>
    /// 创建单例节点,并添加到GameRoot节点
    /// </summary>
    public static T Create()
    {
        T instance = new T();
        instance.Name = typeof(T).Name;
        GameRoot.Instance.AddChild(instance);
        return instance;
    }
}