using System;

namespace BP
{
    partial struct 周期结构
    {
        internal String 识别号 { get; }
        internal Int32 持续 => 阶段序列.Length;
        internal String 描述 { get; }
        internal Char 符号 { get; }
        internal 阶段结构[] 阶段序列 { get; }
        internal 周期结构 (String 识别号, String 描述, Char 符号, 阶段结构[] 阶段序列)
        { this.识别号 = 识别号; this.描述 = 描述; this.符号 = 符号; this.阶段序列 = 阶段序列; }
    }
}
