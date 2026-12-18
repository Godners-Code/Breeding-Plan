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

        private const Double 灵力输出系数 = 6.147D, 灵力输出指数 = 0.804D;
        private static Double 灵力输出 (Double 输入)
            => Math.Sign(输入) * 灵力输出系数 * Math.Pow(Math.Abs(输入), 灵力输出指数);

        private static Double 拟合 (Double 系数, Double 指数)
        {
            Double Delta, Force = 0, Nimbus = 0;
            for (Int32 I = 0; I < 基本数据.整合展开.Length; I++)
            {
                Delta = 基本数据.整合展开[I].灵力变动; Force += Delta;
                if (基本数据.整合展开[I].功效输出) Nimbus -= 灵力输出(Nimbus, 系数, 指数);
                Nimbus += Force;
            }
            return Nimbus;
        }

        internal static void Main ()
        {
            计时执行(基本数据.初始化);



        }
    }
}
