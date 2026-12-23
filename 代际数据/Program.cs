using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BP;
using System.Data;

namespace BP
{

    internal class Program
    {
        internal static class 辅助
        {
            internal static void 计时执行 (Action A)
            {
                Int64 Begin = DateTime.Now.Ticks; A(); Int64 Done = DateTime.Now.Ticks;
                Console.WriteLine($"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms");
                Debug.WriteLine($"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms");
            }
            private static Int32 字宽 (Char 字)
                => (字 >= 0x1100 && 字 <= 0x115F)   // 韩文字母 Jamo
                || (字 == 0x2329 || 字 == 0x232A)
                || (字 >= 0x2E80 && 字 <= 0x303E)   // CJK 部首、康熙部首、CJK 符号和标点
                || (字 >= 0x3041 && 字 <= 0x33FF)   // 平假名、片假名、注音、CJK 兼容
                || (字 >= 0x3400 && 字 <= 0x4DBF)   // CJK 扩展 A
                || (字 >= 0x4E00 && 字 <= 0x9FFF)   // CJK 统一表意
                || (字 >= 0xA000 && 字 <= 0xA4CF)   // 彝文
                || (字 >= 0xAC00 && 字 <= 0xD7A3)   // 韩文音节
                || (字 >= 0xF900 && 字 <= 0xFAFF)   // CJK 兼容表意
                || (字 >= 0xFE10 && 字 <= 0xFE19)   // 竖排标点
                || (字 >= 0xFE30 && 字 <= 0xFE6F)   // CJK 兼容形式
                || (字 >= 0xFF00 && 字 <= 0xFF60)   // 全角 ASCII（含全角标点）
                || (字 >= 0xFFE0 && 字 <= 0xFFE6)   // 全角符号
                ? 2 : 1;            
            private static Int32 字串宽 (Object 字串) 
                => 字串.ToString().Sum(字宽);
            private static String 加宽 (Object 字串, Int32 整宽)
                => $"{String.Empty.PadLeft(整宽 - 字串宽(字串))}{字串} ";
            private static void WriteLine (String 内容)
            { Debug.WriteLine(内容); Console.WriteLine(内容); }
            internal static void 显示数据表 (DataTable 表)
            {
                Int32[] 列宽 = new Int32[表.Columns.Count];
                for (Int32 列号 = 0; 列号 < 表.Columns.Count; 列号++)
                    列宽[列号] = 字串宽(表.Columns[列号].ColumnName);

                for (Int32 行号 = 0; 行号 < 表.Rows.Count; 行号++)
                    for (Int32 列号 = 0; 列号 < 表.Columns.Count; 列号++)
                        列宽[列号] = Math.Max(列宽[列号], 字串宽(表.Rows[行号][列号]));

                Int32 总宽 = 列宽.Sum() + 表.Columns.Count - 1, 题宽 = 字串宽(表.TableName);

                String 左题 = String.Empty.PadLeft((总宽 - 题宽) / 2),
                右题 = String.Empty.PadLeft(总宽 - 题宽 - 左题.Length);
                WriteLine($"{左题}{表.TableName}{右题}");
                WriteLine(String.Empty.PadLeft(总宽, '='));

                StringBuilder 输出 = new StringBuilder();
                for (Int32 列号 = 0; 列号 < 表.Columns.Count; 列号++)
                    输出.Append(加宽(表.Columns[列号].ColumnName, 列宽[列号]));
                WriteLine(输出.ToString().Trim());

                for (Int32 行号 = 0; 行号 < 表.Rows.Count; 行号++)
                {
                    输出.Clear();
                    for (Int32 列号 = 0; 列号 < 表.Columns.Count; 列号++)
                        输出.Append($"{加宽(表.Rows[行号][列号], 列宽[列号])}");
                    WriteLine(输出.ToString().Trim());
                }
            }
        }


        internal static void Main ()
        {
            辅助.计时执行(基本数据.初始化);
            辅助.计时执行(灵力.初始化);
            辅助.计时执行(灵媒.初始化);
            辅助.计时执行(府库.初始化);
            
            foreach (灵媒类型结构 V in 灵媒.灵媒类型组)
            {
                Debug.WriteLine($"{V.级别}\t{V.产出持续.单日}");
            }

            辅助.显示数据表(府库.初始府库.数量表);
            //计时执行(灵力.全部保存);            
            //计时执行(灵媒.全部保存);
            
            
            //Debug.WriteLine("Delta\tAvgNimbus\tUP\tDOWN\tUpRange\tDownRange");

            //for (Decimal Delta = 0.4920626068M; Delta <= 0.4920626070M; Delta += 0.00000000001M)
            //{
            //    //Double TotalNimbus = 0, UpedNimbus = 0, DownedNimbus = 0; Int32 Uped = 0, Downed = 0;
            //    List<Decimal> All = new List<Decimal>(),
            //        Upped = new List<Decimal>(),
            //        Downed = new List<Decimal>();
            //    for (Int32 I = 0; I < Total; I++)                
            //    {
            //        Decimal Nimbus = (Decimal)灵力.整合灵力输出[I].灵力输出;
            //        Decimal NewNimbus = (Decimal)(Math.Pow((Double)Nimbus, (Double)Delta) 
            //            * Math.Pow((Double)Import, 1 - (Double)Delta));
            //        All.Add(NewNimbus);
            //        if (NewNimbus > Import) Upped.Add(NewNimbus); else Downed.Add(NewNimbus);
            //    }

            //    Decimal UpRange = Upped.Average() - All.Average();
            //    Decimal DownRange = Downed.Average() - All.Average();


            //    Debug.WriteLine($"{Delta:F16}\t{All.Average():F16}\t{Upped.Count}\t{Downed.Count}\t" +
            //        $"{UpRange:F4}\t{DownRange:F4}");
            //}




            //灵媒注灵结构[] a = 灵媒.加载灵媒注灵("整合灵媒注灵.csv");
            //Debug.WriteLine(a.Length);
            //for (Int32 I = 0; I<2048;I++)
            //{
            //    if (a[I].注入灵力 != 灵媒.整合灵媒注灵[I].注入灵力)
            //        Debug.WriteLine($"{I}\t{a[I].注入灵力}\t{灵媒.整合灵媒注灵[I].注入灵力}");
            //}

        }
    }
}
