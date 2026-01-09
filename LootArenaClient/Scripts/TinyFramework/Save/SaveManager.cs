// 文件：SaveManager.cs
// 作者：急冻雪柜
// 描述：
// 日期：2025/11/20 16:18


using System.IO;
using Godot;
using Newtonsoft.Json;

namespace TinyFramework;

public class SaveManager : Singleton<SaveManager>
{
    public static void Save<T>(T data, string name = null) where T : SaveData
    {
        if (name == null)
        {
            name = typeof(T).Name;
        }

        data.Update();
        string json = JsonConvert.SerializeObject(data, Formatting.Indented);
        string path = Path.Combine(PathDefine.UserPath, name);
        File.WriteAllText(path, json);
        GD.PrintRich($"[color=Green]已保存数据:[/color] {name}");
    }

    public static T Load<T>(string name = null) where T : SaveData,new()
    {
        if (name == null)
        {
            name = typeof(T).Name;
        }
        string path = Path.Combine(PathDefine.UserPath, name);
        if (!File.Exists(path))
        {
            return new T();
        }
        string json = File.ReadAllText(path);
        T data = JsonConvert.DeserializeObject<T>(json);
        return data;
    }
}