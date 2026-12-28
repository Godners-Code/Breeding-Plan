using System;

namespace BP
{
    partial struct 灵力输出结构
    {
        internal Int32 周期内分钟顺序 { get; }
        internal Int32 周期内单日顺序 { get; }
        internal Int32 单日内分钟顺序 { get; }
        internal Int32 周期内输出顺序 { get; }
        internal Double 灵力输出 { get; }
        internal 灵力输出结构 (Int32 周期内分钟顺序, Int32 周期内单日顺序, Int32 单日内分钟顺序,
            Int32 周期内输出顺序, Double 灵力输出)
        {
            this.周期内分钟顺序 = 周期内分钟顺序; this.周期内单日顺序 = 周期内单日顺序;
            this.单日内分钟顺序 = 单日内分钟顺序; this.周期内输出顺序 = 周期内输出顺序;
            this.灵力输出 = 灵力输出;
        }
        public String Name
            => $"{周期内分钟顺序}:{周期内单日顺序}-{单日内分钟顺序}|{周期内输出顺序}";
        public String Value
            => $"{灵力输出:F4}";
        public override String ToString ()
            => $"[{Name}] = {{ {Value} }}";
        public String Json
            => $"{{ \"周期内分钟顺序\": {周期内分钟顺序}, \"周期内单日顺序\": {周期内单日顺序}, " +
            $"\"单日内分钟顺序\": {单日内分钟顺序}, \"周期内输出顺序\": {周期内输出顺序}, " +
            $"\"灵力输出\": {灵力输出} }}";
    }
}
