using System;
using System.Text;

namespace BP
{
    partial struct 阶段结构 : I基本数据, I数据描述
    {
        public String 识别号 { get; }
        public Int32 持续 { get; } // 单日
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
                StringBuilder 输出 = new StringBuilder ("单日序列=[");
                for (Int32 I = 0; I < 持续;) 输出.Append($"{(Char)单日序列[I++].符号},");
                return $"{输出.ToString().Trim(',')}]";
            }
        }
        internal 单日结构[] 单日序列 { get; }
        internal 阶段结构 (String 识别号, String 描述, 数据符号 符号, 数据类型 类型, 单日结构[] 单日序列)
        {
            this.识别号 = 识别号; 持续 = 单日序列.Length; this.描述 = 描述; this.符号 = 符号;
            this.类型 = 数据类型.阶段; this.单日序列 = 单日序列;
        }
    }
}
