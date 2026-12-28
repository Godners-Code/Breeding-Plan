using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;

namespace BP
{
    partial class 府库类
    {
        partial struct 计算
        {
            internal static 府库数量结构 清单数量 (Int32 分钟顺序, List<灵媒结构> 清单)
            {
                Int32 孕育 = 0, 发射 = 0, 毕器 = 0;
                for (Int32 I = 0; I < 清单.Count; I++)
                {
                    Int32 开始发射 = 清单[I].注灵时点 + 清单[I].类型.产出起始;
                    Int32 结束发射 = 清单[I].注灵时点 + 清单[I].类型.产出结束;
                    if (分钟顺序 < 开始发射) 孕育 += 1; else if (分钟顺序 < 结束发射) 发射 += 1; else 毕器 += 1;
                }
                return new 府库数量结构(孕育, 发射, 毕器);
            }
            internal static DataTable 数量表 (府库数量结构 注灵者数量, 府库数量结构 辅灵者数量, 府库数量结构 合计数量)
            {
                DataTable 表 = new DataTable("数量表"); 表.Columns.Add("类型", typeof(String));
                表.Columns.Add("孕育", typeof(Int32)); 表.Columns.Add("发射", typeof(Int32));
                表.Columns.Add("毕器", typeof(Int32)); 表.Columns.Add("总量", typeof(Int32));
                void 新行 (String 类型, 府库数量结构 数量)
                    => 表.Rows.Add(类型, 数量.孕育, 数量.发射, 数量.毕器, 数量.总量);
                新行("注灵者", 注灵者数量); 新行("辅灵者", 辅灵者数量); 新行("合计", 合计数量);
                表.AcceptChanges(); return 表;
            }
            internal static List<灵媒结构> 育灵分类 (List<灵媒结构> 灵媒, out List<灵媒结构> 辅灵者)
            {
                List<灵媒结构> 注灵者 = new List<灵媒结构>(); 辅灵者 = new List<灵媒结构>();
                for (Int32 I = 0; I < 灵媒.Count; I++)
                    if (灵媒[I].类型.育灵 == 育灵类型.注灵者) 注灵者.Add(灵媒[I]);
                    else 辅灵者.Add(灵媒[I]); return 注灵者;
            }
            private static Int32 获取最大序号 (List<灵媒结构> 灵媒清单)
                => 灵媒清单.Select(灵媒 => 灵媒.序号).DefaultIfEmpty(0).Max();
            private static Boolean 处于中间 (Int32 值, Int32 甲, Int32 乙)
                => 甲 <= 乙 ? 值 >= 甲 && 值 <= 乙 : 值 >= 乙 && 值 <= 甲;
            private static Boolean 注灵 (Int32 周期内分钟顺序, out 灵媒注灵结构 注入灵媒)
            {
                for (Int32 I = 0; I < 灵媒.整合灵媒注灵.Length; I++)
                    if (灵媒.整合灵媒注灵[I].周期内分钟顺序 == 周期内分钟顺序)
                    { 注入灵媒 = 灵媒.整合灵媒注灵[I]; return true; }
                注入灵媒 = 灵媒注灵结构.Null; return false;
            }
            private static Boolean 查找辅灵者 (Int32 分钟顺序, Int32 最大序号,
                List<灵媒结构> 辅灵者清单, out 灵媒结构 辅灵者)
            {
                List<灵媒结构> 候选辅灵者 = new List<灵媒结构>();
                
                for (Int32 I = 0; I < 辅灵者清单.Count; I++)
                {                    
                    灵媒结构 当前辅灵者 = 辅灵者清单[I];
                    if (当前辅灵者.辅灵起始 != -1) continue;
                    Int32 产出起始 = 当前辅灵者.注灵时点 + 当前辅灵者.类型.产出起始;
                    Int32 产出结束 = 当前辅灵者.注灵时点 + 当前辅灵者.类型.产出结束;
                    if (!处于中间(分钟顺序, 产出起始, 产出结束)) continue;
                    Debug.WriteLine($"{当前辅灵者.序号}==={当前辅灵者.辅灵起始}=={产出起始}<{分钟顺序}>{产出结束}");
                    候选辅灵者.Add(当前辅灵者);
                }
                if (候选辅灵者.Count == 0) { 辅灵者 = 灵媒.创始辅灵者(最大序号 + 1, 分钟顺序); return false; }
                Int32 最小注灵时点 = Int32.MaxValue, 辅灵者索引 = 0;
                for (Int32 I = 0; I < 候选辅灵者.Count; I++) // 
                {
                    灵媒结构 当前候选者 = 候选辅灵者[I];
                    if (当前候选者.注灵时点 < 最小注灵时点)
                    { 最小注灵时点 = 当前候选者.注灵时点; 辅灵者索引 = I; }
                }
                辅灵者 = 候选辅灵者[辅灵者索引]; return true;
            }
            private static Double 灵媒发射 (Double 注灵输出, Double 辅灵灵力)
                => 灵媒.灵媒发射(注灵输出, 辅灵灵力);
            private static 灵媒类型结构 匹配级别类型 (灵媒注灵结构 灵媒注灵)
                => 灵媒.匹配级别类型(灵媒注灵.级别);
            internal static 府库类 后序府库 (府库类 前序府库)
            {
                Int32 后序分钟顺序 = 前序府库.分钟顺序 + 1;
                List<灵媒结构> 后序注灵清单 = 前序府库.注灵者府库, 后序辅灵清单 = 前序府库.辅灵者府库;
                Int32 最大序号 = Math.Max(获取最大序号(前序府库.注灵者府库), 获取最大序号(前序府库.辅灵者府库));
                // 扫描注灵
                for (Int32 I = 0; I < 前序府库.注灵者府库.Count; I++)
                {
                    灵媒结构 当前注灵者 = 前序府库.注灵者府库[I];
                    // 判断是否注灵
                    Int32 产出起始 = 当前注灵者.注灵时点 + 当前注灵者.类型.产出起始;
                    Int32 产出结束 = 当前注灵者.注灵时点 + 当前注灵者.类型.产出结束;
                    if (!处于中间(后序分钟顺序, 产出起始, 产出结束)) continue;
                    Int32 周期内分钟顺序 = (后序分钟顺序 - 产出起始) % (Int32)育灵类型.注灵者;
                    if (!注灵(周期内分钟顺序, out 灵媒注灵结构 注入灵媒)) continue;
                    // 发生注灵
                    else
                    {   // 查找、添加辅灵者
                        Boolean 存在辅灵者 = 查找辅灵者(后序分钟顺序,
                            最大序号, 前序府库.辅灵者府库, out 灵媒结构 选中辅灵者);
                        if (存在辅灵者)
                        { 后序辅灵清单.Remove(选中辅灵者); 后序辅灵清单.Add(选中辅灵者.开始辅灵(后序分钟顺序)); }
                        else { 最大序号++; 后序辅灵清单.Add(选中辅灵者); }                        
                        // 添加新灵媒
                        Double 次代注入灵力 = 灵媒发射(
                            注入灵媒.注入灵力 + 当前注灵者.注入灵力, 选中辅灵者.注入灵力);
                        灵媒结构 次代灵媒 = new 灵媒结构(
                            当前注灵者.代际 + 1, ++最大序号, 匹配级别类型(注入灵媒), 次代注入灵力,
                            当前注灵者.序号, 选中辅灵者.序号, 后序分钟顺序, -1);
                        if (注入灵媒.育灵 == 育灵类型.注灵者) 后序注灵清单.Add(次代灵媒);
                        else 后序辅灵清单.Add(次代灵媒);
                    }
                }
                // 扫描辅灵结束
                for (Int32 I = 0; I < 前序府库.辅灵者府库.Count; I++)
                {
                    灵媒结构 当前辅灵者 = 前序府库.辅灵者府库[I];
                    if (当前辅灵者.辅灵起始 == -1) continue;
                    if (后序分钟顺序 > 当前辅灵者.辅灵起始 + (Int32)育灵类型.辅灵者)
                    { 后序辅灵清单.Remove(当前辅灵者); 后序辅灵清单.Add(当前辅灵者.结束辅灵()); }
                }
                return new 府库类(后序分钟顺序, 后序注灵清单, 后序辅灵清单);
            }
            internal static 府库类 连续后推 (府库类 起始府库, Int32 计算终点)
            {
                府库类 输出 = 起始府库;
                for (Int32 I = 起始府库.分钟顺序; I < 计算终点; I++) 输出 = 输出.后序府库();
                return 输出;
            }
        }
    }
}
