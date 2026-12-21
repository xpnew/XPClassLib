using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.Design;



namespace XP.Win.Components
{


    /// <summary>
    /// 滑动开关控件（Layer UI 风格）
    /// 轨道为圆角矩形，文字显示在滑块与轨道边缘之间，整个控件可点击切换。
    /// 继承自 Control，无基类残留绘制，支持数据绑定。
    /// </summary>
    [Designer(typeof(LayerSwitchDesigner))]
    public class LayerSwitch : Control
    {
        #region 私有字段

        /// <summary>动画定时器</summary>
        private Timer _animTimer;

        /// <summary>滑块当前位置，0=最左（关闭），1=最右（开启）</summary>
        private float _thumbPosition = 0f;

        /// <summary>动画是否正在进行中</summary>
        private bool _animating = false;

        /// <summary>内部存储 Checked 状态</summary>
        private bool _checked = false;

        #endregion

        #region 核心属性

        /// <summary>
        /// 开关状态。true=开启，false=关闭。
        /// 支持数据绑定，修改此属性会触发 CheckedChanged 事件并启动动画。
        /// </summary>
        [Category("行为"), Description("开关状态，true=开启，false=关闭"), DefaultValue(false)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    OnCheckedChanged(EventArgs.Empty);
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// 开关状态变化事件
        /// </summary>
        [Category("行为"), Description("开关状态变化时触发")]
        public event EventHandler CheckedChanged;

        /// <summary>
        /// 触发 CheckedChanged 事件并启动动画
        /// </summary>
        protected virtual void OnCheckedChanged(EventArgs e)
        {
            //base.OnCheckedChanged(e);
            CheckedChanged?.Invoke(this, e);
            StartAnimation();
        }

        #endregion

        #region 外观属性

        /// <summary>轨道宽度（像素）</summary>
        [Category("外观"), Description("轨道宽度（像素）"), DefaultValue(60)]
        public int TrackWidth
        {
            get => _trackWidth;
            set
            {
                _trackWidth = value;
                ApplySize();
            }
        }
        private int _trackWidth = 60;

        /// <summary>轨道高度（像素），滑块大小自动根据此值计算</summary>
        [Category("外观"), Description("轨道高度（像素）"), DefaultValue(30)]
        public int TrackHeight
        {
            get => _trackHeight;
            set
            {
                _trackHeight = value;
                ApplySize();
            }
        }
        private int _trackHeight = 30;

        /// <summary>开启时的轨道颜色</summary>
        [Category("外观"), Description("开启时的轨道颜色")]
        public Color OnColor { get; set; } = Color.FromArgb(94, 148, 255);

        /// <summary>关闭时的轨道颜色</summary>
        [Category("外观"), Description("关闭时的轨道颜色")]
        public Color OffColor { get; set; } = Color.FromArgb(155, 155, 155);

        /// <summary>滑块颜色</summary>
        [Category("外观"), Description("滑块颜色")]
        public Color ThumbColor { get; set; } = Color.White;

        /// <summary>开启时显示的文字</summary>
        [Category("外观"), Description("开启时显示的文字")]
        public string OnText { get; set; } = "开启";

        /// <summary>关闭时显示的文字</summary>
        [Category("外观"), Description("关闭时显示的文字")]
        public string OffText { get; set; } = "关闭";

        /// <summary>轨道内文字颜色</summary>
        [Category("外观"), Description("轨道内文字颜色")]
        public Color TextColor { get; set; } = Color.White;

        /// <summary>轨道内文字字体，为 null 时使用控件字体</summary>
        [Category("外观"), Description("轨道内文字字体，为 null 时使用控件字体")]
        public Font TextFont { get; set; } = null;

        /// <summary>圆角半径，-1 表示自动取高度的一半（全圆角）</summary>
        [Category("外观"), Description("圆角半径，-1表示自动（高度的一半）"), DefaultValue(-1)]
        public int CornerRadius { get; set; } = -1;

        #endregion

        #region 行为属性

        /// <summary>动画帧间隔（毫秒），越小动画越快</summary>
        [Category("行为"), Description("动画帧间隔（毫秒），越小动画越快"), DefaultValue(15)]
        public int AnimationSpeed { get; set; } = 15;

        #endregion

        #region 构造函数

        /// <summary>
        /// 初始化 LayerSwitch 控件
        /// </summary>
        public LayerSwitch()
        {
            // 开启自绘，完全接管绘制逻辑
            this.SetStyle(ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.ResizeRedraw |
                          ControlStyles.SupportsTransparentBackColor, true);

            // 初始尺寸由 TrackWidth 和 TrackHeight 决定
            this.Size = new Size(TrackWidth, TrackHeight);
            this.Cursor = Cursors.Hand;
            this.BackColor = Color.Transparent;

            // 初始化动画定时器
            _animTimer = new Timer();
            _animTimer.Interval = AnimationSpeed;
            _animTimer.Tick += AnimTimer_Tick;

            // 根据初始 Checked 状态设置滑块位置
            _thumbPosition = this.Checked ? 1f : 0f;
        }

        #endregion

        #region 尺寸与布局

        /// <summary>
        /// 根据 TrackWidth 和 TrackHeight 属性自动计算控件首选尺寸
        /// </summary>
        public override Size GetPreferredSize(Size proposedSize)
        {
            return new Size(TrackWidth, TrackHeight);
        }

        /// <summary>
        /// TrackWidth 或 TrackHeight 变化时自动调整控件尺寸
        /// </summary>
        private void ApplySize()
        {
            this.Size = new Size(TrackWidth, TrackHeight);
        }

        #endregion

        #region 交互逻辑

        /// <summary>
        /// 点击控件时切换开关状态
        /// </summary>
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !Checked;
        }

        #endregion

        #region 动画逻辑

        /// <summary>
        /// 启动动画定时器
        /// </summary>
        private void StartAnimation()
        {
            if (_animating) return;
            _animating = true;
            _animTimer.Start();
        }

        /// <summary>
        /// 动画定时器回调，每帧推进滑块位置
        /// </summary>
        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            float target = this.Checked ? 1f : 0f;
            float step = 0.08f;  // 每帧移动 8%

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

        /// <summary>
        /// 完全自绘：背景 → 轨道 → 文字 → 滑块
        /// 不调用 base.OnPaint，彻底阻止基类绘制
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // ===== 1. 填充背景 =====
            var bgColor = this.BackColor == Color.Transparent
                ? (this.Parent?.BackColor ?? SystemColors.Control)
                : this.BackColor;
            using (var bgBrush = new SolidBrush(bgColor))
            {
                g.FillRectangle(bgBrush, this.ClientRectangle);
            }

            // ===== 2. 计算轨道和滑块尺寸 =====
            // 轨道四周留 2px 边距
            int trackX = 2;
            int trackY = 2;
            int trackW = this.Width - 4;
            int trackH = this.Height - 4;
            int cornerRadius = CornerRadius >= 0 ? CornerRadius : trackH / 2;

            // 滑块直径 = 轨道高度 - 4px（上下各留 2px）
            int thumbSize = trackH - 4;

            // ===== 3. 画轨道（圆角矩形）=====
            Color trackColor = BlendColor(OffColor, OnColor, _thumbPosition);
            using (var trackPath = CreateRoundedRect(trackX, trackY, trackW, trackH, cornerRadius))
            using (var trackBrush = new SolidBrush(trackColor))
            {
                g.FillPath(trackBrush, trackPath);
            }

            // ===== 4. 计算滑块位置（文字需要用到）=====
            int thumbX = GetThumbX(trackX, trackW, thumbSize, _thumbPosition);
            int thumbY = trackY + (trackH - thumbSize) / 2;

            // ===== 5. 画轨道内文字（在滑块另一侧）=====
            string displayText = this.Checked ? OnText : OffText;
            if (!string.IsNullOrEmpty(displayText))
            {
                Rectangle textRect;
                if (this.Checked)
                {
                    // 开启：滑块在右，文字在左
                    textRect = new Rectangle(trackX + 6, trackY, thumbX - trackX - 8, trackH);
                }
                else
                {
                    // 关闭：滑块在左，文字在右
                    textRect = new Rectangle(thumbX + thumbSize + 2, trackY,
                                              trackX + trackW - thumbX - thumbSize - 8, trackH);
                }

                if (textRect.Width > 8)  // 空间足够才画
                {
                    Font font = TextFont ?? this.Font;
                    TextRenderer.DrawText(g, displayText, font, textRect, TextColor,
                                          TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }

            // ===== 6. 画滑块（最后画，覆盖在文字之上）=====
            using (var thumbPath = CreateRoundedRect(thumbX, thumbY, thumbSize, thumbSize, thumbSize / 2))
            using (var thumbBrush = new SolidBrush(ThumbColor))
            {
                g.FillPath(thumbBrush, thumbPath);
            }
        }

        /// <summary>
        /// 根据动画进度计算滑块左上角 X 坐标
        /// </summary>
        private int GetThumbX(int trackX, int trackWidth, int thumbSize, float position)
        {
            int startX = trackX + 2;
            int endX = trackX + trackWidth - thumbSize - 2;
            return (int)(startX + position * (endX - startX));
        }

        /// <summary>
        /// 创建圆角矩形路径
        /// </summary>
        private GraphicsPath CreateRoundedRect(int x, int y, int width, int height, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(x, y, diameter, diameter, 180, 90);
            path.AddArc(x + width - diameter, y, diameter, diameter, 270, 90);
            path.AddArc(x + width - diameter, y + height - diameter, diameter, diameter, 0, 90);
            path.AddArc(x, y + height - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        /// <summary>
        /// 两个颜色之间按 factor（0~1）线性混合
        /// </summary>
        private Color BlendColor(Color from, Color to, float factor)
        {
            int r = (int)(from.R + (to.R - from.R) * factor);
            int g = (int)(from.G + (to.G - from.G) * factor);
            int b = (int)(from.B + (to.B - from.B) * factor);
            return Color.FromArgb(r, g, b);
        }

        #endregion

        #region 资源释放

        /// <summary>
        /// 释放动画定时器资源
        /// </summary>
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

    /// <summary>
    /// LayerSwitch 的设计器类
    /// 允许在设计器中移动控件和横向拖动调整宽度
    /// </summary>
    public class LayerSwitchDesigner : System.Windows.Forms.Design.ControlDesigner
    {
        /// <summary>
        /// 选择规则：允许移动和左右调整宽度，不允许上下调整高度
        /// </summary>
        public override SelectionRules SelectionRules
        {
            get
            {
                return SelectionRules.Moveable

                     | SelectionRules.Visible
                     | SelectionRules.LeftSizeable
                     | SelectionRules.RightSizeable;
            }
        }
    }

}
