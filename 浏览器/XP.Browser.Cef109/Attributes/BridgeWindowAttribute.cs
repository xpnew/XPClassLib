using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XP.Browser.Cef109.Attributes
{
    /// <summary>
    /// BridgeWindowAttribute 的摘要说明
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/13 14:14:25	
    /// 
    /// </remarks>
    /// <summary>
    /// 标记一个窗体为可通过桥接打开的窗口，并指定前端调用的标识名
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class BridgeWindowAttribute : Attribute
    {
        /// <summary>前端 openWindow('xxx') 里传的标识</summary>
        public string Name { get; }

        /// <summary>窗口标题（可选，用于统一设置 Text）</summary>
        public string Title { get; }

        public BridgeWindowAttribute(string name, string title = null)
        {
            Name = name;
            Title = title;
        }
    }
}
