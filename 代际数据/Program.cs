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
using System.Runtime.InteropServices.ComTypes;


namespace BP
{

    internal class Program
    {
        internal static class 辅助
        {
            private static Int64 DT => DateTime.Now.Ticks;
            private static String S (Delegate A, Int64 Begin, Int64 Done)
                => $"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms";
            internal static void 计时执行 (Action A)
            { Int64 B = DT; A(); Int64 F = DT; 回显(S(A, B, F)); }
            internal static void 计时执行<T1, T2> (Action<T1, T2> A, T1 P1, T2 P2)
            { Int64 B = DT; A(P1, P2); Int64 F = DT; 回显(S(A, B, F)); }
            internal static TR 计时执行<TP, TR> (Func<TP, TR> F, TP P)
            { Int64 B = DT; TR R = F(P); Int64 D = DT; 回显(S(F, B, D)); return R; }
            internal static void 回显 (String 内容) { Debug.WriteLine(内容); Console.WriteLine(内容); }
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
            internal static void 显示数据表 (DataTable T)
            {
                Int32 TC = T.Columns.Count;
                StringBuilder SB = new StringBuilder(); SB.AppendLine(T.TableName);
                for (Int32 C = 0; C < TC;) SB.Append($"{T.Columns[C++]}\t"); SB.AppendLine();
                for (Int32 R = 0; R < T.Rows.Count; R++)
                { for (Int32 C = 0; C < TC;) SB.Append($"{T.Rows[R][C++]}\t"); SB.AppendLine(); }
                回显(SB.ToString());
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
            辅助.计时执行(代际数据.初始化);
            //辅助.计时执行(灵力.初始化);
            //辅助.计时执行(灵媒.初始化);
            //辅助.计时执行(府库.初始化);
            //灵媒.创始注灵者.保存();
            //府库类 X = 府库.初始府库;

            //辅助.显示数据表(府库.初始府库.数量表);

            Debug.WriteLine("======================");

            //计算一年
            Int32 起始时点 = 10321920;
            //  7004160   7557120   8110080   8663040   9216000
            //  9768960  10321920  10874880  11427840  11980800
            府库类 X = 辅助.计时执行(府库.加载, 起始时点);
            Debug.WriteLine($"{X}\t{辅助.内存}");
            Int64 Begin = DateTime.Now.Ticks;

            for (Int32 I = 起始时点; I <= 起始时点 + 552960; I += 1440)
            {
                X = 辅助.计时执行(X.连续后推, I); 辅助.计时执行(X.保存, false, true);
                辅助.回显($"{X}\t{辅助.内存}");
            }

            Int64 Done = DateTime.Now.Ticks;
            String S =  $"后退总耗时\t{(Done - Begin) / 10000F:###,000.000}ms";
            辅助.回显(S);
        }
    }
}
