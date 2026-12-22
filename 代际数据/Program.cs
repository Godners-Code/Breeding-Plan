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

        


        internal static void Main ()
        {
            计时执行(基本数据.初始化);
            计时执行(灵力.初始化);
            计时执行(灵媒.初始化);
            //计时执行(灵力.全部保存);
            //计时执行(灵媒.保存全部类型);
            计时执行(灵媒.保存全部);
            //Debug.WriteLine(灵力.整合灵力输出[1758].灵力输出);




            灵媒注灵结构[] a = 灵媒.加载灵媒注灵("整合灵媒注灵.csv");
            Debug.WriteLine(a.Length);
            for (Int32 I = 0; I<2048;I++)
            {
                if (a[I].注入灵力 != 灵媒.整合灵媒注灵[I].注入灵力)
                    Debug.WriteLine($"{I}\t{a[I].注入灵力}\t{灵媒.整合灵媒注灵[I].注入灵力}");
            }

            //Double ma = a.Max(), mi = a.Min();
            //Debug.WriteLine($"{ma},{mi}");


                    //Debug.WriteLine(灵力.整合灵力输出[1804].灵力输出);

                    //灵力序列结构[] a = 灵力.加载灵力序列("整合灵力序列.csv");
                    //灵力输出结构[] b = 灵力.加载灵力输出("整合灵力输出.csv");

                    //Int32 ID = 296418;
                    //Debug.WriteLine(基本数据.整合展开[ID]);
                    //Debug.WriteLine(灵力.整合灵力序列[ID]);
                    //Debug.WriteLine(a[ID]);

                    //ID = 296419;
                    //Debug.WriteLine(基本数据.整合展开[ID]);
                    //Debug.WriteLine(灵力.整合灵力序列[ID]);
                    //Debug.WriteLine(a[ID]);

                    //Debug.WriteLine(灵力.整合灵力输出.Length);
                    //Debug.WriteLine(灵力.整合灵力输出[10]);
                    //Debug.WriteLine(b[10]);
        }
    }
}
