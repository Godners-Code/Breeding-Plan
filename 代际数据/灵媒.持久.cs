using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace BP
{
    partial class 灵媒
    {
        partial class 持久
        {
            private static class C // 常量
            {
                internal const FileMode SM = FileMode.Create, LM = FileMode.Open;      // Save Mode,   Load Mode
                internal const FileAccess SA = FileAccess.Write, LA = FileAccess.Read; // Save Access, Load Access
                internal const FileShare SS = FileShare.Read, LS = FileShare.None;     // Save Share,  Loas Share
                internal const String AFN = "持久数据"; // 持久数据目录名
                internal const String NFN = "灵媒数据"; // 灵媒数据目录名
                internal const String TLT = "灵媒级别,产出起始,产出结束";                       //  灵力序列标题
                internal const String TLI = "周期内分钟顺序,周期内输出顺序,注入灵力,级别,育灵"; //  灵媒注灵标题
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
                    => Path.Combine(SLN目录, C.AFN, $"{文件名}.csv");
                internal static String 加载路径 (String 文件名)
                    => Path.Combine(SLN目录, C.AFN, 文件名);
                internal static String 写入灵媒 (String 灵媒名称)
                    => Path.Combine(SLN目录, C.NFN, $"灵媒-{灵媒名称}.json");
                internal static String[] 批量写入灵媒 (String[] 灵媒名称)
                {
                    String SLN = SLN目录; return 灵媒名称
                        .Select(V => Path.Combine(SLN, C.NFN, $"灵媒-{V}.json")).ToArray();
                }
                internal static String 灵媒目录 => Path.Combine(SLN目录, C.NFN);
                internal static String 加载灵媒 (String 文件名)
                    => Path.Combine(SLN目录, C.NFN, 文件名);
                internal static String 加载灵媒 (Int32 序号)
                    => Directory.GetFiles(Path.Combine(SLN目录, C.NFN), $"灵媒-{序号}-*.json")[0];
            }
            private static class P // 数据格式化
            {
                private static System.Globalization.CultureInfo 无区域
                    => System.Globalization.CultureInfo.InvariantCulture;
                internal static String 析出 (灵媒级别 符号)
                    => $"{符号},";
                internal static String 析出 (育灵类型 类型)
                    => $"{类型},";
                internal static String 析出 (Int32 整数)
                    => $"{整数},";
                internal static String 析出 (Double 双精)
                    => $"{双精.ToString("R", 无区域)},";
                internal static String 析出 (Boolean 布尔)
                    => $"{(布尔 ? "True" : "False")},";
                internal static 灵媒级别 解析级别 (String 字段)
                    => (灵媒级别)Enum.Parse(typeof(灵媒级别), 字段);
                internal static 育灵类型 解析类型 (String 字段)
                    => (育灵类型)Enum.Parse(typeof(育灵类型), 字段);
                internal static Int32 解析整数 (String 字段)
                    => Int32.Parse(字段, 无区域);
                internal static Double 解析双精 (String 字段)
                    => Double.Parse(字段, 无区域);
                internal static Boolean 解析布尔 (String 字段)
                    => Boolean.Parse(字段);
                internal static Int32 JSON整形 (JsonElement 元素, String 属性名)
                    => 元素.GetProperty(属性名).GetInt32();
                internal static Double JSON双精 (JsonElement 元素, String 属性名)
                    => 元素.GetProperty(属性名).GetDouble();
                internal static 灵媒类型结构 JSON级别 (JsonElement 元素, String 属性名)
                    => 匹配级别类型((灵媒级别)Enum.Parse(typeof(灵媒级别), 元素.GetProperty(属性名).GetString()));
            }
            internal static void 保存全部类型 ()
            {
                灵媒类型结构[] 类型组 = 灵媒类型组; String 文件名 = nameof(灵媒类型组);
                using (FileStream FS = new FileStream(D.写入路径(文件名), C.SM, C.SA, C.SS))
                using (StreamWriter SW = new StreamWriter(FS, C.U8E))
                {
                    SW.WriteLine(C.TLT);
                    for (Int32 I = 0; I < 类型组.Length; I++)
                    {
                        StringBuilder 行 = new StringBuilder();
                        行.Append(P.析出(类型组[I].级别));
                        行.Append(P.析出(类型组[I].产出起始.分钟));
                        行.Append(P.析出(类型组[I].产出结束.分钟));
                        SW.WriteLine(行.ToString().Trim(','));
                    }
                    SW.Flush(); FS.Flush();
                }
            }
            internal static void 保存注灵 (灵媒注灵结构[] 灵媒注灵, String 文件名)
            {
                using (FileStream FS = new FileStream(D.写入路径(文件名), C.SM, C.SA, C.SS))
                using (StreamWriter SW = new StreamWriter(FS, C.U8E))
                {
                    SW.WriteLine(C.TLI);
                    for (Int32 I = 0; I < 灵媒注灵.Length; I++)
                    {
                        StringBuilder 行 = new StringBuilder();
                        行.Append(P.析出(灵媒注灵[I].周期内分钟顺序));
                        行.Append(P.析出(灵媒注灵[I].周期内输出顺序));
                        行.Append(P.析出(灵媒注灵[I].注入灵力));
                        行.Append(P.析出(灵媒注灵[I].级别));
                        行.Append(P.析出(灵媒注灵[I].育灵));
                        SW.WriteLine(行.ToString().Trim(','));
                    }
                    SW.Flush(); FS.Flush();
                }
            }
            internal static void 全部保存 ()
            { 保存全部类型(); 保存注灵(整合灵媒注灵, nameof(整合灵媒注灵)); }
            internal static void 保存灵媒 (灵媒结构 灵媒, Boolean 覆盖)
            {
                String 文件名 = D.写入灵媒(灵媒.Name);
                if (!File.Exists(文件名) || 覆盖) File.WriteAllText(文件名, 灵媒.Json, C.U8E);
            }
            internal static void 批量保存灵媒 (灵媒结构[] 灵媒组, Boolean 覆盖)
            {
                String[] 灵媒名称 = 灵媒组.Select(V => V.Name).ToArray();
                String[] 文件名组 = D.批量写入灵媒(灵媒名称);
                String[] 现有文件 = Directory.EnumerateFiles(D.灵媒目录).ToArray();
                Boolean[] 文件存在 = 文件名组.Select(V => 现有文件.Contains(V)).ToArray();
                for (Int32 I = 0; I < 灵媒组.Length; I++) if (覆盖 || !文件存在[I])
                    File.WriteAllText(文件名组[I], 灵媒组[I].Json, C.U8E);
            }
            internal static 灵媒类型结构[] 加载全部类型 (String 文件名)
            {
                using (FileStream FS = new FileStream(D.加载路径(文件名), C.LM, C.LA, C.LS))
                using (StreamReader SR = new StreamReader(FS, C.EU8, true))
                {
                    String 行, 表头 = SR.ReadLine(); List<灵媒类型结构> 输出 = new List<灵媒类型结构>();
                    while ((行 = SR.ReadLine()) != null)
                    {
                        if (行.Trim().Length == 0) continue; String[] 列 = 行.Split(',');
                        输出.Add(new 灵媒类型结构(P.解析级别(列[0]), P.解析整数(列[1]), P.解析整数(列[2])));
                    }
                    return 输出.ToArray();
                }
            }
            internal static 灵媒注灵结构[] 加载灵媒注灵 (String 文件名)
            {
                using (FileStream FS = new FileStream(D.加载路径(文件名), C.LM, C.LA, C.LS))
                using (StreamReader SR = new StreamReader(FS, C.EU8, true))
                {
                    String 行, 表头 = SR.ReadLine();
                    List<灵媒注灵结构> 输出 = new List<灵媒注灵结构>();
                    while ((行 = SR.ReadLine()) != null)
                    {
                        if (行.Trim().Length == 0) continue; String[] 列 = 行.Split(',');
                        输出.Add(new 灵媒注灵结构(P.解析整数(列[0]), P.解析整数(列[1]),
                            P.解析双精(列[2]), P.解析级别(列[3]), P.解析类型(列[4])));
                    }
                    return 输出.ToArray();
                }
            }
            internal static 灵媒结构 加载灵媒 (String 文件名)
            {
                JsonElement JE = JsonDocument.Parse(File.ReadAllText(D.加载灵媒(文件名)), C.JDO).RootElement;
                return new 灵媒结构(P.JSON整形(JE, "代际"), P.JSON整形(JE, "序号"), P.JSON级别(JE, "级别"),
                    P.JSON双精(JE, "注入灵力"), P.JSON整形(JE, "注灵者"), P.JSON整形(JE, "辅灵者"),
                    P.JSON整形(JE, "注灵时点"), P.JSON整形(JE, "辅灵起始"));
            }
            internal static 灵媒结构 加载灵媒 (Int32 灵媒序号) => 加载灵媒(D.加载灵媒(灵媒序号));
        }
        internal static void 保存 (灵媒注灵结构[] 灵媒注灵, String 文件名) => 持久.保存注灵(灵媒注灵, 文件名);
        internal static void 保存 () => 持久.保存全部类型();
        internal static void 全部保存 () => 持久.全部保存();
        internal static 灵媒类型结构[] 加载全部类型 (String 文件名) => 持久.加载全部类型(文件名);
        internal static 灵媒注灵结构[] 加载灵媒注灵 (String 文件名) => 持久.加载灵媒注灵(文件名);
        internal static void 保存灵媒 (灵媒结构 灵媒, Boolean 覆盖) => 持久.保存灵媒(灵媒, 覆盖);
        internal static void 批量保存灵媒 (灵媒结构[] 灵媒组, Boolean 覆盖) => 持久.批量保存灵媒(灵媒组, 覆盖);
        internal static 灵媒结构 加载灵媒 (String 文件名) => 持久.加载灵媒(文件名);
        internal static 灵媒结构 加载灵媒 (Int32 序号) => 持久.加载灵媒(序号);
    }
}
