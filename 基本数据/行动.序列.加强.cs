using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial class 行动
    {
        partial class 序列
        {
            private const Int32 加强持续 = 150;
            private static readonly Double[] 加强灵力 = new Double[加强持续] {
                                2.4211, 2.3956, 2.3446, 2.268, 2.1659, 2.0383, 1.8851, 1.7065, 1.5023, 1.2726,
                1.0229, 0.7753, 0.5353, 0.3029, 0.0781, -0.139, -0.3486, -0.5505, -0.7448, -0.9315,
                -1.1026, -1.2266, -1.2956, -1.3095, -1.2683, -1.1721, -1.0208, -0.8145, -0.5532, -0.2367,
                0.1176, 0.4412, 0.717, 0.945, 1.1252, 1.2575, 1.342, 1.3786, 1.3674, 1.3084,
                1.2123, 1.1217, 1.0474, 0.9894, 0.9476, 0.9222, 0.913, 0.92, 0.9434, 0.983,
                1.0333, 1.0719, 1.0933, 1.0974, 1.0842, 1.0538, 1.0062, 0.9412, 0.859, 0.7596,
                0.6446, 0.5206, 0.3894, 0.251, 0.1054, -0.0475, -0.2076, -0.375, -0.5495, -0.7314,
                -0.9115, -1.0543, -1.151, -1.2015, -1.2057, -1.1638, -1.0757, -0.9414, -0.7609, -0.5342,
                -0.2786, -0.0632, 0.0946, 0.1949, 0.2376, 0.2228, 0.1504, 0.0205, -0.1669, -0.4119,
                -0.6942, -0.9328, -1.1073, -1.2179, -1.2646, -1.2472, -1.1659, -1.0206, -0.8113, -0.5381,
                -0.2146, 0.1042, 0.4048, 0.6869, 0.9507, 1.1961, 1.4232, 1.632, 1.8223, 1.9944,
                2.1426, 2.2458, 2.2983, 2.3003, 2.2518, 2.1527, 2.003, 1.8028, 1.552, 1.2507,
                0.914, 0.6027, 0.332, 0.1018, -0.0878, -0.2368, -0.3452, -0.4131, -0.4404, -0.4272,
                -0.3887, -0.3866, -0.4362, -0.5376, -0.6907, -0.8955, -1.152, -1.4603, -1.8203, -2.232,
                -2.6791, -3.0963, -3.467, -3.7914, -4.0695, -4.3012, -4.4866, -4.6257, -4.7184, -4.7647
            };
            private static readonly Boolean[] 加强效用 = new Boolean[加强持续] {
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
            private static readonly Boolean[] 加强功效 = new Boolean[加强持续] {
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
                false,  true, false, false, false, false, false, false, false, false,
                false, false, false, false, false, false, false, false, false, false
            };
            private static 行动参数 加强参数 (Int32 I) => Tuple.Create(加强灵力[I], 加强效用[I], 加强功效[I]);
            internal static 行动参数[] 加强
            {
                get
                {
                    行动参数[] 输出 = new 行动参数[加强持续];
                    for (Int32 I = 0; I < 加强持续; I++) 输出[I] = 加强参数(I); return 输出;
                }
            }
        }
    }
}
