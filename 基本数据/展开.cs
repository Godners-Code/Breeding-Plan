using System;

namespace BP
{
    internal readonly partial struct 展开结构 
    {
        private static String TF (Boolean V) => V ? "T" : "F";
    }
    internal static partial class 展开
    {
        internal static 展开结构[] 突破, 输送, 纵深, 崇拜, 舒适, 空闲, 整合;
        internal static void 初始化 ()
        {
            突破 = 计算单日(单日.突破); 输送 = 计算单日(单日.输送); 纵深 = 计算单日(单日.纵深);
            崇拜 = 计算阶段(阶段.崇拜); 舒适 = 计算阶段(阶段.舒适); 空闲 = 计算阶段(阶段.空闲);
            整合 = 计算周期(周期.整合);
        }
    }
}
