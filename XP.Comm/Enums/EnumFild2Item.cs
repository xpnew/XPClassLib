using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XP.Comm.Enums
{
    /// <summary>
    /// 枚举项转换成数据项
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/21 6:34:57	
    /// 
    /// </remarks>
    public class EnumFild2Item
    {

        /// <summary>
        /// 枚举值
        /// </summary>
        public int Value { get; set; }
        /// <summary>
        /// 枚举项名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 显示文本
        /// 枚举只能标注两个数据，所以这个内容是依赖于在枚举字段上面的标签AlaisKeyAttribute实现的
        /// </summary>
        public string DisplayText { get; set; }
    }
}
