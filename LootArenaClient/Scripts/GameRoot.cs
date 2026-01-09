using Godot;
using System;
using TinyFramework;

public partial class GameRoot : SingletonNode<GameRoot>
{

    public override void _EnterTree()
    {
        base._EnterTree();
        Init();
        InitManager();
        
        UIManager.ShowPanel<StartPanel>();
    }

    private void InitManager()
    {
        UIManager.Create().Init();
        SaveManager.Instance.Init();
        SettingManager.Instance.Init();
        AudioManager.Create().Init();

    }
}
