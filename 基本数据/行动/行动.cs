namespace BP
{
    internal readonly partial struct 行动结构 { };
    internal static partial class 行动
    {
        private static partial class 常规序列 { }
        private static partial class 特种序列 { }
        private static partial class 补给序列 { }
        private static partial class 普通序列 { }
        private static partial class 强化序列 { }
        private static partial class 一般序列 { }
        private static partial class 加强序列 { }
        private static partial class 扩展序列 { }
        internal static 行动结构 常规, 特种, 初始, 缓冲, 终结, 普通, 强化, 一般, 加强, 扩展;
        private static 行动结构[] 行动组 = new 行动结构[10]
        { 常规, 特种, 初始, 缓冲, 终结, 普通, 强化, 一般, 加强, 扩展 };
        internal static void 初始化 ()
        {
            常规 = new 行动结构("E0", 90, "Usual", 'U', 行动类型.执行,
                常规序列.灵力变动, 常规序列.效用产生, 常规序列.功效输出);
            特种 = new 行动结构("E1", 180, "Exciting", 'E', 行动类型.执行,
                特种序列.灵力变动, 特种序列.效用产生, 特种序列.功效输出);
            初始 = new 行动结构("S2", 60, "Breakfast", 'B', 行动类型.补给,
                补给序列.灵力变动, 补给序列.效用产生, 补给序列.功效输出);
            缓冲 = new 行动结构("S3", 60, "Lunch", 'L', 行动类型.补给,
                补给序列.灵力变动, 补给序列.效用产生, 补给序列.功效输出);
            终结 = new 行动结构("S4", 60, "Dinner", 'D', 行动类型.补给,
                补给序列.灵力变动, 补给序列.效用产生, 补给序列.功效输出);
            普通 = new 行动结构("A5", 360, "Sleep", 'S', 行动类型.集结,
                普通序列.灵力变动, 普通序列.效用产生, 普通序列.功效输出);
            强化 = new 行动结构("A6", 630, "Asleep", 'A', 行动类型.集结,
                强化序列.灵力变动, 强化序列.效用产生, 强化序列.功效输出);
            一般 = new 行动结构("W7", 120, "Rest", 'R', 行动类型.作业,
                一般序列.灵力变动, 一般序列.效用产生, 一般序列.功效输出);
            加强 = new 行动结构("W8", 150, "Regain", 'G', 行动类型.作业,
                加强序列.灵力变动, 加强序列.效用产生, 加强序列.功效输出);
            扩展 = new 行动结构("W9", 240, "Recover", 'V', 行动类型.作业,
                扩展序列.灵力变动, 扩展序列.效用产生, 扩展序列.功效输出);
        }
    }
}
