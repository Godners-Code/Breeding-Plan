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
        { 行动.初始化(); 单日.初始化(); 阶段.初始化(); 周期.初始化(); 展开.初始化(); }

        internal static void Main ()
        {

            //Process p = Process.GetCurrentProcess(); p.Refresh();
            //Debug.WriteLine($"工作集={p.WorkingSet64}, 私有={p.PrivateMemorySize64}, 虚拟={p.VirtualMemorySize64}, 峰值={p.PeakWorkingSet64}");
            初始化();

            //p.Refresh();
            //Debug.WriteLine($"工作集={p.WorkingSet64}, 私有={p.PrivateMemorySize64}, 虚拟={p.VirtualMemorySize64}, 峰值={p.PeakWorkingSet64}");


            Double W = 0; Int32 P;
            for (Int32 I = 0; I < 周期.整合.阶段序列.Length; I++)
            {
                for (Int32 J = 0; J < 周期.整合.阶段序列[I].单日序列.Length; J++)
                    W++;
            }
            Debug.WriteLine(W);
            W = 0;
            for (Int32 I = 0; I < 单日.突破.行动序列.Length; I++)
            { W += 单日.突破.行动序列[I].持续; }

            //for (Int32 I = 0; I < 行动.常规.持续; I++)
            //    Debug.WriteLine(行动.常规.灵力变动[I]);

            Debug.WriteLine(W);
            //Debug.WriteLine(全部对象类型.Length);
            W = 0;
            //foreach (单日结构 X in 单日.全部对象)
            //{
            //    W = 0;

            //    Debug.WriteLine($"{X.描述}={W}");
            //}
            //Debug.WriteLine(阶段.崇拜展开.Length/1440);
            //Debug.WriteLine(阶段.舒适展开.Length/1440);
            //Debug.WriteLine(阶段.空闲展开.Length/1440);
            P = 1;
            Debug.WriteLine($"{P:D6}");
            Debug.WriteLine(展开.整合.Length);
            Debug.WriteLine(Convert.ToChar(数据符号.整合));
            Debug.WriteLine($"{数据符号.整合}");
            Debug.WriteLine(展开.整合[300001].完整名称);
            Debug.WriteLine(展开.整合[300001]);

            Dictionary<Double, Int32> DDI = new Dictionary<Double, Int32>();
            foreach (展开结构 V in 展开.整合)
            {
                if (DDI.ContainsKey(V.灵力变动)) DDI[V.灵力变动] += 1;
                else DDI.Add(V.灵力变动, 1);
            }
            Debug.WriteLine($"灵力变动值 = {DDI.Count} 钟");
            //foreach (Double V in DDI.Keys)
            //    Debug.WriteLine($"[{V:00.0000}] = {DDI[V]}");
            Debug.WriteLine($"{DDI.Keys.Min()}\t{DDI.Values.Max()}");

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
