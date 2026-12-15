using System;
using 行动参数 = System.Tuple<System.Double, System.Boolean, System.Boolean>;

namespace BP
{
    partial struct 行动结构 : I基本数据
    {
        public String 识别号 { get; }
        public Int32 持续 { get; } // 分钟
        public String 描述 { get; }
        public Char 符号 { get; }
        public 数据类型 类型 { get; }
        internal Double[] 灵力变动 { get; }  // Delta
        internal Boolean[] 效用产生 { get; } // Utility
        internal Boolean[] 功效输出 { get; } // Effect
        //internal 行动结构 (String 识别号, Int32 持续, String 描述, Char 符号, 数据类型 类型,
        //    Double[] 灵力变动, Boolean[] 效用产生, Boolean[] 功效输出)
        //{
        //    this.识别号 = 识别号; this.持续 = 持续; this.描述 = 描述; this.符号 = 符号; this.类型 = 类型;
        //    this.灵力变动 = 灵力变动; this.效用产生 = 效用产生; this.功效输出 = 功效输出;
        //}
        internal 行动结构 (String 识别号, String 描述, Char 符号, 数据类型 类型, 行动参数[] 行动序列)
        {
            this.识别号 = 识别号; 持续 = 行动序列.Length; this.描述 = 描述; this.符号 = 符号; this.类型 = 类型;
            Double[] 灵力变动 = new Double[持续]; Boolean[] 效用产生 = new Boolean[持续];
            Boolean[] 功效输出 = new Boolean[持续]; for (Int32 I = 0; I < 持续; I++)
            { 灵力变动[I] = 行动序列[I].Item1; 效用产生[I] = 行动序列[I].Item2; 功效输出[I] = 行动序列[I].Item3; }
            this.灵力变动 = 灵力变动; this.效用产生 = 效用产生; this.功效输出 = 功效输出;
        }
    }
}
