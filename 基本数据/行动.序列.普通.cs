using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial class 行动
    {
        partial class 序列
        {
            private const Int32 普通持续 = 360;
            private static readonly Double[] 普通灵力 = new Double[普通持续] {
                2.5163, 2.485, 2.4225, 2.3286, 2.2034, 2.0469, 1.8592, 1.6401, 1.3898, 1.1081,
                0.8065, 0.53, 0.29, 0.0865, -0.0806, -0.2112, -0.3053, -0.363, -0.3842, -0.3689,
                -0.3224, -0.2652, -0.2026, -0.1346, -0.0612, 0.0177, 0.102, 0.1918, 0.2869, 0.3875,
                0.493, 0.6008, 0.7105, 0.8219, 0.9352, 1.0503, 1.1672, 1.2859, 1.4064, 1.5288,
                1.6505, 1.762, 1.8608, 1.9469, 2.0203, 2.0811, 2.1292, 2.1646, 2.1873, 2.1974,
                2.195, 2.1813, 2.1564, 2.1205, 2.0735, 2.0153, 1.9461, 1.8658, 1.7743, 1.6718,
                1.5595, 1.4429, 1.3234, 1.2011, 1.0758, 0.9475, 0.8164, 0.6824, 0.5454, 0.4056,
                0.2671, 0.1471, 0.0498, -0.0247, -0.0765, -0.1055, -0.1118, -0.0953, -0.056, 0.0059,
                0.0822, 0.1389, 0.1674, 0.1679, 0.1402, 0.0845, 0.0007, -0.1112, -0.2512, -0.4193,
                -0.6059, -0.7725, -0.9094, -1.0168, -1.0945, -1.1425, -1.161, -1.1498, -1.109, -1.0386,
                -0.9485, -0.8789, -0.8396, -0.8308, -0.8524, -0.9044, -0.9868, -1.0995, -1.2427, -1.4163,
                -1.6, -1.712, -1.732, -1.66, -1.496, -1.24, -0.892, -0.452, 0.08, 0.704,
                1.3884, 2.0068, 2.5276, 2.9508, 3.2764, 3.5044, 3.6348, 3.6676, 3.6029, 3.4405,
                3.1965, 2.9349, 2.6717, 2.4069, 2.1405, 1.8724, 1.6028, 1.3315, 1.0586, 0.7841,
                0.5156, 0.2835, 0.0955, -0.0484, -0.1483, -0.2041, -0.2159, -0.1836, -0.1073, 0.0131,
                0.1611, 0.2709, 0.3261, 0.3267, 0.2727, 0.1641, 0.0009, -0.2169, -0.4893, -0.8164,
                -1.1799, -1.5072, -1.78, -1.9985, -2.1627, -2.2724, -2.3278, -2.3287, -2.2753, -2.1675,
                -2.0115, -1.8323, -1.636, -1.4226, -1.1921, -0.9445, -0.6799, -0.3982, -0.0994, 0.2164,
                0.5361, 0.8063, 1.0139, 1.1587, 1.241, 1.2605, 1.2173, 1.1115, 0.943, 0.7118,
                0.4373, 0.1971, 0.0105, -0.1224, -0.2017, -0.2274, -0.1994, -0.1178, 0.0175, 0.2064,
                0.4347, 0.6454, 0.8242, 0.971, 1.086, 1.1691, 1.2203, 1.2396, 1.227, 1.1825,
                1.1138, 1.0514, 1.0028, 0.9683, 0.9476, 0.9409, 0.9481, 0.9693, 1.0044, 1.0534,
                1.1101, 1.1492, 1.1644, 1.1559, 1.1235, 1.0672, 0.9872, 0.8832, 0.7555, 0.6039,
                0.436, 0.282, 0.1494, 0.0382, -0.0515, -0.1199, -0.1668, -0.1922, -0.1963, -0.1789,
                -0.144, -0.1071, -0.072, -0.0387, -0.0074, 0.0222, 0.0499, 0.0757, 0.0996, 0.1218,
                0.14, 0.1463, 0.1385, 0.1167, 0.0809, 0.0312, -0.0327, -0.1105, -0.2023, -0.3081,
                -0.426, -0.548, -0.672, -0.7982, -0.9264, -1.0568, -1.1892, -1.3238, -1.4604, -1.5992,
                -1.736, -1.8544, -1.9504, -2.024, -2.0752, -2.104, -2.1104, -2.0944, -2.056, -1.9951,
                -1.9102, -1.7945, -1.6463, -1.4657, -1.2526, -1.0071, -0.7291, -0.4186, -0.0757, 0.2996,
                0.6867, 1.0022, 1.2256, 1.3567, 1.3956, 1.3422, 1.1967, 0.9589, 0.6288, 0.2066,
                -0.2765, -0.6945, -1.0161, -1.2412, -1.3698, -1.4019, -1.3376, -1.1769, -0.9196, -0.5659,
                -0.1408, 0.2557, 0.5986, 0.8879, 1.1235, 1.3055, 1.4339, 1.5086, 1.5297, 1.4972,
                1.4196, 1.3315, 1.2415, 1.1495, 1.0556, 0.9598, 0.8621, 0.7624, 0.6607, 0.5572,
                0.4522, 0.3481, 0.2453, 0.1439, 0.0439, -0.0548, -0.1521, -0.2481, -0.3427, -0.4359,
                -0.5386, -0.694, -0.9129, -1.1953, -1.5412, -1.9507, -2.4236, -2.9601, -3.5601, -4.2236,
                -4.928, -5.5823, -6.1639, -6.6728, -7.1091, -7.4726, -7.7634, -7.9815, -8.1269, -8.1996
            };
            private static readonly Boolean[] 普通效用 = new Boolean[普通持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false,  true,  true,  true,  true,  true,  true,  true,  true,  true,
                 true,  true,  true,  true,  true,  true,  true,  true, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false,  true,  true,  true,  true,  true,  true,  true,  true,  true,
                 true,  true,  true,  true,  true,  true,  true,  true, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false,  true,  true,  true,  true,  true,  true,  true,  true,
                 true,  true,  true,  true,  true,  true,  true,  true,  true,  true,
                 true,  true,  true,  true,  true,  true,  true,  true, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false,  true,  true,  true,  true,  true,  true, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static readonly Boolean[] 普通功效 = new Boolean[普通持续] {
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false,  true, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false,  true, false,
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
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false,  false, true,
                false, false, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static 行动参数 普通参数 (Int32 I) => Tuple.Create(普通灵力[I], 普通效用[I], 普通功效[I]);
            internal static 行动参数[] 普通
            {
                get
                {
                    行动参数[] 输出 = new 行动参数[普通持续];
                    for (Int32 I = 0; I < 普通持续; I++) 输出[I] = 普通参数(I); return 输出;
                }
            }
        }
    }
}
