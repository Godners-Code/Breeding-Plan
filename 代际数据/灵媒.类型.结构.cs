using System;

namespace BP
{
    partial struct 灵媒类型结构
    {
        private const Int32 默认胎息分钟 = (Int32)育灵类型.辅灵者;
        internal 灵媒级别 级别 { get; }
        internal 灵媒时点 产出起始 { get; }
        internal 灵媒时点 产出结束 { get; }
        internal 灵媒时点 产出持续 { get; }
        internal Int32 产出周期 { get; }
        internal 育灵类型 育灵 { get; }
        internal 灵媒类型结构 (灵媒级别 级别, Int32 产出起始分钟, Int32 产出结束分钟)
        {
            this.级别 = 级别; 育灵 = ((Int32)级别 % 2 == 0) ? 育灵类型.注灵者 : 育灵类型.辅灵者;
            产出起始 = new 灵媒时点(产出起始分钟, 默认胎息分钟);
            产出结束 = new 灵媒时点(产出结束分钟, 默认胎息分钟);
            产出持续 = new 灵媒时点(产出结束分钟 - 产出起始分钟);
            产出周期 = (产出结束分钟 - 产出起始分钟) / (Int32)育灵;
        }
        public String Name
            => $"!{级别}（{育灵}）";
        public String Value
            => $"{{ {产出起始.单日}, {产出结束.单日}, {产出持续.单日} }} * {产出周期}";
        public override string ToString ()
            => $"[{Name}]: {Value}";
        public String Json
            => $"{{ \"级别\": \"{级别}\", \"产出起始\": {产出起始.Json}, \"产出结束\": {产出结束.Json}, " +
            $"\"产出持续\": {产出持续.Json}, \"产出周期\": {产出周期}, \"育灵\": \"{育灵}\" }}";
    }
}
