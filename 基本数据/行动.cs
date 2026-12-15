using System;
using System.Linq;

namespace BP
{
    internal readonly partial struct 行动结构 { };
    internal static partial class 行动
    {
        private static partial class 序列
        {
            private static Int32[] 序号 (Int32 数量) => Enumerable.Range(0, 数量).ToArray();
        }
        internal static 行动结构 常规, 特种, 初始, 缓冲, 终结, 普通, 强化, 一般, 加强, 扩展;
        internal static 行动结构[] 全部对象 => new 行动结构[10]
        { 常规, 特种, 初始, 缓冲, 终结, 普通, 强化, 一般, 加强, 扩展 };
        internal static void 初始化 ()
        {
            常规 = new 行动结构("E0", "Usual", 'U', 数据类型.执行, 序列.常规);
            特种 = new 行动结构("E1", "Exciting", 'E', 数据类型.执行, 序列.特种);
            初始 = new 行动结构("S2", "Breakfast", 'B', 数据类型.补给, 序列.补给);
            缓冲 = new 行动结构("S3", "Lunch", 'L', 数据类型.补给, 序列.补给);
            终结 = new 行动结构("S4", "Dinner", 'D', 数据类型.补给, 序列.补给);
            普通 = new 行动结构("A5", "Sleep", 'S', 数据类型.集结, 序列.普通);
            强化 = new 行动结构("A6", "Asleep", 'A', 数据类型.集结, 序列.强化);
            一般 = new 行动结构("W7", "Rest", 'R', 数据类型.作业, 序列.一般);
            加强 = new 行动结构("W8", "Regain", 'G', 数据类型.作业, 序列.加强);
            扩展 = new 行动结构("W9", "Recover", 'V', 数据类型.作业, 序列.扩展);
        }
    }
}
