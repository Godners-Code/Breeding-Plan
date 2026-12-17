using System;
using System.Text;

namespace BP
{
    partial struct 行动结构 : I基本数据, I数据描述
    {
        public String 识别号 { get; }
        public Int32 持续 { get; } // 分钟
        public String 描述 { get; }
        public 数据符号 符号 { get; }
        public 数据类型 类型 { get; }
        public String 完整名称 => $"{符号}{类型}";
        public override String ToString ()
            => $"[{识别号}-{Convert.ToChar(符号)}] {完整名称} {持续} Steps ({描述})。";
        public String Value
        {
            get
            {
                StringBuilder 灵力 = new StringBuilder("灵力变动=[");
                StringBuilder 效用 = new StringBuilder("效用产生=[");
                StringBuilder 功效 = new StringBuilder("功效输出=[");
                for (Int32 I = 0; I < 持续; I++)
                {
                    灵力.Append($"{灵力变动[I]:00.0000},");
                    效用.Append($"{效用产生[I]},");
                    功效.Append($"{功效输出[I]},");
                }
                return $"{灵力.ToString().Trim(',')}],{效用.ToString().Trim(',')}],{功效.ToString().Trim(',')}]";
            }
        }
        internal Double[] 灵力变动 { get; }  // Delta
        internal Boolean[] 效用产生 { get; } // Utility
        internal Boolean[] 功效输出 { get; } // Effect
        internal 行动参数[] 参数序列 { get; }
        internal 行动结构 (String 识别号, String 描述, 数据符号 符号, 数据类型 类型, 行动参数[] 参数序列)
        {
            this.识别号 = 识别号; 持续 = 参数序列.Length; this.描述 = 描述; this.符号 = 符号; this.参数序列 = 参数序列;
            this.类型 = 类型; 灵力变动 = 灵力参数(参数序列); 效用产生 = 效用参数(参数序列); 功效输出 = 功效参数(参数序列);
        }
        private static Double[] 灵力参数 (行动参数[] VS) => Array.ConvertAll(VS, V => V.灵力变动);
        private static Boolean[] 效用参数 (行动参数[] VS) => Array.ConvertAll(VS, V => V.效用产生);
        private static Boolean[] 功效参数 (行动参数[] VS) => Array.ConvertAll(VS, V => V.功效输出);
    }
}
