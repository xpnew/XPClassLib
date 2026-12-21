using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using XP.Util.ClassTemplate;

namespace XP.Browser.Cef109.Bridges
{
    /// <summary>
    /// 通过单例方式管理桥接子窗体的重复打开问题 BridgeSubMng 的摘要说明
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/13 14:32:21	
    /// 
    /// </remarks>
    public class BridgeSubMng
    {
        #region 快速单例模式

        public static readonly BridgeSubMng _Instance = new BridgeSubMng();

        public static BridgeSubMng Self
        {
            get { return _Instance; }
        }
        #endregion
        #region  基础参数和属性


        public long ItemIndex { get; set; } = 0;


        //public List<Timer4IdItem> Items { get; set; } = new List<Timer4IdItem>();

        public readonly static object _Locker = new object();

        public readonly static Dictionary<string, BridgeSubWin> _Items = new Dictionary<string, BridgeSubWin>();



        private Form _owner;

        #endregion

        #region  构造函数和初始化
        protected BridgeSubMng()
        {
            _Init();
        }


        protected void _Init()
        {
            //_InnerNextTimer.Start();
        }


        #endregion
        #region  内部处理


        #endregion
        #region  外部控制


        public  void SetOwner(Form owner)
        {
            this._owner = owner;
        }

        public BridgeSubWin Open(string name)
        { 
            if(_Items.TryGetValue(name, out BridgeSubWin existing) && !existing.IsDisposed)
            {
                if (existing.WindowState == FormWindowState.Minimized)
                    existing.WindowState = FormWindowState.Normal;
                existing.Activate();
                existing.BringToFront();
                return existing;
            }

            // 创建新实例
            var frm = new BridgeSubWin(name);
            _Items[name] = frm;

            frm.FormClosed += (s, e) => _Items.Remove(name);

            if (_owner != null)
                frm.Show(_owner);
            else
                frm.Show();

            return frm;

        }


        #endregion
    }
}
