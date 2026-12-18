using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            Debug.WriteLine(基本数据.整合展开[223354]);
        }
    }
}
