using System;

namespace BP
{
    partial class 行动参数
    {
        internal Double 灵力变动 => Item1;
        internal Boolean 效用产生 => Item2;
        internal Boolean 功效输出 => Item3;
        public 行动参数 (Double 灵力变动, Boolean 效用产生, Boolean 功效输出) :
            base(灵力变动, 效用产生, 功效输出)
        { }
        public String Name
            => "行动参数";
        public override String ToString ()
            => Value;
        public String Value
            => $"{{ {Item1:00.0000}, {Item2}, {Item3} }}";
        private static String Json布尔 (Boolean V)
            => V ? "true" : "false";
        public String Json
            => $"{{ \"灵力变动\": {灵力变动}, \"效用产生\": {Json布尔(效用产生)}, " +
            $"\"功效输出\": {Json布尔(功效输出)} }}";
    }
}
