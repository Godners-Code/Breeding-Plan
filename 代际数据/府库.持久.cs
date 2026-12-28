using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace BP
{
    partial class 府库
    {
        partial class 持久
        {
            private static class C // 常量
            {
                internal const String SFN = "府库数据"; // 府库数据目录名
                internal static UTF8Encoding U8E => new UTF8Encoding(true);
                internal static Encoding EU8 => Encoding.UTF8;
                internal static JsonDocumentOptions JDO => new JsonDocumentOptions() {
                    AllowTrailingCommas = true,
                    CommentHandling = JsonCommentHandling.Skip,
                    MaxDepth = 8
                };
            }
            private static class D // 文件位置
            {
                private static Boolean 存在SLN (DirectoryInfo 目录) =>
                    目录.Exists && (目录.GetFiles("*.slnx", SearchOption.TopDirectoryOnly).Length > 0
                    || 目录.GetFiles("*.sln", SearchOption.TopDirectoryOnly).Length > 0);
                private static String SLN目录
                {
                    get
                    {
                        DirectoryInfo 初始 = new DirectoryInfo (AppDomain.CurrentDomain.BaseDirectory);
                        DirectoryInfo 目录 = 初始; String 输出 = String.Empty;
                        while (目录 != null) { if (存在SLN(目录)) 输出 = 目录.FullName; 目录 = 目录.Parent; }
                        if (输出 == String.Empty) 输出 = 初始.FullName; return 输出;
                    }
                }
                internal static String 写入路径 (String 文件名)
                    => Path.Combine(SLN目录, C.SFN, $"府库-{文件名}.json");
                internal static String 加载路径 (String 文件名)
                    => Path.Combine(SLN目录, C.SFN, 文件名);
                internal static String 加载路径 (Int32 分钟顺序)
                    => Path.Combine(SLN目录, C.SFN, $"府库-{分钟顺序}.json");
            }
            private static class P // 数据格式化
            {
                private static System.Globalization.CultureInfo 无区域
                    => System.Globalization.CultureInfo.InvariantCulture;
                internal static Int32 JSON整形 (JsonElement 元素, String 属性名)
                    => 元素.GetProperty(属性名).GetInt32();
            }
            internal static void 保存府库 (府库类 府库, Boolean 覆盖, Boolean 同时保存灵媒)
            {
                String 文件名 = D.写入路径(府库.Name);
                if (!File.Exists(文件名) || 覆盖) 
                    File.WriteAllText(文件名, 府库.Json, C.U8E);
                if (!同时保存灵媒) return;
                for (Int32 I = 0; I < 府库.注灵者府库.Count; I++) 府库.注灵者府库[I].保存(覆盖);
                for (Int32 I = 0; I < 府库.辅灵者府库.Count; I++) 府库.辅灵者府库[I].保存(覆盖);
            }
            internal static 府库类 加载府库 (String 文件名)
            {
                JsonElement JE = JsonDocument.Parse(File.ReadAllText(D.加载路径(文件名)), C.JDO).RootElement;
                Int32 分钟顺序 = P.JSON整形(JE, "分钟顺序");
                Int32[] 注灵者序号 = JE.GetProperty("注灵者府库")
                    .EnumerateArray().Select(V => V.GetInt32()).ToArray();
                Int32[] 辅灵者序号 = JE.GetProperty("辅灵者府库")
                    .EnumerateArray().Select(V => V.GetInt32()).ToArray();
                List<灵媒结构> 注灵者府库 = new List<灵媒结构>();
                List<灵媒结构> 辅灵者府库 = new List<灵媒结构>();
                for (Int32 I = 0; I < 注灵者序号.Length; I++)
                    注灵者府库.Add(灵媒.加载灵媒(注灵者序号[I]));
                for (Int32 I = 0; I < 辅灵者序号.Length; I++)
                    辅灵者府库.Add(灵媒.加载灵媒(辅灵者序号[I]));

                return new 府库类(分钟顺序, 注灵者府库, 辅灵者府库);
            }
            internal static 府库类 加载府库 (Int32 分钟顺序) => 加载府库(D.加载路径(分钟顺序));
        }
        internal static void 保存 (府库类 府库, Boolean 覆盖, Boolean 同时保存灵媒) => 持久.保存府库(府库, 覆盖, 同时保存灵媒);
        internal static 府库类 加载 (String 文件名) => 持久.加载府库(文件名);
        internal static 府库类 加载 (Int32 分钟顺序) => 持久.加载府库(分钟顺序);
    }
}
