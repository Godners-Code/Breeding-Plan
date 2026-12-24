using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace BP
{
    partial class 展开
    {
        partial class 持久
        {
            private static class C // 常量
            {
                internal const FileMode SM = FileMode.Create, LM = FileMode.Open;      // Save Mode,   Load Mode
                internal const FileAccess SA = FileAccess.Write, LA = FileAccess.Read; // Save Access, Load Access
                internal const FileShare SS = FileShare.Read, LS = FileShare.None;     // Save Share,  Loas Share
                internal const String AFN = "持久数据"; // 持久数据目录名
                internal const String TLE =
                    "全局分钟顺序,行动符号,行动内分钟顺序," +
                    "单日符号,单日内分钟顺序,单日内行动顺序," +
                    "阶段符号,阶段内分钟顺序,阶段内行动顺序,阶段内单日顺序," +
                    "周期符号,周期内分钟顺序,周期内行动顺序,周期内单日顺序,周期内阶段顺序," +
                    "灵力变动,效用产生,功效输出";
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
                private static Regex 文件名正则
                    => new Regex(@"<([^.>]+)", RegexOptions.Compiled);
                private static String 写入文件名 (展开结构 展开元素)
                    => $"{文件名正则.Match(展开元素.Name).Value.Substring(1)}展开.csv";
                internal static String 写入路径 (展开结构[] 展开)
                    => Path.Combine(SLN目录, C.AFN, 写入文件名(展开[0]));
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
            internal static void 保存 (展开结构[] 展开)
            {
                using (FileStream FS = new FileStream(D.写入路径(展开), C.SM, C.SA, C.SS))
                using (StreamWriter SW = new StreamWriter(FS, C.U8E))
                {
                    SW.WriteLine(C.TLE);
                    for (Int32 I = 0; I < 展开.Length; I++)
                    {
                        StringBuilder 行 = new StringBuilder();
                        行.Append(P.析出(展开[I].全局分钟顺序));

                        行.Append(P.析出(展开[I].行动符号));
                        行.Append(P.析出(展开[I].行动内分钟顺序));

                        行.Append(P.析出(展开[I].单日符号));
                        行.Append(P.析出(展开[I].单日内分钟顺序));
                        行.Append(P.析出(展开[I].单日内行动顺序));

                        行.Append(P.析出(展开[I].阶段符号));
                        行.Append(P.析出(展开[I].阶段内分钟顺序));
                        行.Append(P.析出(展开[I].阶段内行动顺序));
                        行.Append(P.析出(展开[I].阶段内单日顺序));

                        行.Append(P.析出(展开[I].周期符号));
                        行.Append(P.析出(展开[I].周期内分钟顺序));
                        行.Append(P.析出(展开[I].周期内行动顺序));
                        行.Append(P.析出(展开[I].周期内单日顺序));
                        行.Append(P.析出(展开[I].周期内阶段顺序));

                        行.Append(P.析出(展开[I].灵力变动));
                        行.Append(P.析出(展开[I].效用产生));
                        行.Append(P.析出(展开[I].功效输出));

                        SW.WriteLine(行.ToString().Trim(','));
                    }
                    SW.Flush(); FS.Flush(true);
                }
            }
            internal static void 全部保存 ()
            {
                保存(常规); 保存(特种); 保存(初始); 保存(缓冲); 保存(终结); 保存(普通);
                保存(强化); 保存(一般); 保存(加强); 保存(扩展); 保存(突破); 保存(输送);
                保存(纵深); 保存(崇拜); 保存(舒适); 保存(空闲); 保存(整合);
            }
            internal static 展开结构[] 加载 (String 文件名)
            {
                using (FileStream FS = new FileStream(D.加载路径(文件名), C.LM, C.LA, C.LS))
                using (StreamReader SR = new StreamReader(FS, C.EU8, true))
                {
                    String 行, 表头 = SR.ReadLine();
                    List<展开结构> 输出 = new List<展开结构>();
                    while ((行 = SR.ReadLine()) != null)
                    {
                        if (行.Trim().Length == 0) continue;

                        String[] 列 = 行.Split(',');
                        输出.Add(new 展开结构(
                            P.解析整数(列[0]),

                            P.解析符号(列[1]),
                            P.解析整数(列[2]),

                            P.解析符号(列[3]),
                            P.解析整数(列[4]),
                            P.解析整数(列[5]),

                            P.解析符号(列[6]),
                            P.解析整数(列[7]),
                            P.解析整数(列[8]),
                            P.解析整数(列[9]),

                            P.解析符号(列[10]),
                            P.解析整数(列[11]),
                            P.解析整数(列[12]),
                            P.解析整数(列[13]),
                            P.解析整数(列[14]),

                            P.解析双精(列[15]),
                            P.解析布尔(列[16]),
                            P.解析布尔(列[17])
                            ));
                    }
                    return 输出.ToArray();
                }
            }
        }
        internal static void 保存 (展开结构[] 展开) => 持久.保存(展开);
        internal static void 全部保存 () => 持久.全部保存();
        internal static 展开结构[] 加载 (String 文件名) => 持久.加载(文件名);
    }
}
