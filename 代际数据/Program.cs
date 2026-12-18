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
            Debug.WriteLine($"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms");
        }




        internal static void Main ()
        {
            计时执行(基本数据.初始化);
            计时执行(灵力.初始化);

            Int32 ID = 296418;
            Debug.WriteLine(基本数据.整合展开[ID]);
            Debug.WriteLine(灵力.整合灵力序列[ID]);

            ID = 296419;
            Debug.WriteLine(基本数据.整合展开[ID]);
            Debug.WriteLine(灵力.整合灵力序列[ID]);
        }
    }
}
