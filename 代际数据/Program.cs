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


        internal static void Main ()
        {
            Q.计时执行(基本数据.初始化); Q.结行();
            Q.计时执行(代际数据.初始化); Q.结行();

            //灵媒.创始注灵者.保存();
            //府库类 X = 府库.初始府库;

            //辅助.显示数据表(府库.初始府库.数量表);



            //  计算一周期
            Q.回显("======================");
            //   7004160                                [00]
            //   7557120   8110080   8663040   9216000  [04]
            //   9768960  10321920  10874880  11427840  [08]
            //  11980800  12533760  13086720  13639680  [12]
            //  14192640  14745600  15298560  15851520  [16]

            Int32 起始时点 = 13639680; Int64 Begin, Done, Load, Calc, Save;

            Begin = Q.时标;
            Q.回显($"{Q.时显} 开始加载 {起始时点}\t{Q.内存}"); 
            Q.行内("000/000\t"); 府库类 X = Q.计时执行(府库.加载, 起始时点); Q.续行($"{X}");
            Done = Q.时标; Load = Done - Begin; Q.回显($"{Q.时显}\t{Q.内存}");


            Begin = Q.时标;
            List<府库类> XS = new List<府库类>();
            for (Int32 I = 起始时点; I <= 起始时点 + 552960; I += 1440)
            {
                Q.行内($"{(I - 起始时点) / 1440:000}/384\t");
                X = Q.计时执行(X.连续后推, I); XS.Add(X); Q.续行($"{X}");
                if (I % (1440 * 16) == 0) Q.回显($"{Q.时显}\t{Q.内存}");
            }
            Done = Q.时标; Calc = Done - Begin;

            Begin = Q.时标;
            Q.回显($"{Q.时显} 保存府库 {起始时点}\t{Q.内存}"); 
            Q.行内("000/000\t"); Q.计时执行(XS[0].保存, false, true); Q.续行($"\t000/384");
            for (Int32 I = 1; I < XS.Count; I++)
            {
                Q.行内($"{I:000}/384\t"); 
                Q.计时执行(XS[I].保存, false, false); Q.结行();
                if (I % 16 == 0) Q.回显($"{Q.时显}\t{Q.内存}");
            }
            Q.回显($"{Q.时显} 保存灵媒 {起始时点}\t{Q.内存}");
            Q.行内("000/000\t"); Q.计时执行(XS[XS.Count - 1].保存, false, true);
            Done = Q.时标; Save = Done - Begin;

            Q.回显($"加载总耗时\t{Q.秒显(Load)}");
            Q.回显($"计算总耗时\t{Q.秒显(Calc)}");
            Q.回显($"保存总耗时\t{Q.秒显(Save)}");

        }
    }
}
/*
 # PowerShell 打包灵媒数据

 $MinID = 23314  # 设置最小灵媒序号
 $Gener = 0      # 设置代际
 
 # 进入灵媒数据文件夹
 Set-Location -Path .\灵媒数据  

 # 筛选json文件
                            
 $Files = Get-ChildItem -Path "灵媒-*-$($Gener).json" |
     Where-Object { $Parts = $_.Name -split '-'; [Int32]$Parts[1] -gt $MinID }

 # 统计筛选信息
 $Measure = $Files | ForEach-Object { [Int32]($_.name -split '-')[1] } | Measure-Object -Maximum
 

 # 生成压缩包文件名
 $ZipName = "灵媒-$($Measure.Minimum)_$($Measure.Maximum)-$($Gener).zip"

 # 打包文件
 Compress-Archive -Path $Files.FullName -DestinationPath $ZipName -CompressionLevel Optimal 

 # 回显信息
 $ZipFile = Get-Item -Path $ZipName
 "Range: $($Measure.Minimum) - $($Measure.Maximum) ($($Measure.Count))"
 "ZipFile: $($ZipFile.Name) ($($ZipFile.Length) Bytes)"
*/