using System;

namespace BP
{
    partial struct 展开结构
    {
        internal Int32 全局分钟顺序 { get; }

        public 数据符号 行动符号 { get; }
        internal Int32 行动内分钟顺序 { get; }

        internal 数据符号 单日符号 { get; }
        public Int32 单日内分钟顺序 { get; }
        internal Int32 单日内行动顺序 { get; }

        internal 数据符号 阶段符号 { get; }
        internal Int32 阶段内分钟顺序 { get; }
        internal Int32 阶段内行动顺序 { get; }
        internal Int32 阶段内单日顺序 { get; }

        internal 数据符号 周期符号 { get; }
        public Int32 周期内分钟顺序 { get; }
        internal Int32 周期内行动顺序 { get; }
        public Int32 周期内单日顺序 { get; }
        internal Int32 周期内阶段顺序 { get; }

        public Double 灵力变动 { get; }  // Delta
        public Boolean 效用产生 { get; } // Utility
        public Boolean 功效输出 { get; } // Effect

        internal 行动参数 参数 => 展开描述.参数(this);

        public String Name => 展开描述.完整名称(this);
        public override String ToString () => 展开描述.ToString(this);
        public String Value => 展开描述.完整参数(this);
        public String Json => 展开描述.Json(this);
    }
}
