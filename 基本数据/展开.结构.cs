using System;

namespace BP
{
    partial struct 展开结构 : I数据描述
    {
        internal Int32 全局分钟顺序 { get; }

        internal 数据符号 行动符号 { get; }
        internal Int32 行动内分钟顺序 { get; }

        internal 数据符号 单日符号 { get; }
        internal Int32 单日内分钟顺序 { get; }
        internal Int32 单日内行动顺序 { get; }

        internal 数据符号 阶段符号 { get; }
        internal Int32 阶段内分钟顺序 { get; }
        internal Int32 阶段内行动顺序 { get; }
        internal Int32 阶段内单日顺序 { get; }

        internal 数据符号 周期符号 { get; }
        internal Int32 周期内分钟顺序 { get; }
        internal Int32 周期内行动顺序 { get; }
        internal Int32 周期内单日顺序 { get; }
        internal Int32 周期内阶段顺序 { get; }

        private readonly struct 描述
        {
            private static String 完整符号 (展开结构 V)
            {
                String 输出 = String.Empty;
                if (V.周期符号 != 数据符号.无值) 输出 += $"{V.周期符号}.";
                if (V.阶段符号 != 数据符号.无值) 输出 += $"{V.阶段符号}.";
                if (V.单日符号 != 数据符号.无值) 输出 += $"{V.单日符号}.";
                if (V.行动符号 != 数据符号.无值) 输出 += $"{V.行动符号}";
                return 输出;
            }
            private static String 完整索引 (展开结构 V)
            {
                String 输出 = String.Empty;
                if (V.周期符号 != 数据符号.无值) 输出 += $"{V.周期内阶段顺序:D2}-";
                if (V.阶段符号 != 数据符号.无值) 输出 += $"{V.阶段内单日顺序:D2}-";
                if (V.单日符号 != 数据符号.无值) 输出 += $"{V.单日内行动顺序:D2}-";
                if (V.行动符号 != 数据符号.无值) 输出 += $"{V.行动内分钟顺序:D3}";
                return 输出;
            }
            private static String 单日索引 (展开结构 V)
            {
                if (V.周期符号 != 数据符号.无值) return $"{V.周期内单日顺序:D3}";
                else if (V.阶段符号 != 数据符号.无值) return $"{V.阶段内单日顺序:D3}";
                else if (V.单日符号 != 数据符号.无值) return $"000";
                else return $"---";
            }
            private static String 完整参数 (展开结构 V)
                => $"{{ {V.灵力变动:00.0000}, {V.效用产生}, {V.功效输出} }}";
            internal static String 完整名称 (展开结构 V) =>
                $"<{完整符号(V)}> [{V.全局分钟顺序:D6}/{单日索引(V)}/{完整索引(V)}]";
            internal static String ToString (展开结构 V) =>
                $"<{完整符号(V)}> [{V.全局分钟顺序:D6}] = {完整参数(V)}";
        }
        public String 完整名称 => 描述.完整名称(this);
        public override String ToString () => 描述.ToString(this);

        internal Double 灵力变动 { get; }  // Delta
        internal Boolean 效用产生 { get; } // Utility
        internal Boolean 功效输出 { get; } // Effect

        internal 行动参数 参数 { get; }
    }
}
