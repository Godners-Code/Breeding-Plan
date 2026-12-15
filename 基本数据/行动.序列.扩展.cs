using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial class 行动
    {
        partial class 序列
        {
            private const Int32 扩展持续 = 240;
            private static readonly Double[] 扩展灵力 = new Double[扩展持续] {
                1.1108, 1.1041, 1.0907, 1.0705, 1.0437, 1.0101, 0.9698, 0.9228, 0.869, 0.8086,
                0.7482, 0.7146, 0.7146, 0.7482, 0.8153, 0.9161, 1.0504, 1.2183, 1.4197, 1.6548,
                1.9066, 2.1076, 2.241, 2.3069, 2.3051, 2.2357, 2.0987, 1.8942, 1.622, 1.2822,
                0.8956, 0.545, 0.2513, 0.0144, -0.1657, -0.2889, -0.3553, -0.3649, -0.3177, -0.2136,
                -0.0688, 0.0524, 0.1339, 0.1756, 0.1777, 0.14, 0.0626, -0.0544, -0.2112, -0.4078,
                -0.6304, -0.8246, -0.9767, -1.0869, -1.155, -1.1811, -1.1652, -1.1073, -1.0073, -0.8654,
                -0.6898, -0.5141, -0.3469, -0.188, -0.0375, 0.1046, 0.2383, 0.3637, 0.4806, 0.5892,
                0.6894, 0.7811, 0.8643, 0.939, 1.0052, 1.0629, 1.112, 1.1527, 1.1848, 1.2084,
                1.222, 1.2195, 1.1995, 1.1619, 1.1067, 1.0339, 0.9436, 0.8356, 0.7101, 0.5671,
                0.4125, 0.2707, 0.1476, 0.0434, -0.042, -0.1085, -0.1563, -0.1853, -0.1954, -0.1867,
                -0.162, -0.1322, -0.1, -0.0656, -0.0288, 0.0103, 0.0517, 0.0954, 0.1415, 0.1898,
                0.2354, 0.258, 0.2525, 0.2189, 0.1573, 0.0675, -0.0504, -0.1964, -0.3704, -0.5726,
                -0.7898, -0.97, -1.1001, -1.1802, -1.2102, -1.1902, -1.1201, -1, -0.8298, -0.6096,
                -0.3563, -0.1381, 0.0279, 0.1418, 0.2036, 0.2133, 0.1709, 0.0763, -0.0704, -0.2692,
                -0.505, -0.7175, -0.8916, -1.0272, -1.1244, -1.1831, -1.2034, -1.1853, -1.1288, -1.0338,
                -0.9037, -0.7519, -0.5817, -0.3931, -0.1862, 0.0391, 0.2829, 0.5449, 0.8254, 1.1243,
                1.4298, 1.6951, 1.9084, 2.0697, 2.1791, 2.2366, 2.242, 2.1955, 2.0971, 1.9467,
                1.7546, 1.5617, 1.3782, 1.2042, 1.0397, 0.8846, 0.739, 0.6029, 0.4762, 0.3589,
                0.2519, 0.1583, 0.0787, 0.0133, -0.0379, -0.0751, -0.0981, -0.107, -0.1017, -0.0824,
                -0.0522, -0.0247, -0.0032, 0.0124, 0.0221, 0.0257, 0.0234, 0.0151, 0.0008, -0.0194,
                -0.043, -0.0594, -0.0661, -0.0631, -0.0503, -0.0277, 0.0046, 0.0466, 0.0984, 0.16,
                0.2242, 0.2624, 0.2677, 0.2399, 0.1791, 0.0852, -0.0417, -0.2016, -0.3946, -0.6205,
                -0.8737, -1.1303, -1.3846, -1.6364, -1.8859, -2.1331, -2.3778, -2.6202, -2.8602, -3.0978,
                -3.3295, -3.5413, -3.7295, -3.8941, -4.0353, -4.1529, -4.247, -4.3176, -4.3646, -4.3882
            };
            private static readonly Boolean[] 扩展效用 = new Boolean[扩展持续] {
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
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static readonly Boolean[] 扩展功效 = new Boolean[扩展持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false,  true, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false,  true, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false,  true, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static 行动参数 扩展参数 (Int32 I) => Tuple.Create(扩展灵力[I], 扩展效用[I], 扩展功效[I]);
            internal static 行动参数[] 扩展
            {
                get
                {
                    行动参数[] 输出 = new 行动参数[扩展持续];
                    for (Int32 I = 0; I < 扩展持续; I++) 输出[I] = 扩展参数(I); return 输出;
                }
            }
        }
    }
}
