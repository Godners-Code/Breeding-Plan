using BP;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BP
{
    internal class Program
    {
        internal static class Q
        {
            internal static Int64 时标 => DateTime.Now.Ticks;
            internal static String 秒显 (Int64 V) => $"{V / 10000F:0,000,000.000}ms";
            private static String S (Delegate A, Int64 Begin, Int64 Done)
                => $"{A.Method.Name}\t{秒显(Done - Begin)}";
            internal static String 时显 => DateTime.Now.ToString("HH:mm:ss.fff");
            internal static void 计时执行 (Action A)
            { Int64 B = 时标; A(); Int64 F = 时标; 行内(S(A, B, F)); }
            internal static void 计时执行<T> (Action<T> A, T P)
            { Int64 B = 时标; A(P); Int64 F = 时标; 行内(S(A, B, F)); }
            internal static void 计时执行<T1, T2> (Action<T1, T2> A, T1 P1, T2 P2)
            { Int64 B = 时标; A(P1, P2); Int64 F = 时标; 行内(S(A, B, F)); }
            internal static TR 计时执行<TP, TR> (Func<TP, TR> F, TP P)
            { Int64 B = 时标; TR R = F(P); Int64 D = 时标; 行内(S(F, B, D)); return R; }
            internal static void 回显 (String 内容) { Debug.WriteLine(内容); Console.WriteLine(内容); }
            internal static void 续行 (String 内容) => 回显($"\t{内容}");
            internal static void 换行 (String 内容) => 回显($"\r\n{内容}");
            internal static void 结行 () => 回显(String.Empty);
            internal static void 行内 (String 内容) { Debug.Write(内容); Console.Write(内容); }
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
        static void Main ()
        {
            Q.计时执行(基本数据.初始化); Q.结行();
            Q.计时执行(代际数据.初始化); Q.结行();
        }
    }
}
