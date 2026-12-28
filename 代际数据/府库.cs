using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BP
{
    internal partial class 府库类 : I数据描述 
    {
        private readonly partial struct 计算 { }
    }
    internal readonly partial struct 府库数量结构 : I数据描述 { }
    internal static partial class 府库
    {
        private static partial class 持久 { }

        //internal static Double 灵媒发射 (Double 注灵灵力, Double 辅灵灵力)
        //    => Math.Pow(注灵灵力, 灵媒.注灵发射指数) * Math.Pow(辅灵灵力, 1D - 灵媒.注灵发射指数);




        internal static 府库类 初始府库;


        internal static void 初始化 ()
        { 初始府库 = new 府库类(0, new List<灵媒结构> { 灵媒.创始注灵者 }); }


    }

}
