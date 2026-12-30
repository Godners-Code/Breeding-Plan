using System;

namespace BP
{
    partial struct 府库数量结构
    {
        internal Int32 孕育 { get; } // 等待生产
        internal Int32 发射 { get; } // 正在生产
        internal Int32 毕器 { get; } // 结束生产
        internal Int32 总量 { get; }
        internal 府库数量结构 (Int32 孕育, Int32 发射, Int32 毕器)
        { this.孕育 = 孕育; this.发射 = 发射; this.毕器 = 毕器; 总量 = 孕育 + 发射 + 毕器; }
        public static 府库数量结构 operator + (府库数量结构 甲, 府库数量结构 乙)
            => new 府库数量结构(甲.孕育 + 乙.孕育, 甲.发射 + 乙.发射, 甲.毕器 + 乙.毕器);
        public String Name
            => "府库数量";
        public String Value
            => $"{孕育}, {发射}, {毕器}, {总量}";
        public override string ToString ()
            => $"[{Name}] = {{ {Value} }}";
        public String Json
            => $"{{ \"孕育\": {孕育}, \"发射\": {发射}, \"毕器\": {毕器}, \"总量\": {总量} }}";        
    }
}
