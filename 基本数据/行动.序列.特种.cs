using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial class 行动
    {
        partial class 序列
        {
            private const Int32 特种持续 = 180;
            private static readonly Double[] 特种灵力 = new Double[特种持续] {
                2.3076, 2.3496, 2.4335, 2.5594, 2.7273, 2.9371, 3.1888, 3.4826, 3.8182, 4.1959,
                4.5835, 4.8533, 4.9733, 4.9435, 4.7639, 4.4345, 3.9553, 3.3263, 2.5474, 1.6188,
                0.5982, -0.283, -0.9669, -1.4536, -1.743, -1.8351, -1.73, -1.4276, -0.928, -0.2311,
                0.6036, 1.3386, 1.9143, 2.3307, 2.5879, 2.6859, 2.6247, 2.4042, 2.0245, 1.4856,
                0.8372, 0.2787, -0.1401, -0.4193, -0.5588, -0.5586, -0.4187, -0.1392, 0.28, 0.8388,
                1.4875, 2.0266, 2.4063, 2.6264, 2.6872, 2.5884, 2.3303, 1.9126, 1.3356, 0.5990,
                -0.2373, -0.9352, -1.4349, -1.7365, -1.8399, -1.7452, -1.4524, -0.9614, -0.2723, 0.615,
                1.6318, 2.5041, 3.1633, 3.6094, 3.8424, 3.8623, 3.6692, 3.2629, 2.6435, 1.8111,
                0.8401, 0.0288, -0.5483, -0.8911, -0.9998, -0.8741, -0.5143, 0.0798, 0.9082, 1.9707,
                3.1879, 4.2408, 5.0499, 5.6152, 5.9366, 6.0142, 5.8479, 5.4378, 4.7838, 3.886,
                2.8185, 1.878, 1.1386, 0.6004, 0.2634, 0.1274, 0.1927, 0.4591, 0.9266, 1.5953,
                2.3982, 3.0673, 3.5356, 3.8032, 3.87, 3.7361, 3.4014, 2.8659, 2.1297, 1.1928,
                0.1288, -0.767, -1.421, -1.8331, -2.0033, -1.9317, -1.6181, -1.0628, -0.2655, 0.7736,
                1.9765, 3.0308, 3.8583, 4.4592, 4.8332, 4.9806, 4.9012, 4.5951, 4.0623, 3.3027,
                2.375, 1.5138, 0.7776, 0.1664, -0.3197, -0.6807, -0.9167, -1.0277, -1.0136, -0.8745,
                -0.6067, -0.196, 0.3613, 1.0651, 1.9154, 2.9123, 4.0557, 5.3456, 6.7821, 8.3651,
                9.9417, 10.9001, 11.0872, 10.5032, 9.148, 7.0216, 4.124, 0.4551, -3.9849, -9.196,
                -14.9502, -20.3343, -25.1203, -29.3079, -32.8974, -35.8886, -38.2815, -40.0762, -41.2727, -41.8709
            };
            private static readonly Boolean[] 特种效用 = new Boolean[特种持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false,  true,  true,  true,  true,  true,  true,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false,  true,  true,  true,  true,  true,
                 true, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false,  true,  true,  true,  true,  true,  true, false, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static readonly Boolean[] 特种功效 = new Boolean[特种持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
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
            private static 行动参数 特种参数 (Int32 I) => Tuple.Create(特种灵力[I], 特种效用[I], 特种功效[I]);
            internal static 行动参数[] 特种
            {
                get
                {
                    行动参数[] 输出 = new 行动参数[特种持续];
                    for (Int32 I = 0; I < 特种持续; I++) 输出[I] = 特种参数(I); return 输出;
                }
            }
        }
    }
}
