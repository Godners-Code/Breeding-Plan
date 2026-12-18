using System;

namespace BP
{
    partial struct 灵力序列结构
    {
        internal Int32 周期内分钟顺序 { get; }
        internal Int32 周期内单日顺序 { get; }
        internal Int32 单日内分钟顺序 { get; }
        internal 数据符号 行动符号 { get; }
        internal Double 灵力变动 { get; }  // Delta
        internal Boolean 效用产生 { get; } // Utility
        internal Boolean 功效输出 { get; } // Effect
        internal Double 灵力注入 { get; }  // Force
        internal Double 灵力留存 { get; }  // Nimbus
        internal Double 灵力输出 { get; }  // Export
        internal 灵力序列结构 (Int32 周期内分钟顺序, Int32 周期内单日顺序, Int32 单日内分钟顺序,
            数据符号 行动符号, Double 灵力变动, Boolean 效用产生, Boolean 功效输出,
            Double 灵力注入, Double 灵力留存, Double 灵力输出)
        {
            this.周期内分钟顺序 = 周期内分钟顺序; this.周期内单日顺序 = 周期内单日顺序;
            this.单日内分钟顺序 = 单日内分钟顺序; this.行动符号 = 行动符号;
            this.灵力变动 = 灵力变动; this.效用产生 = 效用产生; this.功效输出 = 功效输出;
            this.灵力注入 = 灵力注入; this.灵力留存 = 灵力留存; this.灵力输出 = 灵力输出;
        }
        public String 完整名称 => 灵力序列描述.完整名称(this);
        public String Value => 灵力序列描述.Value(this);
        public override String ToString () => 灵力序列描述.ToString(this);
    }
}
