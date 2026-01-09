// 文件：ResManager.cs
// 作者：急冻雪柜
// 描述：
// 日期：2025/12/17 14:36

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

namespace TinyFramework;

public class ResManager : Singleton<ResManager>
{
    private static readonly Dictionary<string, GodotObject> _cacheDict = new Dictionary<string, GodotObject>();

    /// <summary>
    /// 加载资源
    /// </summary>
    /// <typeparam name="T">资源类型</typeparam>
    /// <param name="path">资源路径</param>
    /// <returns>加载的资源</returns>
    public static T Load<T>(string path) where T : GodotObject
    {
        if (_cacheDict.TryGetValue(path, out GodotObject res))
        {
            return res as T;
        }

        res = ResourceLoader.Load(path);
        if (res == null)
        {
            GD.PrintErr($"[ResManager] 加载资源失败: {path}");
            return null;
        }

        _cacheDict.Add(path, res);


        return res as T;
    }
}