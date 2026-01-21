// 文件：ConfigManager.cs
// 作者：急冻雪柜
// 描述：配置管理器
// 日期：2026/01/09 15:10


using System;
using System.Collections.Generic;
using System.IO;
using Godot;
using Newtonsoft.Json;
using FileAccess = Godot.FileAccess;

namespace TinyFramework;

public  class ConfigManager: Singleton<ConfigManager>
{
    private static readonly Dictionary<string, Object> _configDict = new Dictionary<string, Object>();

    /// <summary>
    /// 获取所有配置项
    /// </summary>
    public static List<T> GetAll<T>() where T : BaseConfig
    {
        string name=typeof(T).Name;
        if (_configDict.TryGetValue(name, out var configs))
        {
            return configs as List<T>;
        }
        string path = Path.Combine(PathDefine.ConfigPath, name + ".json");

        if (!FileAccess.FileExists(path))
        {
            GD.PrintErr($"配置文件不存在: {path}");
            return null;
        }

        using (FileAccess fileAccess=FileAccess.Open(path,FileAccess.ModeFlags.Read))
        {
            string json = fileAccess.GetAsText();
            configs= JsonConvert.DeserializeObject<List<T>>(json);
            _configDict.Add(name, configs);
        }
        return configs as List<T>;
    }

    /// <summary>
    /// 获取单个配置项
    /// </summary>
    public static T GetOne<T>(int id) where T : BaseConfig
    {
        List<T> all = GetAll<T>();
        if (all == null)
        {
            return null;
        }

        T config = all.Find(x => x.Id == id);
        if (config == null)
        {
            GD.PrintErr($"[ConfigManager] 找不到ID为 {id} 的配置项: {typeof(T).Name}");
        }
        return config;
    }
}