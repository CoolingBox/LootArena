// 文件：ConfigGenerator.cs
// 作者：急冻雪柜
// 描述：配置生成器
// 日期：2026/01/09 15:32


using System.Data;
using System.Text;
using ExcelDataReader;
using Newtonsoft.Json;

public static class ConfigGenerator
{
    //Excel文件路径
    private static string _excelPath = @"D:\LootArena\ConfigGenerator\Excel";
    //临时文件路径
    private static string _tempPath = @"D:\LootArena\ConfigGenerator\Temp";
    
    
    // 目标路径
    private static string _targetPath = @"D:\LootArena\LootArenaClient";
    // json文件存放路径
    private static string _configPath = Path.Combine(_targetPath, "Resources/Config");
    // 生成类存放路径
    private static string _classPath = Path.Combine(_targetPath, "Scripts/Game/Generate/Class");
    
    //Excel表字典
    private static Dictionary<string,DataSet> _excelDict = new Dictionary<string, DataSet>();
    
    public static void Generate()
    {
        //1.生成开始
        Start();
        //2.读取Excel
        ReadExcel();
        //3.生成类
        GenerateClass();
        //4.生成json
        GenerateJson();
        //5.生成完成
        End();
    }

    private static void End()
    {
        Console.WriteLine("配置文件生成完成");
    }

    private static void GenerateJson()
    {
        foreach ((string name, DataSet dataSet) in _excelDict)
        {
            Console.WriteLine($"生成json: {name}.json");
            List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();
            foreach (DataTable table in dataSet.Tables)
            {
                DataRow rowName = table.Rows[0];
                DataRow rowType = table.Rows[1];
                for (int i = 4; i < table.Rows.Count; i++)
                {
                    if (string.IsNullOrEmpty(table.Rows[i][0].ToString()))
                    {
                        //id行没数据,直接跳过
                        continue;
                    }
                    Dictionary<string, object> data = new Dictionary<string, object>();
                    for (int j = 0; j < table.Columns.Count; j++)
                    {
                        //读取第一行数据作为表头字段
                        string field = rowName[j].ToString();
                        // key value 格式的数据
                        string type = rowType[j].ToString();
                        string value = table.Rows[i][j].ToString();
                        if (string.IsNullOrEmpty(value))
                        {
                            continue;
                            //throw new Exception("表格实际数据存在未配置项");
                        }
                        if (field != null)
                        {
                            data[field] = Convert(type, value);
                        }
                    }
                    dataList.Add(data);
                }
            }
            string json = JsonConvert.SerializeObject(dataList, Formatting.Indented);
            File.WriteAllText(Path.Combine(_configPath, $"{name}.json"), json);
        }
    }

    private static Object Convert( string type, string value)
    {
        switch (type)
        {
            case "int[]":
            case "float[]":
            case "double[]":
            case "bool[]":
            case "string[]":
            case "long[]":
                // 数组类型,支持"|"或者","分割
                value = value.Replace("|", ",");
                return value.Split(',');
                
            default:
                return value;
        }
    }



    private static void GenerateClass()
    {
        foreach ((string name, DataSet dataSet) in _excelDict)
        {
            Console.WriteLine($"生成类: {name}");
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"using TinyFramework;");
            sb.AppendLine($"public class {name} : BaseConfig");
            sb.AppendLine("{");
            //遍历DataSet中的所有表
            foreach (DataTable table in dataSet.Tables)
            {
                DataRow rowName = table.Rows[0];
                DataRow rowType = table.Rows[1];
                DataRow rowDesc = table.Rows[2];
                //忽略第一列Id
                for (int i = 1; i < table.Columns.Count; i++)
                {
                    sb.AppendLine($"\t/// <summary> {rowDesc[i]} </summary>");
                    sb.AppendLine($"\tpublic {rowType[i]} {rowName[i]};");
                }
            }
            sb.Append('}');
            File.WriteAllText(Path.Combine(_classPath, $"{name}.cs"),sb.ToString());
        }
        
    }

    private static void ReadExcel()
    {
        //读取Temp下的Excel文件
        string[] files = Directory.GetFiles(_tempPath, "*.xlsx");
        Console.WriteLine($"读取到{files.Length}个Excel文件");
        foreach (string file in files)
        {
            using (var stream = File.Open(file, FileMode.Open, FileAccess.Read))
            {
                string name = Path.GetFileNameWithoutExtension(file);
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    DataSet dataSet = reader.AsDataSet();
                    _excelDict.Add(name, dataSet);
                }
            }
        }
    }

    private static void Start()
    {
        Console.WriteLine("开始生成配置文件");
        //1.检查目录是否存在
        if (!Directory.Exists(_configPath))
        {
            Directory.CreateDirectory(_configPath);
        }
        if (!Directory.Exists(_classPath))
        {
            Directory.CreateDirectory(_classPath);
        }
        if (!Directory.Exists(_tempPath))
        {
            Directory.CreateDirectory(_tempPath);
        }
        //2.将Excel文件复制到临时目录
        foreach (string file in Directory.GetFiles(_excelPath, "*.xlsx"))
        {
            //忽略以"~"开头的文件
            if (Path.GetFileName(file).StartsWith("~"))
            {
                continue;
            }
            File.Copy(file, Path.Combine(_tempPath, Path.GetFileName(file)), true);
        }
    }
}