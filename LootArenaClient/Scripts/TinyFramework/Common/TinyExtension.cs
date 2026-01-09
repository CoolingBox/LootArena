// 文件：TinyExtension.cs
// 作者：急冻雪柜
// 描述：
// 日期：2025/11/15 3:26

using System.Collections.Generic;
using Godot;

namespace TinyFramework;

public static class TinyExtension
{
    /// <summary>
    /// 获取所有子孙节点
    /// </summary>
    public static List<Node> GetAllChildren(this Node node)
    {
        List<Node> list = new List<Node>();
        // 调用递归方法
        GetAllChildren(node, list);
        return list;
    }

    private static void GetAllChildren(Node node, List<Node> list)
    {
        foreach (Node child in node.GetChildren())
        {
            list.Add(child);
            GetAllChildren(child, list);
        }
    }
    
}