using Godot;
using System;
using TinyFramework;


public partial class DragScroll : ScrollContainer
{
    
    private BoxContainer _Box;
    
    private bool _dragging;
    private Vector2 _dragStart;
    
    public override void _EnterTree()
    {
        base._EnterTree();
        GuiInput+=OnGuiInput;
        _Box = FindChild("Box") as BoxContainer;
    }

    private void OnGuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left)
        {
            if (mb.IsPressed())
            {
                _dragging = true;
                _dragStart = mb.Position;
            }
            else
            {
                _dragging = false;
            }
        }

        if (@event is InputEventMouse mouse && _dragging)
        {
            var delta = mouse.Position - _dragStart;
            SetVScroll((int) (GetVScroll() - delta.Y));
            SetHScroll((int) (GetHScroll() - delta.X));
            _dragStart = mouse.Position;
        }
    }

    public void AddContent(Control content)
    {
        _Box.AddChild(content);
        content.Visible=true;
    }

    public void AddContent(BaseItem item)
    {
        AddContent(item.GameObject);
    }

    
    public override void _ExitTree()
    {
        base._ExitTree();
        GuiInput-=OnGuiInput;
    }
}
