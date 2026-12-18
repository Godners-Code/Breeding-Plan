using System;

namespace BP
{
    partial struct 灵力输出描述
    {
        internal static String 完整名称 (灵力输出结构 V)
            => $"{V.周期内分钟顺序}:{V.周期内单日顺序}-{V.单日内分钟顺序}|{V.周期内输出顺序}";
        internal static String Value (灵力输出结构 V)
            => $"{V.灵力输出:F4}";
        internal static String ToString (灵力输出结构 V)
            => $"[{完整名称(V)}] = {{ {Value(V)} }}";
    }
}
