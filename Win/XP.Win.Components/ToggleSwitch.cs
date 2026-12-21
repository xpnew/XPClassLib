using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace XP.Win.Components
{
    /// <summary>
    /// 滑动开关控件
    /// </summary>
    /// <remarks>
    /// 作    者：Administrator
    /// 创建时间：2026/12/21 11:57:36	
    /// 
    /// </remarks>
    public class ToggleSwitch : CheckBox
    {
        #region 字段和属性

        private Timer _animTimer;
        private float _thumbPosition = 0f;  // 滑块位置 0~1
        private bool _animating = false;

        /// <summary>
        /// 开启时的颜色
        /// </summary>
        [Category("外观"), Description("开启时的轨道颜色")]
        public Color OnColor { get; set; } = Color.FromArgb(94, 148, 255);

        /// <summary>
        /// 关闭时的颜色
        /// </summary>
        [Category("外观"), Description("关闭时的轨道颜色")]
        public Color OffColor { get; set; } = Color.FromArgb(155, 155, 155);

        /// <summary>
        /// 滑块颜色
        /// </summary>
        [Category("外观"), Description("滑块颜色")]
        public Color ThumbColor { get; set; } = Color.White;

        /// <summary>
        /// 是否显示文字
        /// </summary>
        [Category("外观"), Description("是否在开关旁显示文字")]
        public bool ShowText { get; set; } = false;

        /// <summary>
        /// 动画速度（毫秒/帧）
        /// </summary>
        [Category("行为"), Description("动画帧间隔，越小越快")]
        public int AnimationSpeed { get; set; } = 15;

        #endregion

        #region 构造函数

        public ToggleSwitch()
        {
            this.Appearance = Appearance.Button;
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(56, 26);
            this.Cursor = Cursors.Hand;
            this.TextAlign = ContentAlignment.MiddleCenter;

            // 开启双缓冲
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.UserPaint |
                          ControlStyles.ResizeRedraw, true);

            // 初始化动画定时器
            _animTimer = new Timer();
            _animTimer.Interval = AnimationSpeed;
            _animTimer.Tick += AnimTimer_Tick;

            // 初始滑块位置
            _thumbPosition = this.Checked ? 1f : 0f;
        }

        #endregion

        #region 动画逻辑

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            StartAnimation();
        }

        private void StartAnimation()
        {
            if (_animating) return;
            _animating = true;
            _animTimer.Start();
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            float target = this.Checked ? 1f : 0f;
            float step = 0.1f;  // 每帧移动10%

            if (this.Checked)
            {
                _thumbPosition = Math.Min(_thumbPosition + step, target);
                if (_thumbPosition >= target)
                {
                    _thumbPosition = target;
                    _animTimer.Stop();
                    _animating = false;
                }
            }
            else
            {
                _thumbPosition = Math.Max(_thumbPosition - step, target);
                if (_thumbPosition <= target)
                {
                    _thumbPosition = target;
                    _animTimer.Stop();
                    _animating = false;
                }
            }

            this.Invalidate();
        }

        #endregion

        #region 绘制

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int trackHeight = this.Height - 6;
            int trackWidth = this.Width - 2;
            int thumbRadius = trackHeight / 2 - 2;
            int thumbDiameter = thumbRadius * 2;

            // 轨道圆角矩形
            var trackRect = new Rectangle(1, 3, trackWidth, trackHeight);

            // 根据动画进度混合颜色
            Color trackColor = BlendColor(OffColor, OnColor, _thumbPosition);

            using (var trackBrush = new SolidBrush(trackColor))
            {
                g.FillEllipse(trackBrush, trackRect);
            }

            // 滑块位置（带动画）
            int thumbX = (int)(1 + thumbRadius + (_thumbPosition * (trackWidth - thumbDiameter - 2)));
            int thumbY = 3 + thumbRadius;

            var thumbRect = new Rectangle(thumbX - thumbRadius, thumbY - thumbRadius,
                                           thumbDiameter, thumbDiameter);

            using (var thumbBrush = new SolidBrush(ThumbColor))
            {
                g.FillEllipse(thumbBrush, thumbRect);
            }

            // 显示文字（可选）
            if (ShowText && !string.IsNullOrEmpty(this.Text))
            {
                using (var textBrush = new SolidBrush(this.ForeColor))
                {
                    var textRect = new Rectangle(this.Width + 5, 0,
                                                  TextRenderer.MeasureText(this.Text, this.Font).Width + 10,
                                                  this.Height);
                    TextRenderer.DrawText(g, this.Text, this.Font, textRect, this.ForeColor,
                                          TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
            }
        }

        /// <summary>
        /// 颜色混合
        /// </summary>
        private Color BlendColor(Color from, Color to, float factor)
        {
            int r = (int)(from.R + (to.R - from.R) * factor);
            int g = (int)(from.G + (to.G - from.G) * factor);
            int b = (int)(from.B + (to.B - from.B) * factor);
            return Color.FromArgb(r, g, b);
        }

        #endregion

        #region 释放

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer?.Stop();
                _animTimer?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}

