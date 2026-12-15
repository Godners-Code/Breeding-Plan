using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial struct 行动结构 : I基本数据
    {
        public String 识别号 { get; }
        public Int32 持续 { get; } // 分钟
        public String 描述 { get; }
        public Char 符号 { get; }
        public 数据类型 类型 { get; }
        internal Double[] 灵力变动 { get; }  // Delta
        internal Boolean[] 效用产生 { get; } // Utility
        internal Boolean[] 功效输出 { get; } // Effect
        internal 行动结构 (String 识别号, String 描述, Char 符号, 数据类型 类型, 行动参数[] 参数序列)
        {
            this.识别号 = 识别号; 持续 = 参数序列.Length; this.描述 = 描述; this.符号 = 符号;
            this.类型 = 类型; 灵力变动 = Item1(参数序列); 效用产生 = Item2(参数序列); 功效输出 = Item3(参数序列);
        }
        private static Double[] Item1 (行动参数[] VS) => Array.ConvertAll(VS, V => V.Item1);
        private static Boolean[] Item2 (行动参数[] VS) => Array.ConvertAll(VS, V => V.Item2);
        private static Boolean[] Item3 (行动参数[] VS) => Array.ConvertAll(VS, V => V.Item3);
    }
}
