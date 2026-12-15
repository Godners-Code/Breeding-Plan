using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial class 行动
    {
        partial class 序列
        {
            private const Int32 一般持续 = 120;
            private static readonly Double[] 一般灵力 = new Double[一般持续] {
                1.3317, 1.3116, 1.2714, 1.2111, 1.1307, 1.0302, 0.9095, 0.7688, 0.608, 0.4271,
                0.2361, 0.0756, -0.0444, -0.1239, -0.1628, -0.1613, -0.1192, -0.0366, 0.0865, 0.2501,
                0.4438, 0.626, 0.7862, 0.9244, 1.0407, 1.135, 1.2074, 1.2577, 1.2862, 1.2926,
                1.2787, 1.2505, 1.2097, 1.1562, 1.09, 1.0112, 0.9198, 0.8157, 0.6989, 0.5694,
                0.4315, 0.302, 0.1852, 0.0809, -0.0108, -0.0899, -0.1564, -0.2104, -0.2517, -0.2804,
                -0.2949, -0.2887, -0.2603, -0.2096, -0.1366, -0.0414, 0.076, 0.2157, 0.3777, 0.562,
                0.7579, 0.9227, 1.0459, 1.1275, 1.1674, 1.1657, 1.1224, 1.0374, 0.9107, 0.7424,
                0.5434, 0.3578, 0.1965, 0.0595, -0.0531, -0.1415, -0.2055, -0.2452, -0.2605, -0.2515,
                -0.2216, -0.1839, -0.142, -0.0956, -0.0449, 0.0101, 0.0695, 0.1333, 0.2014, 0.2738,
                0.3429, 0.378, 0.3713, 0.3229, 0.2328, 0.101, -0.0726, -0.2879, -0.5449, -0.8436,
                -1.1701, -1.468, -1.7234, -1.9362, -2.1064, -2.2341, -2.3192, -2.3618, -2.3618, -2.3192,
                -2.2426, -2.166, -2.0979, -2.0383, -1.9872, -1.9447, -1.9106, -1.8851, -1.8681, -1.8596,
            };
            private static readonly Boolean[] 一般效用 = new Boolean[一般持续] {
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
            private static readonly Boolean[] 一般功效 = new Boolean[一般持续] {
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
            private static 行动参数 一般参数 (Int32 I) => Tuple.Create(一般灵力[I], 一般效用[I], 一般功效[I]);
            internal static 行动参数[] 一般
            {
                get
                {
                    行动参数[] 输出 = new 行动参数[一般持续];
                    for (Int32 I = 0; I < 一般持续; I++) 输出[I] = 一般参数(I); return 输出;
                }
            }
        }
    }
}
