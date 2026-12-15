namespace BP
{
    internal readonly partial struct 阶段结构 { }
    internal static partial class 阶段
    {
        private static partial class 序列 { }
        internal static 阶段结构 崇拜, 舒适, 空闲;
        internal static 阶段结构[] 全部对象 => new 阶段结构[3] { 崇拜, 舒适, 空闲 };
        internal static void 初始化 ()
        {
            崇拜 = new 阶段结构("R0", "Worship", 'W', 数据类型.阶段, 序列.崇拜);
            舒适 = new 阶段结构("R1", "Ease", 'Q', 数据类型.阶段, 序列.舒适);
            空闲 = new 阶段结构("R2", "Leisure", 'K', 数据类型.阶段, 序列.空闲);
        }
    }
}
