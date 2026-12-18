using System;

namespace BP
{
    partial struct 灵力序列描述
    {
        internal static String 完整名称 (灵力序列结构 V)
            => $"{V.周期内分钟顺序}:{V.周期内单日顺序}-{V.单日内分钟顺序}";
        internal static String Value (灵力序列结构 V)
            => $"{(Char)V.行动符号}: {V.灵力变动:F4}, {V.灵力注入:F4}, {V.灵力留存:F4}"
            + (V.功效输出 ? $" => {V.灵力输出:F4}" : "");
        internal static String ToString (灵力序列结构 V)
            => $"[{完整名称(V)}] = {{ {Value(V)} }}";
    }
}
