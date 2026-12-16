using System;

namespace BP
{
    internal readonly partial struct 展开结构
    {
        internal Int32 全局分钟顺序 { get; }

        internal Char 行动符号 { get; }
        internal Int32 行动内分钟顺序 { get; }

        internal Char 单日符号 { get; }
        internal Int32 单日内分钟顺序 { get; }
        internal Int32 单日内行动顺序 { get; }

        internal Char 阶段符号 { get; }
        internal Int32 阶段内分钟顺序 { get; }
        internal Int32 阶段内行动顺序 { get; }
        internal Int32 阶段内单日顺序 { get; }

        internal Char 周期符号 { get; }
        internal Int32 周期内分钟顺序 { get; }
        internal Int32 周期内行动顺序 { get; }
        internal Int32 周期内单日顺序 { get; }
        internal Int32 周期内阶段顺序 { get; }

        internal Double 灵力变动 { get; }  // Delta
        internal Boolean 效用产生 { get; } // Utility
        internal Boolean 功效输出 { get; } // Effect

        internal 行动参数 参数 { get; }
    }
}
