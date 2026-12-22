using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BP;

namespace BP
{
    internal class Program
    {
        private static void 计时执行 (Action A)
        {
            Int64 Begin = DateTime.Now.Ticks; A(); Int64 Done = DateTime.Now.Ticks;
            Console.WriteLine($"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms");
            Debug.WriteLine($"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms");
        }


        const Decimal Import = 11708.542589492M;

        internal static void Main ()
        {
            计时执行(基本数据.初始化);
            计时执行(灵力.初始化);
            计时执行(灵媒.初始化);
            计时执行(灵力.全部保存);            
            计时执行(灵媒.全部保存);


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
