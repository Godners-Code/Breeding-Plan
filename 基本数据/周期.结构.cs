using System;
using System.Text;

namespace BP
{
    partial struct 周期结构
    {
        private const 数据符号 None = 数据符号.无值;
        public String 识别号 { get; }
        public Int32 持续 { get; }
        public String 描述 { get; }
        public 数据符号 符号 { get; }
        public 数据类型 类型 { get; }
        internal 阶段结构[] 阶段序列 { get; }
        internal 周期结构 (String 识别号, String 描述, 数据符号 符号, 数据类型 类型, 阶段结构[] 阶段序列)
        {
            this.识别号 = 识别号; 持续 = 阶段序列.Length; this.描述 = 描述; this.符号 = 符号;
            this.类型 = 数据类型.周期; this.阶段序列 = 阶段序列;
        }
        public String Name
            => $"{符号}{类型}";
        public override String ToString ()
            => $"[{识别号}-{Convert.ToChar(符号)}] {Name} {持续} Steps ({描述})。";
        public String Value
        {
            get
            {
                StringBuilder 输出 = new StringBuilder ("阶段序列=[");
                for (Int32 I = 0; I < 持续;) 输出.Append($"{(Char)阶段序列[I++].符号},");
                return $"{输出.ToString().Trim(',')}]";
            }
        }
        private static String Json符号 (数据符号 V)
            => V == None ? String.Empty : Convert.ToChar(V).ToString();
        public String Json
        {
            get
            {
                StringBuilder 输出 = new StringBuilder("{ "); 输出.Append($"\"识别号\": \"{识别号}\", ");
                输出.Append($"\"持续\": {持续}, "); 输出.Append($"\"描述\": \"{描述}\", ");
                输出.Append($"\"符号\": \"{Json符号(符号)}\", "); 输出.Append($"\"类型\": \"{类型}\", ");
                输出.Append($"\"阶段序列\": [ {(阶段序列.Length == 0 ? "] " : "")}");
                for (Int32 I = 0; I < 阶段序列.Length;)
                { 输出.Append($"\"{Json符号(阶段序列[I++].符号)}\""); 输出.Append(I == 阶段序列.Length ? " ]" : ", "); }
                输出.Append(" }"); return 输出.ToString();
            }
        }
    }
}
