namespace BP
{
    public readonly partial struct 单日结构 : I基本数据, I数据描述 { }
    internal static partial class 单日
    {
        private static partial class 序列 { }
        internal static 单日结构 突破, 输送, 纵深;
        internal static void 初始化 ()
        {
            突破 = new 单日结构("D0", "Surmount", 数据符号.突破, 数据类型.单日, 序列.突破);
            输送 = new 单日结构("D1", "Furnish", 数据符号.输送, 数据类型.单日, 序列.输送);
            纵深 = new 单日结构("D2", "Indepth", 数据符号.纵深, 数据类型.单日, 序列.纵深);
        }
    }
}
