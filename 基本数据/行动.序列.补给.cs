using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial class 行动
    {
        partial class 序列
        {
            private const Int32 补给持续 = 60;
            private static readonly Double[] 补给灵力 = new Double[补给持续] {
                2.594, 2.558, 2.486, 2.378, 2.234, 2.054, 1.838, 1.586, 1.298, 0.974,
                0.63, 0.33, 0.09, -0.09, -0.21, -0.27, -0.27, -0.21, -0.09, 0.09,
                0.316, 0.532, 0.724, 0.892, 1.036, 1.156, 1.252, 1.324, 1.372, 1.396,
                1.396, 1.372, 1.324, 1.252, 1.156, 1.036, 0.892, 0.724, 0.532, 0.316,
                0.08, -0.16, -0.4, -0.64, -0.88, -1.12, -1.36, -1.6, -1.84, -2.08,
                -2.316, -2.532, -2.724, -2.892, -3.036, -3.156, -3.252, -3.324, -3.372, -3.396
            };
            private static readonly Boolean[] 补给效用 = new Boolean[补给持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false,  true,  true,  true,  true,  true,  true,  true,  true, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static readonly Boolean[] 补给功效 = new Boolean[补给持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false,  true,
                false, false, false, false, false, false, false, false, false, false
            };
            private static 行动参数 补给参数 (Int32 I) => Tuple.Create(补给灵力[I], 补给效用[I], 补给功效[I]);
            internal static 行动参数[] 补给
            {
                get
                {
                    行动参数[] 输出 = new 行动参数[补给持续];
                    for (Int32 I = 0; I < 补给持续; I++) 输出[I] = 补给参数(I); return 输出;
                }
            }
        }
    }
}