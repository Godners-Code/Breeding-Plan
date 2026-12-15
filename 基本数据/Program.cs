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
        private static void 初始化()
        { 行动.初始化(); 单日.初始化(); 阶段.初始化(); 周期.初始化(); }
        internal static void Main ()
        {
            //       internal static 单日结构 突破, 输送, 纵深;
            初始化();
            Int32 W = 0;
            for (Int32 I = 0; I < 周期.整合.阶段序列.Length; I++)
            {
                for (Int32 J = 0; J < 周期.整合.阶段序列[I].单日序列.Length; J++)
                    W++;
            }
            Debug.WriteLine(W);


            //Console.ReadLine();
        }
    }
}
