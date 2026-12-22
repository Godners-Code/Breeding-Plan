using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BP
{
    partial struct 灵媒结构
    {
        private const Double 创始胎光灵力 = 11708.542589492D;
        internal Int32 代际 { get; }
        internal Int32 序号 { get; }
        internal 灵媒类型结构 类型 { get; }
        internal 灵媒级别 级别 { get; }
        internal Double 注入灵力 { get; }
        internal Int32 注灵者 { get; }
        internal Int32 胎灵者 { get; }
        internal 灵媒时点 注灵时点 { get; }

        internal 灵媒结构(Int32 代际, Int32 序号, 灵媒类型结构 类型, 
            Double 注入灵力, Int32 注灵者, Int32 胎灵者, Int32 注灵时点)
        {
            this.代际 = 代际; this.类型 = 类型; this.序号 = 序号; 级别 = 类型.级别;
            this.注入灵力 = 注入灵力; this.注灵者 = 注灵者; this.胎灵者 = 胎灵者;
            this.注灵时点 = new 灵媒时点(注灵时点, 0);
        }
        public String 完整名称 => $"{序号}-{代际}";
        public String Value => $"{级别}, {注灵者} * {胎灵者}, {注入灵力:F4} @ {注灵时点.分钟}";
        public override string ToString () => $"[{完整名称}] = {{ {Value} }} ";
    }
}
