namespace BP
{
    internal readonly partial struct 单日结构 { }
    internal static partial class 单日
    {
        private static 行动结构[] 突破序列 => new 行动结构[12] {
            行动.初始, 行动.常规, 行动.缓冲, 行动.常规, 行动.特种, 行动.常规,
            行动.常规, 行动.终结, 行动.特种, 行动.常规, 行动.普通, 行动.常规
        };
        private static 行动结构[] 输送序列 => new 行动结构[10] {
            行动.初始, 行动.一般, 行动.缓冲, 行动.加强, 行动.常规,
            行动.终结, 行动.特种, 行动.特种, 行动.普通, 行动.特种
        };
        private static 行动结构[] 纵深序列 => new 行动结构[8] {
            行动.初始, 行动.一般, 行动.缓冲, 行动.扩展,
            行动.终结, 行动.特种, 行动.强化, 行动.常规
        };
        internal static 单日结构 突破, 输送, 纵深;
        private static 单日结构[] 单日组 = new 单日结构[3] { 突破, 输送, 纵深 };
        internal static void 初始化 ()
        {
            突破 = new 单日结构("D0", "Surmount", 'C', 突破序列);
            输送 = new 单日结构("D1", "Furnish", 'J', 输送序列);
            纵深 = new 单日结构("D2", "Indepth", 'P', 纵深序列);
        }
    }
}
