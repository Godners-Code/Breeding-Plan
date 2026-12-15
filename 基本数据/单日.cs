namespace BP
{
    internal readonly partial struct 单日结构 { }
    internal static partial class 单日
    {
        private static partial class 序列 { }
        internal static 单日结构 突破, 输送, 纵深;
        internal static 单日结构[] 全部对象 => new 单日结构[3] { 突破, 输送, 纵深 };
        internal static void 初始化 ()
        {
            突破 = new 单日结构("D0", "Surmount", 'C', 数据类型.单日, 序列.突破);
            输送 = new 单日结构("D1", "Furnish", 'J', 数据类型.单日, 序列.输送);
            纵深 = new 单日结构("D2", "Indepth", 'P', 数据类型.单日, 序列.纵深);
        }
    }
}
