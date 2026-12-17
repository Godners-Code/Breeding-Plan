using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace BP
{
    partial class 展开
    {
        partial class 持久
        {
            private const String 持久数据目录名 = "持久数据";
            private static Boolean 有SLN文件 (DirectoryInfo 目录) =>
                目录.Exists && (目录.GetFiles("*.slnx", SearchOption.TopDirectoryOnly).Length > 0
                || 目录.GetFiles("*.sln", SearchOption.TopDirectoryOnly).Length > 0);
            private static String 获取文件目录 ()
            {
                DirectoryInfo 目录 = new DirectoryInfo (AppDomain.CurrentDomain.BaseDirectory);
                while (目录 != null)
                {
                    if (有SLN文件(目录)) return 目录.FullName;
                    if (目录.Name == 持久数据目录名 && 目录.Parent != null && 有SLN文件(目录.Parent)) return 目录.FullName;
                    目录 = 目录.Parent;
                }
                return new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory).FullName;
            }
            private static readonly Regex 文件名正则
                = new Regex(@"<([^.>]+)", RegexOptions.Compiled);
            private static String 获取写入文件名 (展开结构 展开元素)
                => $"{文件名正则.Match(展开元素.完整名称).Value.Substring(1)}展开.csv";
            private static String 获取写入路径 (展开结构 展开元素)
                => Path.Combine(获取文件目录(), 持久数据目录名, 获取写入文件名(展开元素));
            private static String 获取加载路径 (String 文件名)
                => Path.Combine(获取文件目录(), 持久数据目录名, 文件名);
            private static readonly String[] CSV表头 = {
                "全局分钟顺序",
                "行动符号", "行动内分钟顺序",
                "单日符号", "单日内分钟顺序", "单日内行动顺序",
                "阶段符号", "阶段内分钟顺序", "阶段内行动顺序", "阶段内单日顺序",
                "周期符号", "周期内分钟顺序", "周期内行动顺序", "周期内单日顺序", "周期内阶段顺序",
                "灵力变动", "效用产生", "功效输出"
            };
            private static String 导出符号 (数据符号 符号)
            { Char 输出 = (Char)(UInt16)符号; return 输出 == '\0' ? String.Empty : 输出.ToString(); }
            private static 数据符号 解析符号 (String 字段)
                => String.IsNullOrEmpty(字段) ? 数据符号.无值 : (数据符号)(UInt16)字段[0];
            private static Int32 解析整数 (String 字段)
                => Int32.Parse(字段, CultureInfo.InvariantCulture);
            private static Double 解析双精 (String 字段)
                => Double.Parse(字段, CultureInfo.InvariantCulture);
            private static Boolean 解析布尔 (String 字段)
                => Boolean.Parse(字段);
            internal static void 保存 (展开结构[] 展开)
            {
                String 文件路径 = 获取写入路径(展开[0]);
                using (FileStream FS = new FileStream(文件路径, FileMode.Create, FileAccess.Write, FileShare.None))
                using (StreamWriter SW = new StreamWriter(FS, new UTF8Encoding(true)))
                {
                    SW.WriteLine(String.Join(",", CSV表头));
                    for (Int32 I = 0; I < 展开.Length; I++)
                    {
                        SW.Write(展开[I].全局分钟顺序); SW.Write(',');

                        SW.Write(导出符号(展开[I].行动符号)); SW.Write(',');
                        SW.Write(展开[I].行动内分钟顺序); SW.Write(',');

                        SW.Write(导出符号(展开[I].单日符号)); SW.Write(',');
                        SW.Write(展开[I].单日内分钟顺序); SW.Write(',');
                        SW.Write(展开[I].单日内行动顺序); SW.Write(',');

                        SW.Write(导出符号(展开[I].阶段符号)); SW.Write(',');
                        SW.Write(展开[I].阶段内分钟顺序); SW.Write(',');
                        SW.Write(展开[I].阶段内行动顺序); SW.Write(',');
                        SW.Write(展开[I].阶段内单日顺序); SW.Write(',');

                        SW.Write(导出符号(展开[I].周期符号)); SW.Write(',');
                        SW.Write(展开[I].周期内分钟顺序); SW.Write(',');
                        SW.Write(展开[I].周期内行动顺序); SW.Write(',');
                        SW.Write(展开[I].周期内单日顺序); SW.Write(',');
                        SW.Write(展开[I].周期内阶段顺序); SW.Write(',');

                        SW.Write(展开[I].灵力变动.ToString("R", CultureInfo.InvariantCulture)); SW.Write(',');
                        SW.Write(展开[I].效用产生 ? "True" : "False"); SW.Write(',');
                        SW.WriteLine(展开[I].功效输出 ? "True" : "False");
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
                String 文件路径 = 获取加载路径(文件名);
                using (FileStream FS = new FileStream(文件路径, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (StreamReader SR = new StreamReader(FS, Encoding.UTF8, true))
                {
                    String 行, 表头 = SR.ReadLine();
                    List<展开结构> 输出 = new List<展开结构>();
                    while ((行 = SR.ReadLine()) != null)
                    {
                        if (行.Length == 0) continue;

                        String[] 列 = 行.Split(',');
                        输出.Add(new 展开结构(
                            解析整数(列[0]),

                            解析符号(列[1]),
                            解析整数(列[2]),

                            解析符号(列[3]),
                            解析整数(列[4]),
                            解析整数(列[5]),

                            解析符号(列[6]),
                            解析整数(列[7]),
                            解析整数(列[8]),
                            解析整数(列[9]),

                            解析符号(列[10]),
                            解析整数(列[11]),
                            解析整数(列[12]),
                            解析整数(列[13]),
                            解析整数(列[14]),

                            解析双精(列[15]),
                            解析布尔(列[16]),
                            解析布尔(列[17])
                            ));
                    }
                    return 输出.ToArray();
                }
            }
        }
    }
}
