using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BP
{
    partial class 府库类
    {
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
        internal 府库类 后序府库 () => 计算.后序府库(this);
        internal 府库类 连续后推 (Int32 计算终点) => 计算.连续后推(this, 计算终点);
        internal void 保存 (Boolean 覆盖 = false, Boolean 同时保存灵媒 = false)
            => 府库.保存(this, 覆盖, 同时保存灵媒);
        public String Name
            => $"{分钟顺序}";
        public String Value
            => $"{{ {注灵者数量.Value} }}, {{ {辅灵者数量.Value} }}, {{ {合计数量.Value} }}";
        public override string ToString ()
            => $"[{Name}] = {{ {Value} }}";
        public String Json
        {
            get
            {
                StringBuilder 输出 = new StringBuilder("{ ");
                输出.Append($"\"分钟顺序\": {分钟顺序}, "); 输出.Append($"\"注灵者数量\": {注灵者数量.Json}, ");
                输出.Append($"\"辅灵者数量\": {辅灵者数量.Json}, "); 输出.Append($"\"合计数量\": {合计数量.Json}, ");
                输出.Append($"\"注灵者府库\": [ {(注灵者府库.Count == 0 ? "], " : "")}");
                for (Int32 I = 0; I < 注灵者府库.Count;)
                { 输出.Append(注灵者府库[I++].序号); 输出.Append(I == 注灵者府库.Count ? " ], " : ", "); }
                输出.Append($"\"辅灵者府库\": [ {(辅灵者府库.Count == 0 ? "] " : "")}");
                for (Int32 I = 0; I < 辅灵者府库.Count;)
                { 输出.Append(辅灵者府库[I++].序号); 输出.Append(I == 辅灵者府库.Count ? " ] " : ", "); }
                输出.Append(" }"); return 输出.ToString();
            }
        }
    }
}
