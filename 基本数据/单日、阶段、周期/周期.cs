using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BP
{
    internal readonly partial struct 周期结构 { }
    internal static partial class 周期
    {
        private static 阶段结构[] 整合序列 => new 阶段结构[23] {
            阶段.空闲, 阶段.舒适, 阶段.舒适, 阶段.空闲, 阶段.崇拜, 阶段.舒适,
            阶段.崇拜, 阶段.空闲, 阶段.崇拜, 阶段.舒适, 阶段.舒适, 阶段.空闲,
            阶段.崇拜, 阶段.崇拜, 阶段.空闲, 阶段.舒适, 阶段.舒适, 阶段.空闲,
            阶段.崇拜, 阶段.崇拜, 阶段.崇拜, 阶段.舒适, 阶段.崇拜,
        };
        internal static 周期结构 整合;
        private static 周期结构[] 周期组 = new 周期结构[1] { 整合 };
        internal static void 初始化 ()
        { 整合 = new 周期结构("V0", "Integration", 'I', 整合序列); }
    }
}
