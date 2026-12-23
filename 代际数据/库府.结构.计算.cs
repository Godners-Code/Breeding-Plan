using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
                    Int32 开始发射 = (清单[I].注灵时点 + 清单[I].类型.产出起始).分钟;
                    Int32 结束发射 = (清单[I].注灵时点 + 清单[I].类型.产出结束).分钟;
                    if (分钟顺序 < 开始发射) 孕育 += 1; else if (分钟顺序 < 结束发射) 发射 += 1; else 毕器 += 1;
                }
                return new 府库数量结构(孕育, 发射, 毕器);
            }
            internal static DataTable 数量表 (府库数量结构 注灵者数量, 府库数量结构 辅灵者数量, 府库数量结构 合计数量)
            {
                DataTable 表 = new DataTable("数量表"); DataRow 行; 表.Columns.Add("类型", typeof(String));
                表.Columns.Add("孕育", typeof(Int32)); 表.Columns.Add("发射", typeof(Int32));
                表.Columns.Add("毕器", typeof(Int32)); 表.Columns.Add("总量", typeof(Int32));
                行 = 表.NewRow(); 行["类型"] = "注灵者"; 行["孕育"] = 注灵者数量.孕育;
                行["发射"] = 注灵者数量.发射; 行["毕器"] = 注灵者数量.毕器;
                行["总量"] = 注灵者数量.总量; 表.Rows.Add(行);
                行 = 表.NewRow(); 行["类型"] = "辅灵者"; 行["孕育"] = 辅灵者数量.孕育;
                行["发射"] = 辅灵者数量.发射; 行["毕器"] = 辅灵者数量.毕器;
                行["总量"] = 辅灵者数量.总量; 表.Rows.Add(行);
                行 = 表.NewRow(); 行["类型"] = "合计"; 行["孕育"] = 合计数量.孕育;
                行["发射"] = 合计数量.发射; 行["毕器"] = 合计数量.毕器;
                行["总量"] = 合计数量.总量; 表.Rows.Add(行); 表.AcceptChanges(); return 表;
            }
            internal static List<灵媒结构> 育灵分类 (List<灵媒结构> 灵媒, out List<灵媒结构> 辅灵者)
            {
                List<灵媒结构> 注灵者 = new List<灵媒结构>(); 辅灵者 = new List<灵媒结构>();
                for (Int32 I = 0; I < 灵媒.Count; I++)
                    if (灵媒[I].类型.育灵 == 育灵类型.注灵者) 注灵者.Add(灵媒[I]);
                    else 辅灵者.Add(灵媒[I]); return 注灵者;
            }
            internal static 府库类 后续府库 (府库类 前序府库)
            {
                Int32 分钟顺序 = 前序府库.分钟顺序 + 1;
                List<灵媒结构> 新灵媒清单 = 前序府库.注灵者府库;
                List<灵媒结构> 新胎光府库 = 前序府库.辅灵者府库;



                return null;


            }
        }
    }
}
