namespace BP
{
    partial class 灵媒
    {
        internal const System.Double 创始辅灵灵力 = 11708.542589492D;
        internal const System.Double 注灵发射指数 = 0.4920626069D;
        internal static System.Double 灵媒发射 (System.Double 注灵输出, System.Double 辅灵灵力)
            => System.Math.Pow(注灵输出, 注灵发射指数) * System.Math.Pow(辅灵灵力, 1D - 注灵发射指数);
        internal static 灵媒结构 创始辅灵者 (System.Int32 序号, System.Int32 分钟顺序)
            => new 灵媒结构(0, 序号, None, 创始辅灵灵力, -1, -1, 分钟顺序 - None.产出起始, 分钟顺序);
    }
}
