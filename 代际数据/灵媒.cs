using System;

namespace BP
{
    internal readonly partial struct 灵媒类型结构 : I数据描述 { }
    internal readonly partial struct 灵媒时点 : I数据描述 { }
    internal readonly partial struct 灵媒结构 : I数据描述 { }
    internal readonly partial struct 灵媒注灵结构 : I数据描述 { }    
    internal static partial class 灵媒
    {
        internal const Double 创始辅灵灵力 = 11708.542589492D;
        internal const Double 注灵发射指数 = 0.4920626069D;
        internal static Double 灵媒发射 (Double 注灵输出, Double 辅灵灵力)
            => Math.Pow(注灵输出, 注灵发射指数) * Math.Pow(辅灵灵力, 1D - 注灵发射指数);
        private static partial class 持久 { }
        
        internal static 灵媒类型结构 投递, 能量, 扩增, 实干, 漂流, 勤奋, None;
        internal static 灵媒类型结构[] 灵媒类型组;        
        internal static 灵媒注灵结构[] 整合灵媒注灵;
        internal static 灵媒结构 创始注灵者;
        internal static 灵媒结构 创始辅灵者 (Int32 序号, Int32 分钟顺序)
            => new 灵媒结构(0, 序号, None, 创始辅灵灵力, -1, -1, 分钟顺序 - None.产出起始, 分钟顺序);
        internal static void 保存灵媒 (灵媒结构 灵媒) => 持久.保存灵媒(灵媒);
        internal static void 初始化 ()
        {
            投递 = new 灵媒类型结构(灵媒级别.投递, 7004160, 11427840);
            能量 = new 灵媒类型结构(灵媒级别.能量, 7741440, 10690560);
            扩增 = new 灵媒类型结构(灵媒级别.扩增, 8478720, 9584640);
            实干 = new 灵媒类型结构(灵媒级别.实干, 7372800, 8847360);
            漂流 = new 灵媒类型结构(灵媒级别.漂流, 7741440, 8294400);
            勤奋 = new 灵媒类型结构(灵媒级别.勤奋, 7557120, 8294400);
            None = new 灵媒类型结构(灵媒级别.勤奋, 8847360, 9216000);
            整合灵媒注灵 = 计算注灵序列(灵力.整合灵力输出);
            灵媒类型组 = new 灵媒类型结构[] { 投递, 能量, 扩增, 实干, 漂流, 勤奋 };
            创始注灵者 = new 灵媒结构(0, 0, 投递, 0, -1, -1, 0, -1);            
        }
    }
}
