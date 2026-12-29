namespace BP
{
    public static class 代际数据
    {
        public static 灵力序列结构[] 整合灵力序列;
        public static 灵力输出结构[] 整合灵力输出;
        public static System.Double 注灵灵力输出 (System.Double 灵力留存)
            => 灵力.注灵灵力输出(灵力留存);
        public static 灵媒类型结构 投递, 能量, 扩增, 实干, 漂流, 勤奋, None;
        public static 灵媒类型结构[] 灵媒类型组;
        public static 灵媒注灵结构[] 整合灵媒注灵;
        public static 灵媒结构 创始注灵者;
        public static 灵媒类型结构 匹配灵媒级别 (灵媒级别 级别) => 灵媒.匹配级别类型(级别);
        public static System.Double 灵媒发射 (System.Double 注灵输出, System.Double 辅灵灵力)
            => 灵媒.灵媒发射(注灵输出, 辅灵灵力);
        public static 府库类 初始府库;
        public static 府库类 后序府库 (府库类 前序府库) => 府库类.计算.后序府库(前序府库);
        public static void 初始化 ()
        {
            灵力.初始化(); 灵媒.初始化(); 府库.初始化();
            整合灵力序列 = 灵力.整合灵力序列; 整合灵力输出 = 灵力.整合灵力输出;
            投递 = 灵媒.投递; 能量 = 灵媒.能量; 扩增 = 灵媒.扩增; 实干 = 灵媒.实干;
            漂流 = 灵媒.漂流; 勤奋 = 灵媒.勤奋; None = 灵媒.None; 灵媒类型组 = 灵媒.灵媒类型组;
            整合灵媒注灵 = 灵媒.整合灵媒注灵; 创始注灵者 = 灵媒.创始注灵者; 初始府库 = 府库.初始府库;
        }
    }
}
