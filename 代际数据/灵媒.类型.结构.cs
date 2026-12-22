using System;

namespace BP
{
    partial struct 灵媒类型结构
    {
        private const Int32 胎息分钟 = 368640, 周期分钟 = 552960;  // 256 * 1440, 384 * 1440
        internal 灵媒级别 级别 { get; }
        internal 灵媒时点 产出起始 { get; }
        internal 灵媒时点 产出结束 { get; }
        internal 灵媒时点 产出持续 { get; }
        internal Int32 产出周期 { get; }
        internal 育灵类型 育灵 { get; }
        internal 灵媒类型结构 (灵媒级别 级别, Int32 产出起始分钟, Int32 产出结束分钟)
        {
            this.级别 = 级别; 育灵 = ((Int32)级别 % 2 == 0) ? 育灵类型.注灵者 : 育灵类型.辅灵者;
            产出起始 = new 灵媒时点(产出起始分钟, 胎息分钟);
            产出结束 = new 灵媒时点(产出结束分钟, 胎息分钟); 
            产出持续 = new 灵媒时点(产出结束分钟 - 产出起始分钟);
            产出周期 = (产出结束分钟 - 产出起始分钟) / (Int32)育灵;
        }
        public String 完整名称 => $"!{级别}（{育灵}）";
        public String Value => $"{{ {产出起始.单日}, {产出结束.单日}, {产出持续.单日} }} * {产出周期}";
        public override string ToString () => $"[{完整名称}]: {Value}";
    }
}
