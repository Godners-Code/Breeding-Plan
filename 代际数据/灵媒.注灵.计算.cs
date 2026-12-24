using System;
using System.Collections.Generic;
using System.Linq;

namespace BP
{
    partial class 灵媒
    {
        private static class S
        {
            private static HashSet<Int32> 计算排除集合 (params List<Int32>[] 排除已选对象)
            => 排除已选对象 is null ? new HashSet<Int32>() :
                new HashSet<Int32>(排除已选对象.SelectMany(Item => Item));
            internal static List<Int32> 优选 (灵力输出结构[] 输出, Int32 单日分组步长,
                Int32 单组选出数量, params List<Int32>[] 排除已选对象)
            {
                HashSet<Int32> 排除集合 = 计算排除集合(排除已选对象);
                return 输出
                    .Where(Item => !排除集合.Contains(Item.周期内输出顺序))
                    .GroupBy(Item => Item.周期内单日顺序 / 单日分组步长)
                    .OrderBy(Group => Group.Key)
                    .SelectMany(Group => Group
                        .OrderByDescending(Item => Item.灵力输出)
                        .ThenBy(Item => Item.周期内输出顺序)
                        .Take(单组选出数量))
                    .Select(Item => Item.周期内输出顺序).ToList();
            }
            internal static List<Int32> 剩余 (灵力输出结构[] 输出, params List<Int32>[] 排除已选对象)
            {
                HashSet<Int32> 排除集合 = 计算排除集合(排除已选对象);
                return 输出.Select(Item => Item.周期内输出顺序).Except(排除集合).ToList();
            }
            internal static void 填充 (灵力输出结构[] 输出, 灵媒注灵结构[] 注灵序列,
                List<Int32> 选中顺序列表, 灵媒级别 级别, 育灵类型 类型)
            {
                for (Int32 I = 0; I < 选中顺序列表.Count; I++)
                {
                    Int32 顺序 = 选中顺序列表[I];
                    灵力输出结构 当前输出 = 输出[选中顺序列表[I]];
                    注灵序列[输出[顺序].周期内输出顺序] = new 灵媒注灵结构(
                        输出[顺序].周期内分钟顺序, 输出[顺序].周期内输出顺序,
                        输出[顺序].灵力输出, 级别, 类型);
                }
            }
        }
        private static 灵媒注灵结构[] 计算注灵序列 (灵力输出结构[] 输出)
        {
            List<Int32>
                投递 = S.优选(输出, 6, 1, null),
                能量 = S.优选(输出, 24, 8, 投递),
                扩增 = S.优选(输出, 12,16, 投递, 能量),
                实干 = S.优选(输出, 48,48, 投递, 能量, 扩增),
                漂流 = S.优选(输出, 12,14, 投递, 能量, 扩增, 实干),
                勤奋 = S.剩余(输出, 投递, 能量, 扩增, 实干, 漂流);

            灵媒注灵结构[] 注灵序列 = new 灵媒注灵结构[输出.Length];

            S.填充(输出, 注灵序列, 投递, 灵媒级别.投递, 育灵类型.注灵者);
            S.填充(输出, 注灵序列, 能量, 灵媒级别.能量, 育灵类型.辅灵者);
            S.填充(输出, 注灵序列, 扩增, 灵媒级别.扩增, 育灵类型.注灵者);
            S.填充(输出, 注灵序列, 实干, 灵媒级别.实干, 育灵类型.辅灵者);
            S.填充(输出, 注灵序列, 漂流, 灵媒级别.漂流, 育灵类型.注灵者);
            S.填充(输出, 注灵序列, 勤奋, 灵媒级别.勤奋, 育灵类型.辅灵者);

            return 注灵序列;
        }
        internal static 灵媒类型结构 匹配级别类型 (灵媒级别 级别)
        {
            switch (级别) 
                {
                case 灵媒级别.投递: return 投递;
                case 灵媒级别.能量: return 能量;
                case 灵媒级别.扩增: return 扩增;
                case 灵媒级别.实干: return 实干;
                case 灵媒级别.漂流: return 漂流;
                case 灵媒级别.勤奋: return 扩增;
                default: return None;
            }
        }
    }
}
