using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BP
{
    partial struct 单日结构
    {
        internal String 识别号 { get; }
        internal Int32 行动数量 => 行动序列.Length; 
        internal String 描述 { get; }
        internal Char 符号 { get; }
        internal 行动结构[] 行动序列 { get; }
        internal 单日结构 (String 识别号, String 描述, Char 符号, 行动结构[] 行动序列)
        { this.识别号 = 识别号; this.描述 = 描述; this.符号 = 符号; this.行动序列 = 行动序列; }
    }
}
