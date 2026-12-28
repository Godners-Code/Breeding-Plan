using System;
using System.Collections.Generic;

namespace BP
{
    partial class 灵力
    {
        private static Boolean 是输出灵力序列 (灵力序列结构 序列)
            => 序列.行动符号 == 数据符号.常规 || 序列.行动符号 == 数据符号.特种;
        private static 灵力输出结构[] 计算灵力输出 (灵力序列结构[] 序列)
        {
            List<灵力输出结构> 输出 = new List<灵力输出结构>();
            Int32 周期内输出顺序 = 0;
            for (Int32 I = 0; I < 序列.Length; I++)
            {
                if (!序列[I].功效输出 || !是输出灵力序列(序列[I])) continue;
                输出.Add(new 灵力输出结构(
                    序列[I].周期内分钟顺序, 序列[I].周期内单日顺序,
                    序列[I].单日内分钟顺序, 周期内输出顺序, 序列[I].灵力输出));
                周期内输出顺序++;
            }
            return 输出.ToArray();
        }
    }
}
