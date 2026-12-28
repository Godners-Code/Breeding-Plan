using System;

namespace BP
{
    partial struct 灵媒结构
    {
        internal Int32 代际 { get; }
        internal Int32 序号 { get; }
        internal 灵媒类型结构 类型 { get; }
        internal 灵媒级别 级别 { get; }
        internal Double 注入灵力 { get; }
        internal Int32 注灵者 { get; }
        internal Int32 辅灵者 { get; }
        internal 灵媒时点 注灵时点 { get; }
        internal Int32 辅灵起始 { get; }
        internal 灵媒结构 (Int32 代际, Int32 序号, 灵媒类型结构 类型,
            Double 注入灵力, Int32 注灵者, Int32 辅灵者, Int32 注灵时点, Int32 辅灵起始)
        {
            this.代际 = 代际; this.类型 = 类型; this.序号 = 序号; 级别 = 类型.级别;
            this.注入灵力 = 注入灵力; this.注灵者 = 注灵者; this.辅灵者 = 辅灵者;
            this.辅灵起始 = 辅灵起始; this.注灵时点 = new 灵媒时点(注灵时点, 0);
        }
        internal 灵媒结构 开始辅灵 (Int32 辅灵起始)
            => new 灵媒结构(代际, 序号, 类型, 注入灵力, 注灵者, 辅灵者, 注灵时点, 辅灵起始);
        internal 灵媒结构 结束辅灵 ()
            => new 灵媒结构(代际, 序号, 类型, 注入灵力, 注灵者, 辅灵者, 注灵时点, -1);
        internal void 保存 (Boolean 覆盖 = false)
            => 灵媒.保存灵媒(this, 覆盖);
        public String Name
            => $"{序号}-{代际}";
        public String Value
            => $"{级别}, {注灵者} * {辅灵者}, {注入灵力:F4} @ {注灵时点.分钟}";
        public override string ToString ()
            => $"[{Name}] = {{ {Value} }} ";
        public String Json
            => $"{{ \"序号\": {序号}, \"代际\": {代际}, \"育灵\": \"{类型.育灵}\", " +
            $"\"级别\": \"{级别}\", \"注灵者\": {注灵者}, \"辅灵者\": {辅灵者}, " +
            $"\"注入灵力\": {注入灵力:F4}, \"注灵时点\": {注灵时点.分钟}, \"辅灵起始\": {辅灵起始} }}";
    }
}
