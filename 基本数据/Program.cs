using System;

namespace BP
{
    internal class Program
    {
        internal static void 初始化 () { 行动.初始化(); 单日.初始化(); 阶段.初始化(); 周期.初始化(); 展开.初始化(); }
        private static void 计时执行 (Action A)
        {
            Int64 Begin = DateTime.Now.Ticks; A(); Int64 Done = DateTime.Now.Ticks;
            Console.WriteLine($"{A.Method.Name}\t{(Done - Begin) / 10000F:###,000.000}ms");
        }
        internal static void Main () { 计时执行(初始化); 计时执行(展开.全部保存); Console.ReadKey(); }
    }
}
