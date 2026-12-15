using System;

namespace BP
{
    partial class 行动
    {
        partial class 补给序列
        {
            internal static readonly Double[] 灵力变动 = new Double[60] {
                2.594, 2.558, 2.486, 2.378, 2.234, 2.054, 1.838, 1.586, 1.298, 0.974,
                0.63, 0.33, 0.09, -0.09, -0.21, -0.27, -0.27, -0.21, -0.09, 0.09,
                0.316, 0.532, 0.724, 0.892, 1.036, 1.156, 1.252, 1.324, 1.372, 1.396,
                1.396, 1.372, 1.324, 1.252, 1.156, 1.036, 0.892, 0.724, 0.532, 0.316,
                0.08, -0.16, -0.4, -0.64, -0.88, -1.12, -1.36, -1.6, -1.84, -2.08,
                -2.316, -2.532, -2.724, -2.892, -3.036, -3.156, -3.252, -3.324, -3.372, -3.396
            };
            internal static readonly Boolean[] 效用产生 = new Boolean[60] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false,  true,  true,  true,  true,  true,  true,  true,  true, false,
                false, false, false, false, false, false, false, false, false, false
            };
            internal static readonly Boolean[] 功效输出 = new Boolean[60] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false,  true,
                false, false, false, false, false, false, false, false, false, false
            };
        }
    }
}