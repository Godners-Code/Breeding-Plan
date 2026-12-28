using System;

namespace BP
{
    partial struct 灵媒注灵结构
    {
        internal Int32 周期内分钟顺序 { get; }
        internal Int32 周期内输出顺序 { get; }
        internal Double 注入灵力 { get; }
        internal 灵媒级别 级别 { get; }
        internal 育灵类型 育灵 { get; }
        internal 灵媒注灵结构 (Int32 周期内分钟顺序, Int32 周期内输出顺序, Double 注入灵力,
            灵媒级别 级别, 育灵类型 育灵)
        {
            this.周期内分钟顺序 = 周期内分钟顺序; this.周期内输出顺序 = 周期内输出顺序;
            this.注入灵力 = 注入灵力; this.级别 = 级别; this.育灵 = 育灵;
        }
        internal static 灵媒注灵结构 Null
            => new 灵媒注灵结构(0, 0, 0, 灵媒级别.Null, 育灵类型.注灵者);
        public String Name
            => $"{周期内分钟顺序}-{周期内输出顺序}";
        public String Value
            => $"{级别} - {育灵} - {注入灵力:F4}";
        public override string ToString ()
            => $"[{Name}] = {{ {Value} }}";
        public String Json
            => $"{{ \"周期内分钟顺序\": {周期内分钟顺序}, \"周期内输出顺序\": {周期内输出顺序}, " +
            $"\"注入灵力\": {注入灵力}, \"灵媒级别\": \"{级别}\", \"育灵\": \"{育灵}\" }}";
    }
}
