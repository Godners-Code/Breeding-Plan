using BP;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;


namespace BP
{

    internal class Program
    {
        internal static class 辅助
        {
            internal static String 毫秒 (Int64 Begin, Int64 Done)
                => $"{(Done - Begin) / 10000F:###,000.000}ms";
            private static Int64 DT => DateTime.Now.Ticks;
            private static String S (Delegate A, Int64 Begin, Int64 Done)
                => $"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms";
            private static void 回显 (String 信息) { Debug.WriteLine(信息); Console.WriteLine(信息); }
            //internal static Object 计时执行 (Delegate D, params Object[] P)
            //{ Int64 B = DT; Object R = D.DynamicInvoke(P); Int64 F = DT; 回显(S(D, B, F)); return R; }
            internal static void 计时执行 (Action A)
            { Int64 B = DT; A(); Int64 F = DT; 回显(S(A, B, F)); }
            internal static TR 计时执行<TP, TR> (Func<TP, TR> F, TP P)
            { Int64 B = DT; TR R = F(P); Int64 D = DT; 回显(S(F, B, D)); return R; }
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
            internal static String 内存
            {
                get
                {
                    Process P = Process.GetCurrentProcess(); P.Refresh();
                    Double 私有 = P.PrivateMemorySize64 / 1048576D, 工作集 = P.WorkingSet64 / 1048576D,
                        提交 = P.PagedMemorySize64 / 1048576D, 托管 = GC.GetTotalMemory(false) / 1048576D;
                    return $"[私有]={私有:F2}, [工作集]={工作集:F2}, [提交]={提交:F2}, [托管]={托管:F2}";
                }
            }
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
            internal static Boolean Json合法 (String Json文本, out String 错误消息)
            {
                if (String.IsNullOrWhiteSpace(Json文本)) { 错误消息 = "空字串"; return false; }
                try { JsonDocument.Parse(Json文本); { 错误消息 = ""; return true; } }
                catch (JsonException E) { 错误消息 = E.Message; return false; }
            }
        }


        internal static void Main ()
        {
            辅助.计时执行(基本数据.初始化);
            辅助.计时执行(灵力.初始化);
            辅助.计时执行(灵媒.初始化);
            辅助.计时执行(府库.初始化);
            //灵媒.创始注灵者.保存();
            //府库类 X = 府库.初始府库;

            //辅助.显示数据表(府库.初始府库.数量表);

            Debug.WriteLine("======================");

            //府库类 X = 府库.加载(7004160); X.保存();
            //Debug.Write($"{DateTime.Now:mm:ss}  {X}");
            //for (Int32 I = 7004160 + 1440; I <= 7004160 + 552960; I += 1440)
            //{
            //    X = X.连续后推(I); X.保存(false, true);
            //    Debug.WriteLine($"{DateTime.Now:mm:ss}  {X}");
            //}
            //府库类 X = 辅助.计时执行(府库.加载, 7557120);  //7557120
            //府库类 X = 府库.加载(7557120);

        }
    }
}
