using System;

namespace BP
{
    partial struct 单日结构 : I基本数据
    {
        public String 识别号 { get; }
        public Int32 持续 { get; }
        public String 描述 { get; }
        public Char 符号 { get; }
        public 数据类型 类型 { get; }
        internal 行动结构[] 行动序列 { get; }
        internal 单日结构 (String 识别号, String 描述, Char 符号, 数据类型 类型, 行动结构[] 行动序列)
        {
            this.识别号 = 识别号; 持续 = 行动序列.Length; this.描述 = 描述; this.符号 = 符号;
            this.类型 = 数据类型.单日; this.行动序列 = 行动序列;
        }
    }
}
