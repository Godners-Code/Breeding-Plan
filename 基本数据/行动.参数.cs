using System;

namespace BP
{
    partial class 行动参数
    {
        internal Double 灵力变动 => Item1;
        internal Boolean 效用产生 => Item2;
        internal Boolean 功效输出 => Item3;
        internal 行动参数 (Double 灵力变动, Boolean 效用产生, Boolean 功效输出) :
            base(灵力变动, 效用产生, 功效输出)
        { }
    }
}
