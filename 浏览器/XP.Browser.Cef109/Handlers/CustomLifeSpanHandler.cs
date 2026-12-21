using CefSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XP.Browser.Cef109.Handlers
{
    /// <summary>
    /// CustomLifeSpanHandler 的摘要说明
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/10/17 14:40:57	
    /// 
    /// </remarks>
    public class CustomLifeSpanHandler : ILifeSpanHandler
    {
        public bool OnBeforePopup(IWebBrowser browserControl, IBrowser browser, IFrame frame,
            string targetUrl, string targetFrameName, WindowOpenDisposition targetDisposition,
            bool userGesture, IPopupFeatures popupFeatures, IWindowInfo windowInfo,
            IBrowserSettings browserSettings, ref bool noJavascriptAccess, out IWebBrowser newBrowser)
        {
            // 弹窗不阻止，让页面自己处理跳转
            newBrowser = null;
            return false;
        }

        public void OnAfterCreated(IWebBrowser browserControl, IBrowser browser) { }
        public bool OnClose(IWebBrowser browserControl, IBrowser browser) { return false; }
        public void OnRenderProcessTerminated(IWebBrowser browserControl, IBrowser browser,
            CefSharp.CefTerminationStatus status)
        { }

        //public void OnAfterCreated(IWebBrowser b, IBrowser br) { }
        public bool DoClose(IWebBrowser b, IBrowser br) => false;
        public void OnBeforeClose(IWebBrowser b, IBrowser br) { }
    }

}
