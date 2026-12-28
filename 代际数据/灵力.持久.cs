using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace BP
{
    partial class 灵力
    {
        partial class 持久
        {
            private static class C // 常量
            {
                internal const FileMode SM = FileMode.Create, LM = FileMode.Open;      // Save Mode,   Load Mode
                internal const FileAccess SA = FileAccess.Write, LA = FileAccess.Read; // Save Access, Load Access
                internal const FileShare SS = FileShare.Read, LS = FileShare.None;     // Save Share,  Loas Share
                internal const String AFN = "持久数据"; // 持久数据目录名
                internal const String TLS =  // 灵力序列标题
                    "周期内分钟顺序,周期内单日顺序,单日内分钟顺序,行动符号," +
                    "灵力变动,效用产生,功效输出,灵力注入,灵力留存,灵力输出";
                internal const String TLO = // 灵力输出标题
                    "周期内分钟顺序,周期内单日顺序,单日内分钟顺序,周期内输出顺序,灵力输出";
                internal static UTF8Encoding U8E => new UTF8Encoding(true);
                internal static Encoding EU8 => Encoding.UTF8;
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
            }
            private static class P // 数据格式化
            {
                private static System.Globalization.CultureInfo 无区域
                    => System.Globalization.CultureInfo.InvariantCulture;
                internal static String 析出 (数据符号 符号)
                { Char 输出 = (Char)(UInt16)符号; return 输出 == '\0' ? "," : $"{输出},"; }
                internal static String 析出 (Int32 整数)
                    => $"{整数},";
                internal static String 析出 (Double 双精)
                    => $"{双精.ToString("R", 无区域)},";
                internal static String 析出 (Boolean 布尔)
                    => $"{(布尔 ? "True" : "False")},";
                internal static 数据符号 解析符号 (String 字段)
                    => String.IsNullOrEmpty(字段) ? 数据符号.无值 : (数据符号)(UInt16)字段[0];
                internal static Int32 解析整数 (String 字段)
                    => Int32.Parse(字段, 无区域);
                internal static Double 解析双精 (String 字段)
                    => Double.Parse(字段, 无区域);
                internal static Boolean 解析布尔 (String 字段)
                    => Boolean.Parse(字段);
            }
            internal static void 保存序列 (灵力序列结构[] 序列, String 文件名)
            {
                using (FileStream FS = new FileStream(D.写入路径(文件名), C.SM, C.SA, C.SS))
                using (StreamWriter SW = new StreamWriter(FS, C.U8E))
                {
                    SW.WriteLine(C.TLS);
                    for (Int32 I = 0; I < 序列.Length; I++)
                    {
                        StringBuilder 行 = new StringBuilder();
                        行.Append(P.析出(序列[I].周期内分钟顺序));
                        行.Append(P.析出(序列[I].周期内单日顺序));
                        行.Append(P.析出(序列[I].单日内分钟顺序));

                        行.Append(P.析出(序列[I].行动符号));

                        行.Append(P.析出(序列[I].灵力变动));
                        行.Append(P.析出(序列[I].效用产生));
                        行.Append(P.析出(序列[I].功效输出));

                        行.Append(P.析出(序列[I].灵力注入));
                        行.Append(P.析出(序列[I].灵力留存));
                        行.Append(P.析出(序列[I].灵力输出));

                        SW.WriteLine(行.ToString().Trim(','));
                    }
                    SW.Flush(); FS.Flush();
                }
            }
            internal static void 保存输出 (灵力输出结构[] 输出, String 文件名)
            {
                using (FileStream FS = new FileStream(D.写入路径(文件名), C.SM, C.SA, C.SS))
                using (StreamWriter SW = new StreamWriter(FS, C.U8E))
                {
                    SW.WriteLine(C.TLO);
                    for (Int32 I = 0; I < 输出.Length; I++)
                    {
                        StringBuilder 行 = new StringBuilder();
                        行.Append(P.析出(输出[I].周期内分钟顺序));
                        行.Append(P.析出(输出[I].周期内单日顺序));
                        行.Append(P.析出(输出[I].单日内分钟顺序));
                        行.Append(P.析出(输出[I].周期内输出顺序));
                        行.Append(P.析出(输出[I].灵力输出));
                        SW.WriteLine(行.ToString().Trim(','));
                    }
                    SW.Flush(); FS.Flush();
                }
            }
            internal static void 全部保存 ()
            {
                保存序列(整合灵力序列, nameof(整合灵力序列));
                保存输出(整合灵力输出, nameof(整合灵力输出));
            }
            internal static 灵力序列结构[] 加载序列 (String 文件名)
            {
                using (FileStream FS = new FileStream(D.加载路径(文件名), C.LM, C.LA, C.LS))
                using (StreamReader SR = new StreamReader(FS, C.EU8, true))
                {
                    String 行, 表头 = SR.ReadLine();
                    List<灵力序列结构> 输出 = new List<灵力序列结构>();
                    while ((行 = SR.ReadLine()) != null)
                    {
                        if (行.Trim().Length == 0) continue;

                        String[] 列 = 行.Split(',');
                        输出.Add(new 灵力序列结构(
                            P.解析整数(列[0]),
                            P.解析整数(列[1]),
                            P.解析整数(列[2]),

                            P.解析符号(列[3]),

                            P.解析双精(列[4]),
                            P.解析布尔(列[5]),
                            P.解析布尔(列[6]),

                            P.解析双精(列[7]),
                            P.解析双精(列[8]),
                            P.解析双精(列[9])
                            ));
                    }
                    return 输出.ToArray();
                }
            }
            internal static 灵力输出结构[] 加载输出 (String 文件名)
            {
                using (FileStream FS = new FileStream(D.加载路径(文件名), C.LM, C.LA, C.LS))
                using (StreamReader SR = new StreamReader(FS, C.EU8, true))
                {
                    String 行, 表头 = SR.ReadLine();
                    List<灵力输出结构> 输出 = new List<灵力输出结构>();
                    while ((行 = SR.ReadLine()) != null)
                    {
                        if (行.Trim().Length == 0) continue;

                        String[] 列 = 行.Split(',');
                        输出.Add(new 灵力输出结构(
                            P.解析整数(列[0]),
                            P.解析整数(列[1]),
                            P.解析整数(列[2]),
                            P.解析整数(列[3]),
                            P.解析双精(列[4])
                            ));
                    }
                    return 输出.ToArray();
                }
            }
        }

        internal static void 保存 (灵力序列结构[] 序列, String 文件名) => 持久.保存序列(序列, 文件名);
        internal static void 保存 (灵力输出结构[] 输出, String 文件名) => 持久.保存输出(输出, 文件名);
        internal static void 全部保存 () => 持久.全部保存();
        internal static 灵力序列结构[] 加载灵力序列 (String 文件名) => 持久.加载序列(文件名);
        internal static 灵力输出结构[] 加载灵力输出 (String 文件名) => 持久.加载输出(文件名);
    }
}
