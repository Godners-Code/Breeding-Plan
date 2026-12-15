using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;


namespace BP
{
    internal class Program
    {
        internal static void Main ()
        {
            //       internal static 单日结构 突破, 输送, 纵深;
            行动.初始化(); 单日.初始化();
            Int32 W = 0;
            foreach (行动结构 A in 单日.输送.行动序列)
                W += A.持续;
            Debug.WriteLine(W);
            foreach (行动结构 A in 单日.纵深.行动序列)
                W += A.持续;
            Debug.WriteLine(W);



            //Console.ReadLine();
        }
    }
}
