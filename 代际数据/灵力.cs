using System;

namespace BP
{
    internal readonly partial struct 灵力序列结构 : I数据描述 { }
    internal readonly partial struct 灵力序列描述 { }
    internal readonly partial struct 灵力输出结构 : I数据描述 { }
    internal readonly partial struct 灵力输出描述 { }
    internal static partial class 灵力
    {
        private const Double 灵力输出系数 = 6.147D, 灵力输出指数 = 0.804D;
        private static partial class 持久 { }
        internal static 灵力序列结构[] 整合灵力序列;
        internal static 灵力输出结构[] 整合灵力输出;

        internal static void 初始化 ()
        {
            整合灵力序列 = 计算灵力序列(基本数据.整合展开);
            整合灵力输出 = 计算灵力输出(整合灵力序列);
        }
    }
}
