using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace BP
{
    internal class Program
    {
        private static void 初始化 ()
        { 行动.初始化(); 单日.初始化(); 阶段.初始化(); 周期.初始化(); 展开.初始化(); }
        private static String 细时间 => DateTime.Now.ToString("HH.mm.ss.ffffff");
        private static Int64 刻时间 => DateTime.Now.Ticks;
        private static void 显示间隔 (Int64 起, Int64 止) => Debug.WriteLine($"{(止 - 起) / 10000F:###,000.000}ms");

        private static void 计时执行(Action A)
        {
            Int64 Begin = DateTime.Now.Ticks; A(); Int64 Done = DateTime.Now.Ticks;
            Debug.WriteLine($"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms");
        }
        private static void 计时执行<T>(Action<T> A, T Arg)
        {
            Int64 Begin = DateTime.Now.Ticks; A(Arg); Int64 Done = DateTime.Now.Ticks;
            Debug.WriteLine($"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms");
        }
        internal static void Main ()
        { 
            计时执行(初始化);
            计时执行(展开.全部保存);
            Debug.WriteLine(展开.整合[33558]);
            Int64 B = DateTime.Now.Ticks;
            展开结构[] tmp = 展开.加载("整合展开.csv");
            Int64 E = DateTime.Now.Ticks; 显示间隔(B, E);
            Int32 Y = 0;
            for (Int32 I = 0; I < tmp.Length; I++)
            {
                if (tmp[I].功效输出 != 展开.整合[I].功效输出) throw new Exception($"{I}行,{tmp[I].功效输出},{展开.整合[I].功效输出}");
                else Y++;
            }
            Debug.WriteLine(Y);
            Debug.WriteLine(AppDomain.CurrentDomain.BaseDirectory);
            Debug.WriteLine(周期.整合.Value);
            Debug.WriteLine(展开.整合[33558].Value);

            //B = 刻时间;
            //展开.持久化.保存CSV(展开.突破);
            //展开.持久.全部保存();
            //计时执行(展开.持久.保存, 展开.突破);
            //计时执行(展开.持久.保存, 展开.输送);
            //计时执行(展开.持久.保存, 展开.纵深);
            //计时执行(展开.持久.保存, 展开.崇拜);
            //计时执行(展开.持久.保存, 展开.舒适);
            //计时执行(展开.持久.保存, 展开.空闲);
            //计时执行(展开.持久.保存, 展开.整合); 
            //E = 刻时间; 显示间隔(B, E);



                    //展开结构[] abc = 展开.持久化.读取展开(@"D:\MyRepo\扩增计划\持久数据\纵深展开.dat");
                    //Debug.WriteLine(abc.Length);
                    //Debug.WriteLine(abc[30]);
                    //Debug.WriteLine(sizeof(展开结构));

                    //展开结构[] 突破展开 = 单日.展开(单日.突破);
                    //for (Int32 I = 0; I < 单日.突破展开.Length; I++)
                    //    Debug.WriteLine(单日.突破展开[I].灵力变动);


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
