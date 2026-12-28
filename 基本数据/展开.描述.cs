using System;
using System.Text;

namespace BP
{
    partial struct 展开描述
    {
        private const 数据符号 None = 数据符号.无值;
        private static String 完整符号 (展开结构 V)
        {
            String 输出 = String.Empty;
            if (V.周期符号 != None) 输出 += $"{V.周期符号}.";
            if (V.阶段符号 != None) 输出 += $"{V.阶段符号}.";
            if (V.单日符号 != None) 输出 += $"{V.单日符号}.";
            if (V.行动符号 != None) 输出 += $"{V.行动符号}";
            return 输出;
        }
        private static String 完整索引 (展开结构 V)
        {
            String 输出 = String.Empty;
            if (V.周期符号 != None) 输出 += $"{V.周期内阶段顺序:D2}-";
            if (V.阶段符号 != None) 输出 += $"{V.阶段内单日顺序:D2}-";
            if (V.单日符号 != None) 输出 += $"{V.单日内行动顺序:D2}-";
            if (V.行动符号 != None) 输出 += $"{V.行动内分钟顺序:D3}";
            return 输出;
        }
        private static String 单日索引 (展开结构 V)
        {
            if (V.周期符号 != None) return $"{V.周期内单日顺序:D3}";
            else if (V.阶段符号 != None) return $"{V.阶段内单日顺序:D3}";
            else if (V.单日符号 != None) return $"000";
            else return $"---";
        }
        internal static String 完整参数 (展开结构 V)
            => V.参数.ToString();
        internal static String 完整名称 (展开结构 V) =>
            $"<{完整符号(V)}> [{V.全局分钟顺序:D6}]";
        internal static String ToString (展开结构 V) =>
            $"<{完整符号(V)}> [{V.全局分钟顺序:D6}/{单日索引(V)}/{完整索引(V)}] = {完整参数(V)}";
        internal static 行动参数 参数 (展开结构 V) =>
            new 行动参数(V.灵力变动, V.效用产生, V.功效输出);
        private static String Json符号 (数据符号 V)
            => V == None ? String.Empty : Convert.ToChar(V).ToString();
        internal static String Json (展开结构 V)
        {
            StringBuilder 输出 = new StringBuilder("{ ");

            输出.Append($"\"全局分钟顺序\": \"{V.全局分钟顺序}\", ");

            输出.Append($"\"行动符号\": \"{Json符号(V.行动符号)}\", ");
            输出.Append($"\"行动内分钟顺序\": \"{V.行动内分钟顺序}\", ");

            输出.Append($"\"单日符号\": \"{Json符号(V.单日符号)}\", ");
            输出.Append($"\"单日内分钟顺序\": \"{V.单日内分钟顺序}\", ");
            输出.Append($"\"单日内行动顺序\": \"{V.单日内行动顺序}\", ");

            输出.Append($"\"阶段符号\": \"{Json符号(V.阶段符号)}\", ");
            输出.Append($"\"阶段内分钟顺序\": \"{V.阶段内分钟顺序}\", ");
            输出.Append($"\"阶段内行动顺序\": \"{V.阶段内行动顺序}\", ");
            输出.Append($"\"阶段内单日顺序\": \"{V.阶段内单日顺序}\", ");

            输出.Append($"\"周期符号\": \"{Json符号(V.周期符号)}\", ");
            输出.Append($"\"周期内分钟顺序\": \"{V.周期内分钟顺序}\", ");
            输出.Append($"\"周期内行动顺序\": \"{V.周期内行动顺序}\", ");
            输出.Append($"\"周期内单日顺序\": \"{V.周期内单日顺序}\", ");
            输出.Append($"\"周期内阶段顺序\": \"{V.周期内阶段顺序}\", ");

            输出.Append($"\"行动参数\": {参数(V).Json}");
            输出.Append(" }"); return 输出.ToString();
        }

    }
}
