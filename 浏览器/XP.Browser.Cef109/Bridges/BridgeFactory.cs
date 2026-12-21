using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XP.Browser.Cef109.BrowserWins;
using XP.Util;
using XP.Util.Configs;

namespace XP.Browser.Cef109.Bridges
{
    /// <summary>
    /// BridgeFactory 的摘要说明
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/15 12:00:43	
    /// 
    /// </remarks>
    public static class BridgeFactory
    {

        public static WindowBridge Create(BaseBrowserWin owner, string cfgName)
        { 
            var wb = CreateNew(cfgName, owner);
            if(null != wb)
            {              
                //wb.SetOwner(owner);
                return wb;
            }
            return new WindowBridge(owner);
        }       
        public static WindowBridge CreateNew(string cfgName, BaseBrowserWin owner)
        {
            string cfg = ConfigReader.Self.GetKeyGroupValue("WindowBridgeDefs", cfgName);
            var wb = InstanceBuilder.CreateTargetObj(cfg, owner);
            if(null  == wb)
            {
                return null;
            }
            if(wb is WindowBridge wb2)
            {
                return wb2;
            }
            return null;
        }


    }
}
