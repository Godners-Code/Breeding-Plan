using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial class 行动
    {
        partial class 序列
        {
            private const Int32 常规持续 = 90;
            private static readonly Double[] 常规灵力 = new Double[常规持续] {
                2.9911,  2.9917,  2.9927,  2.9944,   2.9965,   2.9992,   3.0024,   3.0062,   3.0105,   3.0153,
                3.0101,  2.9528,  2.8328,  2.6501,   2.4048,   2.0967,   1.7260,   1.2925,   0.7964,   0.2376,
                -0.3517, -0.8430, -1.2041, -1.4349,  -1.5356,  -1.5061,  -1.3463,  -1.0563,  -0.6362,  -0.0858,
                0.5567,  1.1391,  1.6234,  2.0096,   2.2976,   2.4875,   2.5792,   2.5728,   2.4683,   2.2656,
                1.9849,  1.7064,  1.4503,  1.2165,   1.0051,   0.8161,   0.6494,   0.5050,   0.3830,   0.2834,
                0.2038,  0.1352,  0.0754,  0.0243,  -0.0181,  -0.0517,  -0.0767,  -0.0929,  -0.1003,  -0.0991,
                -0.0801, -0.0073,  0.1281,  0.3263,   0.5872,   0.9109,   1.2973,   1.7464,   2.2583,   2.8329,
                3.4165,  3.7942,  3.9122,  3.7705,   3.3692,   2.7082,   1.7875,   0.6072,  -0.8328,  -2.5325,
                -4.4159, -6.1793, -7.7468, -9.1183, -10.2939, -11.2736, -12.0573, -12.6451, -13.0370, -13.2329
            };
            private static readonly Boolean[] 常规效用 = new Boolean[常规持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false,  true,  true,  true,  true,  true,  true, false, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static readonly Boolean[] 常规功效 = new Boolean[常规持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false,  true, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static 行动参数 常规参数 (Int32 I) => Tuple.Create(常规灵力[I], 常规效用[I], 常规功效[I]);
            internal static 行动参数[] 常规
            {
                get
                {
                    行动参数[] 输出 = new 行动参数[常规持续];
                    for (Int32 I = 0; I < 常规持续; I++) 输出[I] = 常规参数(I); return 输出;
                }
            }
        }
    }
}
