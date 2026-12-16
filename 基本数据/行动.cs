using System;
using System.Linq;

namespace BP
{
    internal readonly partial struct 行动结构 { };
    internal sealed partial class 行动参数 : Tuple<Double, Boolean, Boolean> { };
    internal static partial class 行动
    {
        private static partial class 序列
        {
            private static Int32[] 序号 (Int32 数量) => Enumerable.Range(0, 数量).ToArray();
        }
        internal static 行动结构 常规, 特种, 初始, 缓冲, 终结, 普通, 强化, 一般, 加强, 扩展;
        internal static void 初始化 ()
        {
            常规 = new 行动结构("E0", "Usual", 数据符号.常规, 数据类型.执行, 序列.常规);
            特种 = new 行动结构("E1", "Exciting", 数据符号.特种, 数据类型.执行, 序列.特种);
            初始 = new 行动结构("S2", "Breakfast", 数据符号.初始, 数据类型.补给, 序列.补给);
            缓冲 = new 行动结构("S3", "Lunch", 数据符号.缓冲, 数据类型.补给, 序列.补给);
            终结 = new 行动结构("S4", "Dinner", 数据符号.终结, 数据类型.补给, 序列.补给);
            普通 = new 行动结构("A5", "Sleep", 数据符号.普通, 数据类型.集结, 序列.普通);
            强化 = new 行动结构("A6", "Asleep", 数据符号.强化, 数据类型.集结, 序列.强化);
            一般 = new 行动结构("W7", "Rest", 数据符号.一般, 数据类型.作业, 序列.一般);
            加强 = new 行动结构("W8", "Regain", 数据符号.加强, 数据类型.作业, 序列.加强);
            扩展 = new 行动结构("W9", "Recover", 数据符号.扩展, 数据类型.作业, 序列.扩展);
        }
    }
}
