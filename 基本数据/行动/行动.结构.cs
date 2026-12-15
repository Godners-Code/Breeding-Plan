using System;

namespace BP
{
    partial class 行动
    {
        partial struct 行动结构
        {
            internal String 识别号 { get; }
            internal Int32 持续 { get; } // 分钟
            internal String 描述 { get; }
            internal Char 符号 { get; }
            internal 行动类型 类型 { get; }
            internal Double[] 灵力变动 { get; }  // Delta
            internal Boolean[] 效用产生 { get; } // Utility
            internal Boolean[] 功效输出 { get; } // Effect
            internal 行动结构 (String 识别号, Int32 持续, String 描述, Char 符号, 行动类型 类型,
                Double[] 灵力变动, Boolean[] 效用产生, Boolean[] 功效输出)
            {
                this.识别号 = 识别号; this.持续 = 持续; this.描述 = 描述; this.符号 = 符号; this.类型 = 类型;
                this.灵力变动 = 灵力变动; this.效用产生 = 效用产生; this.功效输出 = 功效输出;
            }
        }
    }
}
