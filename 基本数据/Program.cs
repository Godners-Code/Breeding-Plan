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
        private static void 初始化 ()
        { 行动.初始化(); 单日.初始化(); 阶段.初始化(); 周期.初始化(); 初始化全部类型(); }
        private static I基本数据[] 全部对象类型;
        private static void 初始化全部类型 ()
        {
            全部对象类型 = new I基本数据[17];
            for (Int32 I = 0; I < 10; I++) 全部对象类型[I + 00] = 行动.全部对象[I];
            for (Int32 I = 0; I < 03; I++) 全部对象类型[I + 10] = 单日.全部对象[I];
            for (Int32 I = 0; I < 03; I++) 全部对象类型[I + 13] = 阶段.全部对象[I];
            for (Int32 I = 0; I < 01; I++) 全部对象类型[I + 16] = 周期.全部对象[I];
        }
        internal static void Main ()
        {

            初始化();
            Double W = 0;
            for (Int32 I = 0; I < 周期.整合.阶段序列.Length; I++)
            {
                for (Int32 J = 0; J < 周期.整合.阶段序列[I].单日序列.Length; J++)
                    W++;
            }
            Debug.WriteLine(W);
            W = 0;
            for (Int32 I = 0; I < 单日.突破.行动序列.Length; I++)
            { W += 单日.突破.行动序列[I].持续; }

            for (Int32 I = 0; I < 行动.常规.持续; I++)
                Debug.WriteLine(行动.常规.灵力变动[I]);

            Debug.WriteLine(W);
            Debug.WriteLine(全部对象类型.Length);
            W = 0;
            foreach (单日结构 X in 单日.全部对象)
            {
                W = 0;
                
                Debug.WriteLine($"{X.描述}={W}");
            }

            Debug.WriteLine(W);
            //Console.ReadLine();
        }
        //private interface ccc
        //{
        //    String 识别号 { get; }
        //}
        //private readonly struct abc : ccc
        //{
        //    public String 识别号 { get; }
        //    internal abc(String a) { 识别号 = a; }
        //}
    }
}
