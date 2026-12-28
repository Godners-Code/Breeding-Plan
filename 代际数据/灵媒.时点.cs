using System;

namespace BP
{
    partial struct 灵媒时点
    {
        private const Int32 默认胎息分钟 = (Int32)育灵类型.辅灵者;
        private static String 时点字符串 (Int32 分钟)
            => DateTime.MinValue.AddMinutes(Math.Max(0, 分钟)).ToString("yyyy-MM-dd HH:mm:ss");
        internal Int32 分钟 { get; }   // 注灵计算起始
        internal Int32 单日 { get; }
        internal String 时长 { get; }
        internal 灵媒时点 (Int32 分钟, Int32 胎息隐示 = 0)
        { this.分钟 = 分钟; 单日 = 分钟 / 1440; 时长 = 时点字符串(分钟 - 胎息隐示); }
        public static implicit operator Int32 (灵媒时点 时点) => 时点.分钟;
        public String Name
            => "灵媒时点";
        public String Value
            => $"{分钟:00000000}-{单日:00000}";
        public override string ToString ()
            => $"[{Name}] = {{ {Value} }}, {时长}";
        public String Json
            => $"{{ \"分钟\": {分钟}, \"单日\": {单日}, \"时长\": \"{时长}\" }}";
    }
}
