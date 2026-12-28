namespace BP
{
    public readonly partial struct 阶段结构 : I基本数据, I数据描述 { }
    internal static partial class 阶段
    {
        private static partial class 序列 { }
        internal static 阶段结构 崇拜, 舒适, 空闲;
        internal static void 初始化 ()
        {
            崇拜 = new 阶段结构("R0", "Worship", 数据符号.崇拜, 数据类型.阶段, 序列.崇拜);
            舒适 = new 阶段结构("R1", "Ease", 数据符号.舒适, 数据类型.阶段, 序列.舒适);
            空闲 = new 阶段结构("R2", "Leisure", 数据符号.空闲, 数据类型.阶段, 序列.空闲);
        }
    }
}
