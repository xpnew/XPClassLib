using CefSharp;
using CefSharp.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VassasCo.Utility.ConfigHelper;
using XP.Browser.Cef109.BrowserWins;
using XP.Browser.Cef109.Options;
using XP.Comm;
using XP.Util;
using XP.Util.Json;

namespace XP.Browser.Cef109.Bridges
{
    /// <summary>
    /// WindowBridge 的摘要说明
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/5 14:58:06	
    /// 
    /// </remarks>
    public class WindowBridge
    {

        private readonly Form _form;
        //private Form _form;


        protected Form ParentForm
        {
            get => _form;
        }
        private ChromiumWebBrowser _browser;
        public WindowBridge(Form form, ChromiumWebBrowser browser)
        {
            _form = form;
            _browser = browser;
            _Init();
        }

        //public WindowBridge() { }


        public WindowBridge(BaseBrowserWin win) : this(win, win.Browser) { _Init(); }

        protected void _Init()
        {

            // 初始化记录
            _lastWindowState = _form.WindowState;

            // ✅ 绑定 Resize 事件
            _form.Resize += OnFormResize;
        }
        private bool _isListening = false; // 防止重复绑定
        // ✅ 新增：由外部在页面加载完成后调用
        public void InitializeWindowStateListener(ChromiumWebBrowser browser)
        {
            if (_browser == null)
            {
                _browser = browser;
            }
            if (_isListening) return; // 防止重复绑定

            _form.Resize += OnFormResize;
            _isListening = true;
        }

        //public void SetOwner(BaseBrowserWin win)
        //{
        //    //   _browser = win.Browser;

        //    _form = win;
        //    _browser = win.Browser;
        //    _Init();
        //}


        #region 窗体 通信
        // 用于记录上一次的状态，防止重复推送
        private FormWindowState _lastWindowState;
        private void OnFormResize(object sender, EventArgs e)
        {
            x.Say("窗体大小改变");
            // 只有当状态真正发生变化时（如 Normal -> Maximized），才推送
            if (_form.WindowState != _lastWindowState)
            {
                _lastWindowState = _form.WindowState;
                PushCurrentWindowState();
            }
        }

        public void PushCurrentWindowState()
        {
            if (_browser == null) return;

            bool isMax = _form.WindowState == FormWindowState.Maximized;
            string script = $"window.OnWindowStateChanged && window.OnWindowStateChanged({isMax.ToString().ToLower()});";

            if (_browser.InvokeRequired)
            {
                _browser.Invoke(new Action(() => _browser.ExecuteScriptAsync(script)));
            }
            else
            {
                _browser.ExecuteScriptAsync(script);
            }
        }

        // ==========================================
        // 核心封装：跨线程执行器
        // ==========================================

        /// <summary>
        /// 在 UI 线程执行无返回值的操作
        /// </summary>
        protected void RunOnUi(Action action)
        {
            if (_form.InvokeRequired)
            {
                _form.Invoke(action);
            }
            else
            {
                action();
            }
        }

        /// <summary>
        /// 在 UI 线程执行有返回值的操作
        /// </summary>
        protected T RunOnUi<T>(Func<T> func)
        {
            if (_form.InvokeRequired)
            {
                return (T)_form.Invoke(func);
            }
            else
            {
                return func();
            }
        }

        #region 窗口管理、窗体状态


        // 对应 BwGetStatusAsync('IsMax')
        public bool IsMax()
        {
            return _form.WindowState == FormWindowState.Maximized;
        }

        public void Close()
        {
            x.Say("关闭窗口");
            RunOnUi(() =>
            {
                _form.Close();
            });
        }

        // 对应 BwInvokeAsync('SetMax', {Value: true})
        // 接收 JSON 字符串
        public void SetMax(string jsonParams)
        {
            // 使用 Newtonsoft.Json 或 System.Text.Json 解析
            // 假设解析出 Value = true
            dynamic param = JsonHelper.ToAnyObject(jsonParams);
            bool isMax = param.Value;
            RunOnUi(() =>
            {
                _form.WindowState = isMax ? FormWindowState.Maximized : FormWindowState.Normal;
            });
            //if (isMax)
            //    _form.WindowState = FormWindowState.Maximized;
            //else
            //    _form.WindowState = FormWindowState.Normal;
        }


        public void ShowMessage(string jsonParams)
        {
            dynamic param = JsonHelper.ToAnyObject(jsonParams);
            string msg = param.Message;

            RunOnUi(() =>
            {
                MessageBox.Show(msg);
            });
        }


        public void SwitchMax()
        {
            x.Say("切换窗体状态" + _form.WindowState);
            RunOnUi(() =>
            {
                if (_form.WindowState == FormWindowState.Maximized)
                    _form.WindowState = FormWindowState.Normal;
                else
                    _form.WindowState = FormWindowState.Maximized;
            });

        }


        // 示例：如果 JS 需要获取 C# 端的某个 UI 状态（带返回值）
        public string GetWindowTitle(string jsonParams)
        {
            // 使用泛型版本获取返回值
            string title = RunOnUi(() => _form.Text);
            return title;
        }
        #endregion
        #region 拖放标题栏

        [DllImport("user32.dll")]
        private static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        /// <summary>
        /// 让窗体进入系统拖动状态（模拟按住标题栏）
        /// </summary>
        public void StartDrag()
        {
            // 必须在 UI 线程执行
            _form.Invoke((MethodInvoker)(() =>
            {
                ReleaseCapture();
                SendMessage(_form.Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
            }));
        }


        #endregion

        #endregion

        #region 打开子窗体


        public CommMsg OpenSubWin(string jsonParams)
        {

            var msg = new CommMsg();


            x.Say("传入参数： " + jsonParams);
            x.Say("传入参数： " + jsonParams.GetString());

            dynamic param = JsonHelper.ToAnyObject(jsonParams);


            string name = DynamicAnalyze.Get<string>(param, "Name", "error");


            x.Say($"OpenSubWin Name: {name}");

            if ("error" == name)
            {
                msg.SetFail("错误的参数，Name不能为空");
                return msg;
            }


            // 窗体创建与显示必须回到 UI 线程
            RunOnUi(() =>
            {
                var win = BridgeSubMng.Self.Open(name);
                //win?.Show(_form);   // 如果 Open 内部没 Show，这里补上
            });

            msg.SetOk("完成");

            return msg;

        }




        #endregion



        #region  设置页面



        #endregion

        public string TestGetJson(string jsonParams)
        {
            x.Say("传入参数： " + jsonParams);
            x.Say("传入参数： " + jsonParams.GetString());



            dynamic param = JsonHelper.ToAnyObject(jsonParams);

            //x.Say("Name: " + param.Name);
            //x.Say("Id: " + param.Id);
            // 【完美运行】：虽然 param 是 dynamic，但它会隐式转换为 object 传递给扩展方法
            // 编译器不再报错，且运行时能安全获取值
            string name = DynamicAnalyze.Get<string>(param, "Name", "未知用户");
            int id = DynamicAnalyze.Get<int>(param, "Id", -1);

            x.Say($"Name: {name}, Id: {id}");

            return "{\"Name\":\"XP\"}";
        }


    }
}

