using System;

namespace BP
{
    internal readonly partial struct 展开结构 : I数据描述 { }
    internal readonly partial struct 展开描述 { }
    internal static partial class 展开
    {
        private static partial class 持久 { }
        internal static 展开结构[] 常规, 特种, 初始, 缓冲, 终结, 普通, 强化, 
            一般, 加强, 扩展,突破, 输送, 纵深, 崇拜, 舒适, 空闲, 整合;
        internal static void 初始化 ()
        {
            常规 = 计算行动(行动.常规); 特种 = 计算行动(行动.特种); 初始 = 计算行动(行动.初始);
            缓冲 = 计算行动(行动.缓冲); 终结 = 计算行动(行动.终结); 普通 = 计算行动(行动.普通);
            强化 = 计算行动(行动.强化); 一般 = 计算行动(行动.一般); 加强 = 计算行动(行动.加强);
            扩展 = 计算行动(行动.扩展); 突破 = 计算单日(单日.突破); 输送 = 计算单日(单日.输送);
            纵深 = 计算单日(单日.纵深); 崇拜 = 计算阶段(阶段.崇拜); 舒适 = 计算阶段(阶段.舒适);
            空闲 = 计算阶段(阶段.空闲); 整合 = 计算周期(周期.整合);
        }
        internal static void 保存 (展开结构[] 展开) => 持久.保存(展开);
        internal static void 全部保存 () => 持久.全部保存();
        internal static 展开结构[] 加载 (String 文件名) => 持久.加载(文件名);
    }
}
