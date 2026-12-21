using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XP.Browser.Cef109.BrowserWins;

namespace XP.Browser.Cef109.Bridges
{
    /// <summary>
    /// 通过桥接打开的子窗体 BridgeSubWin 的摘要说明
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/13 14:16:15	
    /// 
    /// </remarks>
    public class BridgeSubWin : WithKeyBorwser
    {


        public string HtmlName { get; set; }

        public BridgeSubWin(string  name): base()
        {
            HtmlName = name;
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string htmlPath = Path.Combine(baseDir, "www", HtmlName + ".html");
            if (!File.Exists(htmlPath))
            {
                x.Say($"[SubWin] 页面不存在，回退到 none.html：{htmlPath}");
                htmlPath = Path.Combine(baseDir, "www", "none.html");
            }

            string LocalPath = new Uri(htmlPath).AbsoluteUri;

            this.Url = LocalPath;

            //txtAddress = new TextBox { Dock = DockStyle.Bottom };
            this._WB = BridgeFactory.Create(this, "SubWin"); //new WindowBridge(this);

            InitializeBrowser();

            _Init();
        }

    }
}
