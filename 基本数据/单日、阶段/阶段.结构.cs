using System;

namespace BP
{
    partial struct 阶段结构
    {
        internal String 识别号 { get; }
        internal Int32 持续 => 单日序列.Length; // 单日
        internal String 描述 { get; }
        internal Char 符号 { get; }
        internal 单日结构[] 单日序列 { get; }
        internal 阶段结构 (String 识别号, String 描述, Char 符号, 单日结构[] 单日序列)
        { this.识别号 = 识别号; this.描述 = 描述; this.符号 = 符号; this.单日序列 = 单日序列; }
    }
}
