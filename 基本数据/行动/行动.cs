namespace BP
{
    internal static partial class 行动
    {

        internal readonly partial struct 行动结构 { };
        private static partial class 常规值 { }
        private static partial class 特种值 { }
        private static partial class 补给值 { }


        internal static 行动结构 常规, 特种, 初始, 缓冲, 终结;


        internal static void 初始化 ()
        {
            常规 = new 行动结构("E0", 90, "Usual", 'U', 行动类型.执行,
                常规值.灵力变动, 常规值.效用产生, 常规值.功效输出);
            特种 = new 行动结构("E1", 180, "Exciting", 'C', 行动类型.执行,
                特种值.灵力变动, 特种值.效用产生, 特种值.功效输出);
            初始 = new 行动结构("S2", 60, "Breakfast", 'B', 行动类型.补给,
                补给值.灵力变动, 补给值.效用产生, 补给值.功效输出);
            缓冲 = new 行动结构("S3", 60, "Lunch", 'L', 行动类型.补给,
                补给值.灵力变动, 补给值.效用产生, 补给值.功效输出);
            终结 = new 行动结构("S5", 60, "Dinner", 'D', 行动类型.补给,
                补给值.灵力变动, 补给值.效用产生, 补给值.功效输出);


        }
    }
}


/*
 internal S行动(String 识别号, Int32 持续, String 描述, Char 符号, 行动类型 类型, 
            Double[] 灵力变动, Boolean[] 效用产生, Boolean[] 功效输出)
*/