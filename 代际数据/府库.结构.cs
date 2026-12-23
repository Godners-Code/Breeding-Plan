using System;
using System.Collections.Generic;
using System.Data;

namespace BP
{
    partial class 府库类
    {
        private readonly partial struct 计算 { }
        internal Int32 分钟顺序 { get; }
        internal 府库数量结构 注灵者数量 { get; }
        internal 府库数量结构 辅灵者数量 { get; }
        internal 府库数量结构 合计数量 { get; }
        internal DataTable 数量表 { get; }
        internal List<灵媒结构> 注灵者府库 { get; }
        internal List<灵媒结构> 辅灵者府库 { get; }
        internal 府库类 (Int32 分钟顺序, List<灵媒结构> 注灵者, List<灵媒结构> 辅灵者)
        {
            this.分钟顺序 = 分钟顺序; 注灵者府库 = 注灵者; 辅灵者府库 = 辅灵者;
            注灵者数量 = 计算.清单数量(分钟顺序, 注灵者); 辅灵者数量 = 计算.清单数量(分钟顺序, 辅灵者);
            合计数量 = 注灵者数量 + 辅灵者数量; 数量表 = 计算.数量表(注灵者数量, 辅灵者数量, 合计数量);
        }
        internal 府库类 (Int32 分钟顺序, List<灵媒结构> 灵媒)
            : this(分钟顺序, 计算.育灵分类(灵媒, out List<灵媒结构> 辅灵者), 辅灵者) { }
        internal 府库类 后续府库 (府库类 前序府库) => 计算.后续府库(前序府库);
        public String 完整名称 => $"{分钟顺序}";
        public String Value => $"{{ {注灵者数量.Value} }}, {{ {辅灵者数量.Value} }}, {{ {合计数量.Value} }}";
        public override string ToString () => $"[{完整名称}] = {{ {Value} }}";
    }
}
