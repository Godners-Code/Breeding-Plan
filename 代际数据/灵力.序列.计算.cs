using System;
using System.Collections.Generic;

namespace BP
{
    partial class 灵力
    {        
        internal static Double 注灵灵力输出 (Double 灵力留存)
            => Math.Sign(灵力留存) * 灵力输出系数 * Math.Pow(Math.Abs(灵力留存), 灵力输出指数);
        private static 灵力序列结构[] 计算灵力序列 (展开结构[] 展开)
        {
            List<灵力序列结构> 输出 = new List<灵力序列结构>();
            Double Force = 0D, Nimbus = 0D, Export;
            for (Int32 I = 0; I < 展开.Length; I++)
            {
                Export = 展开[I].功效输出 ? 注灵灵力输出(Nimbus) : 0D;
                Force += 展开[I].灵力变动; Nimbus += Force - Export;
                输出.Add(new 灵力序列结构(
                    展开[I].周期内分钟顺序, 展开[I].周期内单日顺序, 展开[I].单日内分钟顺序, 展开[I].行动符号,
                    展开[I].灵力变动, 展开[I].效用产生, 展开[I].功效输出, Force, Nimbus, Export));
            }
            return 输出.ToArray();
        }
    }
}
