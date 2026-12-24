using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Forms;

namespace Pharm02Collector
{
    public class Student
    {
        public int index { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public string aliases { get; set; }
    }

    public class GroupProfile
    {
        public string name { get; set; }
        public string template { get; set; }
        public List<Student> roster { get; set; }
    }

    public class AppConfig
    {
        public string updateManifestUrl { get; set; }
        public string saveRoot { get; set; }
        public string template { get; set; }
        public string activeGroup { get; set; }
        public string aiApiUrl { get; set; }
        public string aiApiKey { get; set; }
        public string aiModel { get; set; }
    }

    public class UpdateManifest
    {
        public string version { get; set; }
        public string exeUrl { get; set; }
        public string notes { get; set; }
    }

    public class HistoryEntry
    {
        public string time { get; set; }
        public string taskName { get; set; }
        public string summary { get; set; }
        public int submittedCount { get; set; }
        public int totalCount { get; set; }
        public string[] missingNames { get; set; }
        public string zipPath { get; set; }
        public string thumbPath { get; set; }
    }

    public class NoticeInfo
    {
        public string taskName { get; set; }
        public string deadline { get; set; }
        public string template { get; set; }
        public string zipName { get; set; }
        public string summary { get; set; }
        public string email { get; set; }
        public string subItemsText { get; set; }
        public string attachmentsText { get; set; }
        public string requiredFormat { get; set; }
        public bool groupByStudentFolder { get; set; }
        public string emailSubject { get; set; }
        public string checklistText { get; set; }
        public string specialNotes { get; set; }
    }

    public class TaskPlan
    {
        public string deadline { get; set; }
        public string subItemsText { get; set; }
        public string zipName { get; set; }
        public string email { get; set; }
        public string emailSubject { get; set; }
        public string attachmentsText { get; set; }
        public string requiredFormat { get; set; }
        public bool groupByStudentFolder { get; set; }
        public string checklistText { get; set; }
        public string[] checkedItems { get; set; }
        public string specialNotes { get; set; }
        public string summary { get; set; }
    }

    public class FolderStatus
    {
        public List<Student> Submitted { get; set; }
        public List<Student> Partial { get; set; }
        public List<Student> Missing { get; set; }
        public Dictionary<string, List<string>> FilesByStudent { get; set; }
        public Dictionary<string, List<string>> MissingSubItemsByStudent { get; set; }
        public List<string> Files { get; set; }
        public List<string> PendingFiles { get; set; }
    }

    public class FormatAnalysis
    {
        public bool IsMixed { get; set; }
        public string Category { get; set; }
        public string Summary { get; set; }
        public string RecommendedExt { get; set; }
        public string[] TargetOptions { get; set; }
        public int ConvertibleCount { get; set; }
    }

    public class UnifyResult
    {
        public int Converted { get; set; }
        public int Failed { get; set; }
        public string Message { get; set; }
    }

    public class UpdateResult
    {
        public bool Updated { get; set; }
        public string NewVersion { get; set; }
        public string NewExePath { get; set; }
        public string Message { get; set; }
    }

    static class Native
    {
        public const int WM_CLIPBOARDUPDATE = 0x031D;
        public const int WM_NCCALCSIZE = 0x0083;
        public const int WM_NCHITTEST = 0x0084;
        public const int WM_NCLBUTTONDOWN = 0x00A1;
        public const int HTCAPTION = 2;
        public const int HTTOP = 12;
        public const int HTTOPLEFT = 13;
        public const int HTTOPRIGHT = 14;
        public const int SM_CXSIZEFRAME = 32;
        public const int SM_CYSIZEFRAME = 33;
        public const int SM_CXPADDEDBORDER = 92;
        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        public const int DWMWA_CAPTION_COLOR = 35;

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        public struct NCCALCSIZE_PARAMS { public RECT rgrc0, rgrc1, rgrc2; public IntPtr lppos; }

        public delegate void WinEventDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);

        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] public static extern bool AddClipboardFormatListener(IntPtr hwnd);
        [DllImport("user32.dll")] public static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        [DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")] public static extern int GetSystemMetrics(int nIndex);
        [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr hmodWinEventProc, WinEventDelegate lpfnWinEventProc, uint idProcess, uint idThread, uint dwFlags);
        [DllImport("user32.dll")] public static extern bool UnhookWinEvent(IntPtr hWinEventHook);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        [DllImport("user32.dll")] public static extern bool DestroyIcon(IntPtr hIcon);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static string ReadTitle(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return "";
            StringBuilder sb = new StringBuilder(512);
            GetWindowText(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }

        public static void BlendTitleBar(IntPtr hwnd, Color c)
        {
            try
            {
                int bgr = c.R | (c.G << 8) | (c.B << 16);
                DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref bgr, 4);
            }
            catch { }
        }
    }

    // -------- Apple-Style GDI+ Controls --------
    static class DrawUtil
    {
        public static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            GraphicsPath p = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0f) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    class BrandLogo : Control
    {
        private string _labelText = "02";
        public string LabelText { get { return _labelText; } set { _labelText = string.IsNullOrEmpty(value) ? "02" : value; Invalidate(); } }

        public BrandLogo()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            bool hasCjk = Regex.IsMatch(_labelText, @"[\u4e00-\u9fa5]");
            using (GraphicsPath gp = DrawUtil.RoundRect(new RectangleF(0f, 0f, Width - 1f, Height - 1f), 11f))
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(0, 113, 227)))
            using (SolidBrush fg = new SolidBrush(Color.White))
            using (Font bf = new Font("Microsoft YaHei UI", hasCjk ? 10.5f : 13.5f, System.Drawing.FontStyle.Bold))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.FillPath(bg, gp);
                e.Graphics.DrawString(_labelText, bf, fg, new RectangleF(0f, 1f, Width, Height - 1f), sf);
            }
        }
    }

    class AppleCard : Panel
    {
        private Color _borderColor = Color.FromArgb(228, 228, 232);
        private float _borderWidth = 1f;
        public Color FillColor { get; set; }
        public Color BorderColor { get { return _borderColor; } set { _borderColor = value; Invalidate(); } }
        public float BorderWidth { get { return _borderWidth; } set { _borderWidth = value; Invalidate(); } }
        public int CornerRadius { get; set; }

        public AppleCard()
        {
            FillColor = Color.White;
            CornerRadius = 16;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF shadow = new RectangleF(1f, 2f, Width - 3f, Height - 3f);
            RectangleF card = new RectangleF(1f, 1f, Width - 3f, Height - 4f);
            using (GraphicsPath sp = DrawUtil.RoundRect(shadow, CornerRadius))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(14, 0, 0, 0)))
                e.Graphics.FillPath(sb, sp);
            using (GraphicsPath cp = DrawUtil.RoundRect(card, CornerRadius))
            using (SolidBrush fb = new SolidBrush(FillColor))
            using (Pen pen = new Pen(_borderColor, _borderWidth))
            {
                e.Graphics.FillPath(fb, cp);
                e.Graphics.DrawPath(pen, cp);
            }
        }
    }

    class DropZoneCard : Control
    {
        public string MainText { get; set; }
        public string SubText { get; set; }
        public bool DragActive { get; set; }
        private bool _hover = false;

        public DropZoneCard()
        {
            MainText = "拖入文件 / 文件夹 / ZIP 到这里";
            SubText = "点击也可选择文件 · 自动识别右侧微信聊天对象";
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            RectangleF rect = new RectangleF(1.5f, 10f, Width - 3.5f, Math.Max(40f, Height - 20f));
            Color fill = DragActive ? Color.FromArgb(230, 241, 255) : (_hover ? Color.FromArgb(240, 246, 255) : Color.FromArgb(247, 249, 252));
            Color border = DragActive ? Color.FromArgb(0, 113, 227) : (_hover ? Color.FromArgb(102, 166, 245) : Color.FromArgb(199, 205, 214));
            Color mainFg = DragActive ? Color.FromArgb(0, 82, 178) : Color.FromArgb(29, 29, 31);

            using (GraphicsPath gp = DrawUtil.RoundRect(rect, 16f))
            using (SolidBrush fb = new SolidBrush(fill))
            using (Pen pen = new Pen(border, 2f))
            {
                pen.DashStyle = DashStyle.Dash;
                pen.DashPattern = new float[] { 4f, 3f };
                e.Graphics.FillPath(fb, gp);
                e.Graphics.DrawPath(pen, gp);
            }

            float centerY = rect.Top + rect.Height / 2f;
            using (Font mf = new Font("Microsoft YaHei UI", DragActive ? 13f : 13.5f, System.Drawing.FontStyle.Bold))
            using (SolidBrush mb = new SolidBrush(mainFg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                e.Graphics.DrawString(MainText ?? "", mf, mb, new RectangleF(rect.Left + 24f, centerY - 26f, rect.Width - 48f, 30f), sf);

            using (Font subf = new Font("Microsoft YaHei UI", 9.5f))
            using (SolidBrush sb = new SolidBrush(DragActive ? Color.FromArgb(56, 120, 200) : Color.FromArgb(134, 134, 139)))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                e.Graphics.DrawString(DragActive ? "松开鼠标即可导入" : (SubText ?? ""), subf, sb, new RectangleF(rect.Left + 24f, centerY + 6f, rect.Width - 48f, 22f), sf);
        }
    }

    class AppleButton : Control
    {
        public bool Primary { get; set; }
        public bool Green { get; set; }
        public bool Danger { get; set; }
        public bool Amber { get; set; }
        public bool Pill { get; set; }
        public bool Subtle { get; set; }
        public bool Selected { get; set; }
        public bool CloseStyle { get; set; }
        public int CornerRadius { get; set; }
        private bool _hover = false;
        private bool _down = false;

        public AppleButton()
        {
            CornerRadius = 10;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = new Font("Microsoft YaHei UI", 9.5f);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _down = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
        protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            float r = Pill ? (Height - 2f) / 2f : CornerRadius;
            RectangleF rect = CornerRadius == 0 && !Pill ? new RectangleF(0f, 0f, Width, Height) : new RectangleF(1f, 1f, Width - 2.5f, Height - 2.5f);

            Color fill; Color border; Color fg;
            if (!Enabled) { fill = Color.FromArgb(236, 236, 241); border = Color.FromArgb(220, 220, 226); fg = Color.FromArgb(160, 160, 168); }
            else if (CloseStyle && (_hover || _down)) { fill = _down ? Color.FromArgb(197, 15, 31) : Color.FromArgb(232, 17, 35); border = Color.Transparent; fg = Color.White; }
            else if (Primary) { fill = _down ? Color.FromArgb(0, 98, 196) : (_hover ? Color.FromArgb(0, 119, 237) : Color.FromArgb(0, 113, 227)); border = fill; fg = Color.White; }
            else if (Green) { fill = _down ? Color.FromArgb(22, 102, 42) : (_hover ? Color.FromArgb(28, 120, 50) : Color.FromArgb(36, 138, 61)); border = fill; fg = Color.White; }
            else if (Amber) { fill = _down ? Color.FromArgb(204, 112, 0) : (_hover ? Color.FromArgb(245, 145, 10) : Color.FromArgb(255, 149, 0)); border = fill; fg = Color.White; }
            else if (Selected) { fill = Color.FromArgb(29, 29, 31); border = fill; fg = Color.White; }
            else if (Danger) { fill = _down ? Color.FromArgb(255, 220, 218) : (_hover ? Color.FromArgb(255, 236, 235) : Color.White); border = Color.FromArgb(255, 196, 192); fg = Color.FromArgb(215, 0, 21); }
            else if (Subtle) { fill = _down ? Color.FromArgb(224, 224, 230) : (_hover ? Color.FromArgb(235, 235, 240) : Color.Transparent); border = Color.Transparent; fg = Color.FromArgb(80, 80, 86); }
            else { fill = _down ? Color.FromArgb(232, 232, 237) : (_hover ? Color.FromArgb(248, 248, 250) : Color.White); border = Color.FromArgb(210, 210, 216); fg = Color.FromArgb(29, 29, 31); }

            using (GraphicsPath gp = DrawUtil.RoundRect(rect, r))
            using (SolidBrush fb = new SolidBrush(fill))
            {
                e.Graphics.FillPath(fb, gp);
                if (border != Color.Transparent) using (Pen pen = new Pen(border, 1f)) e.Graphics.DrawPath(pen, gp);
            }
            using (SolidBrush tb = new SolidBrush(fg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                e.Graphics.DrawString(Text ?? "", Font, tb, rect, sf);
        }
    }

    class NavButton : Control
    {
        public bool Active { get; set; }
        public string Badge { get; set; }
        public bool AmberBadge { get; set; }
        private bool _hover = false;

        public NavButton()
        {
            Badge = ""; Cursor = Cursors.Hand; Height = 40;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent; Font = new Font("Microsoft YaHei UI", 10f);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            RectangleF rect = new RectangleF(1f, 1f, Width - 3f, Height - 3f);

            if (Active)
            {
                using (GraphicsPath gp = DrawUtil.RoundRect(rect, 10f))
                using (SolidBrush fb = new SolidBrush(Color.White))
                using (Pen pen = new Pen(Color.FromArgb(222, 222, 228), 1f))
                { e.Graphics.FillPath(fb, gp); e.Graphics.DrawPath(pen, gp); }
            }
            else if (_hover)
            {
                using (GraphicsPath gp = DrawUtil.RoundRect(rect, 10f))
                using (SolidBrush fb = new SolidBrush(Color.FromArgb(224, 224, 230)))
                    e.Graphics.FillPath(fb, gp);
            }

            Color fg = Active ? Color.FromArgb(0, 113, 227) : Color.FromArgb(44, 44, 46);
            Font tf = Active ? new Font(Font, System.Drawing.FontStyle.Bold) : Font;
            try
            {
                using (SolidBrush tb = new SolidBrush(fg))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
                    e.Graphics.DrawString(Text ?? "", tf, tb, new RectangleF(14f, 0f, Width - 62f, Height), sf);
            }
            finally { if (Active) tf.Dispose(); }

            if (!string.IsNullOrEmpty(Badge))
            {
                Color bFill = AmberBadge ? Color.FromArgb(255, 149, 0) : (Active ? Color.FromArgb(232, 242, 255) : Color.FromArgb(218, 218, 224));
                Color bFg = AmberBadge ? Color.White : (Active ? Color.FromArgb(0, 113, 227) : Color.FromArgb(90, 90, 96));
                using (Font bf = new Font("Microsoft YaHei UI", 8.5f, System.Drawing.FontStyle.Bold))
                {
                    float bw = Math.Max(22f, e.Graphics.MeasureString(Badge, bf).Width + 10f);
                    RectangleF br = new RectangleF(Width - bw - 10f, (Height - 20f) / 2f, bw, 20f);
                    using (GraphicsPath bp = DrawUtil.RoundRect(br, 10f))
                    using (SolidBrush bfb = new SolidBrush(bFill))
                    using (SolidBrush btb = new SolidBrush(bFg))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    { e.Graphics.FillPath(bfb, bp); e.Graphics.DrawString(Badge, bf, btb, br, sf); }
                }
            }
        }
    }

    class StudentPill : Control
    {
        public Student Student { get; set; }
        public bool IsSubmitted { get; set; }
        public bool IsPartial { get; set; }
        public string PillBadge { get; set; }
        public int FileCount { get; set; }
        public bool IsSelected { get; set; }
        public bool IsDragHover { get; set; }
        private bool _hover = false;

        public StudentPill()
        {
            Size = new System.Drawing.Size(142, 44); Margin = new Padding(0, 0, 10, 10);
            Cursor = Cursors.Hand; AllowDrop = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Student == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            RectangleF rect = new RectangleF(1f, 1f, Width - 3f, Height - 3f);

            Color fill; Color border; Color fg; float bw = 1f;
            if (IsDragHover || IsSelected) { fill = Color.FromArgb(232, 242, 255); border = Color.FromArgb(0, 113, 227); fg = Color.FromArgb(0, 73, 153); bw = 1.8f; }
            else if (IsSubmitted) { fill = _hover ? Color.FromArgb(222, 244, 228) : Color.FromArgb(237, 248, 240); border = Color.FromArgb(190, 230, 199); fg = Color.FromArgb(25, 97, 43); }
            else if (IsPartial) { fill = _hover ? Color.FromArgb(255, 240, 214) : Color.FromArgb(255, 248, 236); border = Color.FromArgb(252, 208, 136); fg = Color.FromArgb(178, 80, 0); }
            else { fill = _hover ? Color.FromArgb(255, 228, 226) : Color.FromArgb(255, 242, 241); border = Color.FromArgb(255, 208, 204); fg = Color.FromArgb(166, 0, 17); }

            using (GraphicsPath gp = DrawUtil.RoundRect(rect, 12f))
            using (SolidBrush fb = new SolidBrush(fill))
            using (Pen pen = new Pen(border, bw)) { e.Graphics.FillPath(fb, gp); e.Graphics.DrawPath(pen, gp); }

            using (Font nf = new Font("Microsoft YaHei UI", 8f))
            using (SolidBrush nb = new SolidBrush(Color.FromArgb(135, fg.R, fg.G, fg.B)))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
                e.Graphics.DrawString(Student.index.ToString("00"), nf, nb, new RectangleF(11f, 0f, 24f, Height), sf);

            using (Font tf = new Font("Microsoft YaHei UI", 10f, IsSelected ? System.Drawing.FontStyle.Bold : System.Drawing.FontStyle.Regular))
            using (SolidBrush tb = new SolidBrush(fg))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
                e.Graphics.DrawString(Student.name, tf, tb, new RectangleF(33f, 0f, Width - 58f, Height), sf);

            string badgeTxt = !string.IsNullOrEmpty(PillBadge) ? PillBadge : (FileCount >= 2 ? "×" + FileCount : "");
            if (badgeTxt.Length > 0)
            {
                float bW = badgeTxt.Length >= 3 ? 30f : 23f;
                RectangleF br = new RectangleF(Width - bW - 8f, (Height - 18f) / 2f, bW, 18f);
                using (GraphicsPath bp = DrawUtil.RoundRect(br, 9f))
                using (SolidBrush bfb = new SolidBrush(Color.White))
                using (SolidBrush btb = new SolidBrush(Color.FromArgb(178, 80, 0)))
                using (Font bf = new Font("Microsoft YaHei UI", 7.5f, System.Drawing.FontStyle.Bold))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                { e.Graphics.FillPath(bfb, bp); e.Graphics.DrawString(badgeTxt, bf, btb, br, sf); }
            }
        }
    }

    class AppleInput : Panel
    {
        public readonly TextBox Inner;
        private bool _focused = false;
        public string Value { get { return Inner.Text; } set { Inner.Text = value; } }
        public event EventHandler ValueChanged;

        public AppleInput()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent; Padding = new Padding(11, 7, 11, 5);
            Inner = new TextBox { BorderStyle = BorderStyle.None, BackColor = Color.White, ForeColor = Color.FromArgb(29, 29, 31), Dock = DockStyle.Fill, Font = new Font("Microsoft YaHei UI", 9.5f) };
            Inner.GotFocus += delegate { _focused = true; Invalidate(); };
            Inner.LostFocus += delegate { _focused = false; Invalidate(); };
            Inner.TextChanged += delegate { if (ValueChanged != null) ValueChanged(this, EventArgs.Empty); };
            Controls.Add(Inner);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(1f, 1f, Width - 2.5f, Height - 2.5f);
            Color border = _focused ? Color.FromArgb(0, 113, 227) : Color.FromArgb(210, 210, 216);
            using (GraphicsPath gp = DrawUtil.RoundRect(rect, 9f))
            using (SolidBrush fb = new SolidBrush(Color.White))
            using (Pen pen = new Pen(border, _focused ? 1.6f : 1f)) { e.Graphics.FillPath(fb, gp); e.Graphics.DrawPath(pen, gp); }
        }
    }

    class AppleProgress : Control
    {
        private int _value = 0;
        public int Value { get { return _value; } set { int v = Math.Max(0, Math.Min(100, value)); if (_value != v) { _value = v; Invalidate(); } } }

        public AppleProgress()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float r = Height / 2f;
            using (GraphicsPath tp = DrawUtil.RoundRect(new RectangleF(0f, 0f, Width - 1f, Height - 1f), r))
            using (SolidBrush tb = new SolidBrush(Color.FromArgb(229, 229, 234))) e.Graphics.FillPath(tb, tp);
            if (_value > 0)
            {
                float w = Math.Max(Height, (Width - 1f) * (_value / 100f));
                using (GraphicsPath fp = DrawUtil.RoundRect(new RectangleF(0f, 0f, w, Height - 1f), r))
                using (SolidBrush fb = new SolidBrush(Color.FromArgb(52, 199, 89))) e.Graphics.FillPath(fb, fp);
            }
        }
    }

    class AppleThumb : Control
    {
        private System.Drawing.Image _img;
        public System.Drawing.Image Image { get { return _img; } set { _img = value; Invalidate(); } }
        public string BadgeText { get; set; }
        public int CornerRadius { get; set; }

        public AppleThumb()
        {
            BadgeText = "预览"; CornerRadius = 12; Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            using (GraphicsPath gp = DrawUtil.RoundRect(rect, CornerRadius))
            {
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(245, 245, 247))) e.Graphics.FillPath(bg, gp);
                if (_img != null)
                {
                    Region prev = e.Graphics.Clip; e.Graphics.SetClip(gp);
                    double scale = Math.Min((double)rect.Width / _img.Width, (double)rect.Height / _img.Height);
                    float dw = (float)(_img.Width * scale); float dh = (float)(_img.Height * scale);
                    e.Graphics.DrawImage(_img, rect.X + (rect.Width - dw) / 2f, rect.Y + (rect.Height - dh) / 2f, dw, dh);
                    e.Graphics.Clip = prev;
                }
                else
                {
                    using (SolidBrush tb = new SolidBrush(Color.FromArgb(142, 142, 147)))
                    using (Font bf = new Font("Microsoft YaHei UI", Width >= 100 ? 9.5f : 8.5f, System.Drawing.FontStyle.Bold))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        e.Graphics.DrawString(BadgeText ?? "", bf, tb, rect, sf);
                }
                using (Pen pen = new Pen(Color.FromArgb(224, 224, 230), 1f)) e.Graphics.DrawPath(pen, gp);
            }
        }
    }

    // -------- Pure Core Engine --------
    static class Core
    {
        public const string APP_VERSION = "4.2.1";
        public const string DEFAULT_AI_URL = "https://dashscope.aliyuncs.com/compatible-mode/v1";
        public const string DEFAULT_AI_MODEL = "deepseek-v4.1-flash-1214";
        public const string CLASS_NAME = "药学02班";
        private static readonly HashSet<string> ImageExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".webp", ".gif", ".bmp" };
        private static readonly HashSet<string> DocExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".docx", ".doc", ".wps", ".rtf" };
        private static readonly HashSet<string> ChatProcs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "WeChat", "Weixin", "QQ", "QQScLauncher", "TIM" };
        private static readonly HashSet<string> ExtractStopWords = new HashSet<string>(StringComparer.Ordinal)
        {
            "心理测评", "心理健康", "心得", "作业", "总结", "报告", "表格", "统计表", "汇总", "清单", "名单",
            "附件", "材料", "资料", "文档", "截图", "图片", "照片", "视频", "压缩包", "文件夹", "通知", "模板",
            "副本", "最终版", "修改版", "未命名", "待确认", "未识别", "办公室", "校办公室", "年级办公室",
            "学生会", "团委", "南华大学", "药学", "班级", "全班", "大一", "大二", "大三", "大四",
            "值班表", "签到表", "报名表", "心得体会", "活动", "签到", "值班", "汇报", "方案", "计划", "记录",
            "申请表", "登记表", "统计", "测评", "测试", "提交", "收集", "文件", "导出", "新版", "定稿", "原件"
        };
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer();

        public static string StudentKey(Student s) { return s == null ? "" : (!string.IsNullOrEmpty(s.id) ? s.id : "NAME:" + (s.name ?? "")); }

        public static string GroupBadgeText(string groupName)
        {
            string g = (groupName ?? "").Trim();
            Match dm = Regex.Match(g, @"(\d{2})");
            if (dm.Success) return dm.Groups[1].Value;
            return g.Length >= 2 ? g.Substring(0, 2) : (g.Length == 1 ? g : "02");
        }

        public static List<GroupProfile> LoadGroups(string groupsPath, string legacyRosterPath, string defaultTemplate)
        {
            List<GroupProfile> loaded = LoadJson<List<GroupProfile>>(groupsPath, new List<GroupProfile>());
            List<GroupProfile> result = new List<GroupProfile>();
            foreach (GroupProfile g in loaded)
            {
                if (g == null || string.IsNullOrWhiteSpace(g.name)) continue;
                List<Student> clean = new List<Student>(); int idx = 1;
                if (g.roster != null)
                {
                    foreach (Student s in g.roster)
                        if (s != null && !string.IsNullOrWhiteSpace(s.name))
                            clean.Add(new Student { index = idx++, id = (s.id ?? "").Trim(), name = s.name.Trim(), aliases = (s.aliases ?? "").Trim() });
                }
                string tpl = string.IsNullOrWhiteSpace(g.template) ? (clean.Exists(delegate(Student x) { return !string.IsNullOrEmpty(x.id); }) ? "{学号}-{姓名}-{任务名}" : "{姓名}-{任务名}") : g.template.Trim();
                result.Add(new GroupProfile { name = g.name.Trim(), template = tpl, roster = clean });
            }
            if (result.Count == 0)
            {
                List<Student> legacy = LoadRoster(legacyRosterPath);
                result.Add(new GroupProfile { name = CLASS_NAME, template = string.IsNullOrWhiteSpace(defaultTemplate) ? "{学号}-{姓名}-{任务名}" : defaultTemplate, roster = legacy });
                try { SaveJson(groupsPath, result); } catch { }
            }
            return result;
        }

        public static string StudentFolderName(Student s)
        {
            if (s == null) return "";
            return Sanitize(string.IsNullOrEmpty(s.id) ? s.name : s.id + "-" + s.name);
        }

        public static string StudentSaveDir(string taskDir, Student s, bool useSubFolder)
        {
            return (useSubFolder && s != null) ? Path.Combine(taskDir, StudentFolderName(s)) : taskDir;
        }

        public static string Sanitize(string name) { return string.IsNullOrEmpty(name) ? "" : Regex.Replace(name, @"[\/\\:*?""<>|\x00-\x1f]", "_").Trim().TrimEnd('.'); }
        public static bool IsJunk(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return true;
            string l = fileName.ToLowerInvariant();
            return l == ".ds_store" || l == "thumbs.db" || l == "desktop.ini" || l == "_task_plan.json" || fileName.StartsWith("~$");
        }
        public static bool IsImage(string path) { return ImageExts.Contains(Path.GetExtension(path ?? "")); }

        public static T LoadJson<T>(string path, T fallback) where T : class
        {
            try { if (!File.Exists(path)) return fallback; string raw = File.ReadAllText(path, Encoding.UTF8); return string.IsNullOrWhiteSpace(raw) ? fallback : (Json.Deserialize<T>(raw) ?? fallback); }
            catch { return fallback; }
        }
        public static void SaveJson(string path, object obj) { File.WriteAllText(path, Json.Serialize(obj), new UTF8Encoding(false)); }

        public static List<Student> LoadRoster(string path)
        {
            List<Student> list = new List<Student>(); int idx = 1;
            foreach (Student s in LoadJson<List<Student>>(path, new List<Student>()))
                if (s != null && !string.IsNullOrWhiteSpace(s.name))
                    list.Add(new Student { index = idx++, id = (s.id ?? "").Trim(), name = s.name.Trim(), aliases = (s.aliases ?? "").Trim() });
            return list;
        }

        private static string JoinTail(List<string> tokens, int start)
        {
            if (start >= tokens.Count) return "";
            List<string> rest = new List<string>();
            for (int i = start; i < tokens.Count; i++) rest.Add(tokens[i]);
            return string.Join("、", rest.ToArray());
        }

        public static List<Student> ParseRosterLines(string text)
        {
            List<Student> list = new List<Student>(); HashSet<string> seen = new HashSet<string>(); int idx = 1;
            foreach (string line in (text ?? "").Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string trimmed = line.Trim(); if (trimmed.Length == 0) continue;
                // Inline alias syntax: 王老师(老王) or 王老师（老王、老王头）
                Match pm = Regex.Match(trimmed, @"^([\u4e00-\u9fa5A-Za-z0-9·]{1,16})\s*[\(（]([^\)）]+)[\)）]$");
                if (pm.Success)
                {
                    Student ps = new Student { index = idx, id = "", name = pm.Groups[1].Value.Trim(), aliases = pm.Groups[2].Value.Trim() };
                    string pk = StudentKey(ps);
                    if (!seen.Contains(pk)) { seen.Add(pk); idx++; list.Add(ps); }
                    continue;
                }
                string[] parts = Regex.Split(trimmed, @"[\s,，\t;；、]+");
                List<string> tokens = new List<string>();
                foreach (string p in parts) { string t = p.Trim(); if (t.Length > 0) tokens.Add(t); }
                if (tokens.Count == 0) continue;

                // Single name line (e.g. office staff without ID)
                if (tokens.Count == 1)
                {
                    if (!Regex.IsMatch(tokens[0], @"^\d+$"))
                    {
                        Student one = new Student { index = idx, id = "", name = tokens[0], aliases = "" };
                        string k = StudentKey(one);
                        if (!seen.Contains(k)) { seen.Add(k); idx++; list.Add(one); }
                    }
                    continue;
                }
                // Structured: 序号 学号 姓名 [备注...]
                if (tokens.Count >= 3 && Regex.IsMatch(tokens[0], @"^\d{1,3}$") && Regex.IsMatch(tokens[1], @"^\d{6,}$"))
                {
                    Student s = new Student { index = idx, id = tokens[1], name = tokens[2], aliases = JoinTail(tokens, 3) };
                    string k = StudentKey(s);
                    if (!seen.Contains(k)) { seen.Add(k); idx++; list.Add(s); }
                    continue;
                }
                // Structured: 学号 姓名 [备注...]
                if (tokens.Count >= 2 && Regex.IsMatch(tokens[0], @"^\d{6,}$"))
                {
                    Student s = new Student { index = idx, id = tokens[0], name = tokens[1], aliases = JoinTail(tokens, 2) };
                    string k = StudentKey(s);
                    if (!seen.Contains(k)) { seen.Add(k); idx++; list.Add(s); }
                    continue;
                }
                // Structured: 姓名 学号 [备注...]
                if (tokens.Count >= 2 && Regex.IsMatch(tokens[1], @"^\d{6,}$"))
                {
                    Student s = new Student { index = idx, id = tokens[1], name = tokens[0], aliases = JoinTail(tokens, 2) };
                    string k = StudentKey(s);
                    if (!seen.Contains(k)) { seen.Add(k); idx++; list.Add(s); }
                    continue;
                }
                // Inline name list (e.g. 王老师、李主任、张秘书)
                foreach (string tok in tokens)
                {
                    if (Regex.IsMatch(tok, @"^\d+$")) continue;
                    Student s = new Student { index = idx, id = "", name = tok, aliases = "" };
                    string k = StudentKey(s);
                    if (!seen.Contains(k)) { seen.Add(k); idx++; list.Add(s); }
                }
            }
            return list;
        }

        private static bool MatchesAlias(Student s, string text, string compact)
        {
            if (string.IsNullOrWhiteSpace(s.aliases)) return false;
            foreach (string raw in Regex.Split(s.aliases, @"[,，、/;；\s]+"))
            {
                string al = raw.Trim();
                if (al.Length < 2) continue;
                if (text.IndexOf(al, StringComparison.OrdinalIgnoreCase) >= 0 || compact.IndexOf(al, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }

        public static Student MatchStudent(List<Student> roster, string text)
        {
            if (string.IsNullOrWhiteSpace(text) || roster == null || roster.Count == 0) return null;
            string compact = Regex.Replace(text, @"\s+", "");
            List<Student> sorted = new List<Student>(roster);
            sorted.Sort(delegate(Student a, Student b) { return (b.name ?? "").Length.CompareTo((a.name ?? "").Length); });

            // Tier 1: Exact ID, 7-digit ID suffix, full name, or nickname/alias
            foreach (Student s in sorted)
            {
                if (!string.IsNullOrEmpty(s.id))
                {
                    if (text.Contains(s.id)) return s;
                    if (s.id.Length >= 7 && text.Contains(s.id.Substring(s.id.Length - 7))) return s;
                }
                if (!string.IsNullOrEmpty(s.name) && (text.Contains(s.name) || compact.Contains(s.name))) return s;
                if (MatchesAlias(s, text, compact)) return s;
            }

            // Tier 2: Unique 4-6 digit short ID suffix (e.g. "0222-心理.docx")
            MatchCollection digitRuns = Regex.Matches(text, @"\d{4,6}");
            if (digitRuns.Count > 0)
            {
                List<Student> idHits = new List<Student>();
                foreach (Student s in sorted)
                {
                    if (string.IsNullOrEmpty(s.id) || s.id.Length < 4) continue;
                    foreach (Match m in digitRuns)
                    {
                        if (s.id.EndsWith(m.Value, StringComparison.Ordinal)) { idHits.Add(s); break; }
                    }
                }
                if (idHits.Count == 1) return idHits[0];
            }

            // Tier 3: Unique given-name suffix (last 2 chars of 3-4 char CJK name, e.g. "沛玲")
            List<Student> tailHits = new List<Student>();
            foreach (Student s in sorted)
            {
                if (string.IsNullOrEmpty(s.name) || s.name.Length < 3 || s.name.Length > 4) continue;
                if (!Regex.IsMatch(s.name, @"^[\u4e00-\u9fa5]{3,4}$")) continue;
                string tail = s.name.Substring(s.name.Length - 2);
                if (compact.Contains(tail)) tailHits.Add(s);
            }
            if (tailHits.Count == 1) return tailHits[0];

            // Tier 4: Unique 1-char typo tolerance (or missing last char) on 3-4 char CJK names
            MatchCollection cjkRuns = Regex.Matches(compact, @"[\u4e00-\u9fa5]{2,}");
            if (cjkRuns.Count > 0)
            {
                List<Student> fuzzyHits = new List<Student>();
                foreach (Student s in sorted)
                {
                    if (string.IsNullOrEmpty(s.name) || s.name.Length < 3 || s.name.Length > 4) continue;
                    if (!Regex.IsMatch(s.name, @"^[\u4e00-\u9fa5]{3,4}$")) continue;
                    bool hit = false;
                    foreach (Match m in cjkRuns)
                    {
                        string run = m.Value;
                        if (run.Length == s.name.Length - 1 && s.name.StartsWith(run, StringComparison.Ordinal)) { hit = true; break; }
                        for (int i = 0; i <= run.Length - s.name.Length; i++)
                        {
                            int same = 0;
                            for (int j = 0; j < s.name.Length; j++) if (run[i + j] == s.name[j]) same++;
                            if (same >= s.name.Length - 1) { hit = true; break; }
                        }
                        if (hit) break;
                    }
                    if (hit) fuzzyHits.Add(s);
                }
                if (fuzzyHits.Count == 1) return fuzzyHits[0];
            }
            return null;
        }

        private static bool IsLikelyPersonName(string tok)
        {
            if (string.IsNullOrEmpty(tok) || tok.Length < 2 || tok.Length > 4) return false;
            if (!Regex.IsMatch(tok, @"^[\u4e00-\u9fa5]{2,4}$")) return false;
            if (ExtractStopWords.Contains(tok)) return false;
            if (Regex.IsMatch(tok, @"(?:学院|大学|专业|班级|办公室|年级|学生会|委员会|班委|团委|支部|协会|科室|部门|汇总|统计|心得|测评|作业|报告|通知|模板|未命名|待确认|未识别)")) return false;
            if (Regex.IsMatch(tok, @"[班组表夹版包稿评得业料厅室院校会委]$")) return false;
            return true;
        }

        private static void TryExtractPerson(string rawText, List<Student> output, HashSet<string> seen)
        {
            if (string.IsNullOrWhiteSpace(rawText)) return;
            string stem = Path.GetFileNameWithoutExtension(rawText);
            if (string.IsNullOrWhiteSpace(stem)) stem = rawText;
            Match idm = Regex.Match(stem, @"\d{7,14}");
            string id = idm.Success ? idm.Value : "";
            string name = "";
            foreach (string part in Regex.Split(stem, @"[-_\s\(\)（）\[\]【】,，、\.。;；:：/\\]+"))
            {
                string tok = part.Trim();
                if (IsLikelyPersonName(tok)) { name = tok; break; }
            }
            if (string.IsNullOrEmpty(name)) return;
            Student candidate = new Student { index = output.Count + 1, id = id, name = name };
            string key = StudentKey(candidate);
            if (!seen.Contains(key)) { seen.Add(key); output.Add(candidate); }
        }

        public static List<Student> ExtractPeopleFromPaths(string[] paths, out string suggestedGroup)
        {
            suggestedGroup = "";
            List<Student> list = new List<Student>();
            HashSet<string> seen = new HashSet<string>();
            if (paths == null) return list;

            foreach (string p in paths)
            {
                if (string.IsNullOrEmpty(p)) continue;
                if (Directory.Exists(p))
                {
                    if (suggestedGroup == "") suggestedGroup = Regex.Replace(Path.GetFileName(p.TrimEnd('\\', '/')) ?? "", @"[-_\s]+(心理测评|作业|心得|汇总|材料|资料|统计表|值班表|名单)$", "").Trim();
                    string rootTrim = p.TrimEnd('\\', '/');
                    foreach (string f in Directory.GetFiles(p, "*", SearchOption.AllDirectories))
                    {
                        if (IsJunk(Path.GetFileName(f))) continue;
                        int before = list.Count;
                        TryExtractPerson(Path.GetFileName(f), list, seen);
                        if (list.Count == before)
                        {
                            string relDir = Path.GetDirectoryName(f.Substring(rootTrim.Length).TrimStart('\\', '/')) ?? "";
                            string[] segs = relDir.Split(new char[] { '\\', '/' }, StringSplitOptions.RemoveEmptyEntries);
                            for (int i = segs.Length - 1; i >= 0 && list.Count == before; i--) TryExtractPerson(segs[i], list, seen);
                        }
                    }
                }
                else if (File.Exists(p))
                {
                    if (p.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    {
                        if (suggestedGroup == "") suggestedGroup = Regex.Replace(Path.GetFileNameWithoutExtension(p) ?? "", @"[-_\s]+(心理测评|作业|心得|汇总|材料|资料|统计表|值班表|名单)$", "").Trim();
                        try
                        {
                            using (FileStream fs = File.OpenRead(p))
                            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Read, false, Encoding.GetEncoding(936)))
                            {
                                foreach (ZipArchiveEntry e in zip.Entries)
                                {
                                    string norm = (e.FullName ?? "").Replace('\\', '/');
                                    if (norm.EndsWith("/") || norm.IndexOf("__MACOSX/", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                                    string baseName = Path.GetFileName(norm);
                                    if (IsJunk(baseName) || baseName == "00_提交情况清单.txt") continue;
                                    int before = list.Count;
                                    TryExtractPerson(baseName, list, seen);
                                    if (list.Count == before)
                                    {
                                        string[] segs = norm.Split('/');
                                        for (int i = segs.Length - 2; i >= 0 && list.Count == before; i--) TryExtractPerson(segs[i], list, seen);
                                    }
                                }
                            }
                        }
                        catch { }
                    }
                    else
                    {
                        if (!IsJunk(Path.GetFileName(p))) TryExtractPerson(Path.GetFileName(p), list, seen);
                    }
                }
            }
            return list;
        }

        public static string FormatName(string template, Student s, string taskName, string ext, int dupIndex)
        {
            return FormatName(template, s, taskName, ext, dupIndex, CLASS_NAME);
        }

        public static string FormatName(string template, Student s, string taskName, string ext, int dupIndex, string groupName)
        {
            string grp = string.IsNullOrWhiteSpace(groupName) ? CLASS_NAME : groupName.Trim();
            string defaultTpl = !string.IsNullOrEmpty(s.id) ? "{学号}-{姓名}-{任务名}" : "{姓名}-{任务名}";
            string tpl = string.IsNullOrWhiteSpace(template) ? defaultTpl : template;
            string raw = tpl.Replace("{序号}", s.index.ToString("00")).Replace("{学号}", Sanitize(s.id)).Replace("{姓名}", Sanitize(s.name))
                .Replace("{班级}", Sanitize(grp)).Replace("{任务名}", Sanitize(taskName)).Replace("{日期}", DateTime.Now.ToString("yyyyMMdd"));
            raw = Regex.Replace(Sanitize(raw), @"[-_]{2,}", delegate(Match m) { return m.Value.Substring(0, 1); }).Trim('-', '_', ' ');
            if (string.IsNullOrEmpty(raw)) raw = string.IsNullOrEmpty(s.id) ? s.name : (s.id + "-" + s.name);
            if (dupIndex >= 2) raw += "_" + dupIndex;
            string normExt = string.IsNullOrEmpty(ext) ? "" : (ext.StartsWith(".") ? ext : "." + ext);
            return raw + normExt;
        }

        public static string NextAvailablePath(string dir, string template, Student s, string taskName, string ext)
        {
            return NextAvailablePath(dir, template, s, taskName, ext, CLASS_NAME);
        }

        public static string NextAvailablePath(string dir, string template, Student s, string taskName, string ext, string groupName)
        {
            Directory.CreateDirectory(dir);
            for (int n = 1; ; n++) { string full = Path.Combine(dir, FormatName(template, s, taskName, ext, n, groupName)); if (!File.Exists(full)) return full; }
        }

        private static string NextUniqueStemPath(string dir, string stem, string ext)
        {
            string p = Path.Combine(dir, stem + ext);
            if (!File.Exists(p)) return p;
            for (int n = 2; ; n++) { p = Path.Combine(dir, stem + "_" + n + ext); if (!File.Exists(p)) return p; }
        }

        public static FormatAnalysis AnalyzeFormats(List<string> files)
        {
            Dictionary<string, int> docCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, int> imgCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int docTotal = 0; int imgTotal = 0;
            foreach (string f in files)
            {
                string ext = (Path.GetExtension(f) ?? "").ToLowerInvariant();
                if (DocExts.Contains(ext)) { docCounts[ext] = (docCounts.ContainsKey(ext) ? docCounts[ext] : 0) + 1; docTotal++; }
                else if (ImageExts.Contains(ext)) { string norm = ext == ".jpeg" ? ".jpg" : ext; imgCounts[norm] = (imgCounts.ContainsKey(norm) ? imgCounts[norm] : 0) + 1; imgTotal++; }
            }
            bool docNeedsUnify = docCounts.Count >= 2 || docCounts.ContainsKey(".wps") || docCounts.ContainsKey(".doc") || docCounts.ContainsKey(".rtf");
            bool imgNeedsUnify = imgCounts.Count >= 2 || imgCounts.ContainsKey(".bmp");

            if (docTotal > 0 && docNeedsUnify && docTotal >= imgTotal)
            {
                List<string> parts = new List<string>();
                foreach (KeyValuePair<string, int> kv in docCounts) parts.Add(kv.Value + " 个 " + kv.Key);
                int need = docTotal - (docCounts.ContainsKey(".docx") ? docCounts[".docx"] : 0);
                return new FormatAnalysis { IsMixed = true, Category = "doc", Summary = string.Join("、", parts.ToArray()), RecommendedExt = ".docx", TargetOptions = new string[] { ".docx", ".pdf" }, ConvertibleCount = need > 0 ? need : docTotal };
            }
            if (imgTotal > 0 && imgNeedsUnify)
            {
                List<string> parts = new List<string>(); string bestExt = ".png"; int bestCnt = -1;
                foreach (KeyValuePair<string, int> kv in imgCounts) { parts.Add(kv.Value + " 个 " + kv.Key); if (kv.Value > bestCnt) { bestCnt = kv.Value; bestExt = kv.Key == ".jpg" ? ".jpg" : ".png"; } }
                int need = imgTotal - (imgCounts.ContainsKey(bestExt) ? imgCounts[bestExt] : 0);
                return new FormatAnalysis { IsMixed = true, Category = "image", Summary = string.Join("、", parts.ToArray()), RecommendedExt = bestExt, TargetOptions = new string[] { ".png", ".jpg" }, ConvertibleCount = need > 0 ? need : imgTotal };
            }
            return new FormatAnalysis { IsMixed = false, Category = "", Summary = "", RecommendedExt = "", TargetOptions = new string[0], ConvertibleCount = 0 };
        }

        private static bool ConvertImageFile(string srcPath, string targetExt)
        {
            string destPath = NextUniqueStemPath(Path.GetDirectoryName(srcPath), Path.GetFileNameWithoutExtension(srcPath), targetExt);
            using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(srcPath)))
            using (System.Drawing.Image src = System.Drawing.Image.FromStream(ms))
            using (Bitmap bmp = new Bitmap(src.Width, src.Height))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White); g.DrawImage(src, 0, 0, src.Width, src.Height);
                bmp.Save(destPath, targetExt.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ? ImageFormat.Jpeg : ImageFormat.Png);
            }
            if (!File.Exists(destPath) || new FileInfo(destPath).Length == 0) return false;
            File.Delete(srcPath);
            return true;
        }

        private static UnifyResult ConvertDocFilesWithOffice(List<string> sources, string targetExt, Action<int, int, string> onProgress)
        {
            Type officeType = null;
            foreach (string pid in new string[] { "Word.Application", "KWPS.Application", "WPS.Application" })
            {
                Type t = Type.GetTypeFromProgID(pid);
                if (t != null) { officeType = t; break; }
            }
            if (officeType == null) return new UnifyResult { Converted = 0, Failed = sources.Count, Message = "未检测到 Word 或 WPS，无法自动转换文档格式" };

            int wdFormat = targetExt.Equals(".pdf", StringComparison.OrdinalIgnoreCase) ? 17 : 16;
            int converted = 0; int failed = 0; object app = null; object docs = null;
            try
            {
                app = Activator.CreateInstance(officeType);
                try { officeType.InvokeMember("Visible", BindingFlags.SetProperty, null, app, new object[] { false }); } catch { }
                try { officeType.InvokeMember("DisplayAlerts", BindingFlags.SetProperty, null, app, new object[] { 0 }); } catch { }
                docs = officeType.InvokeMember("Documents", BindingFlags.GetProperty, null, app, null);
                for (int i = 0; i < sources.Count; i++)
                {
                    string src = sources[i];
                    if (onProgress != null) onProgress(i + 1, sources.Count, Path.GetFileName(src));
                    object doc = null;
                    try
                    {
                        string dest = NextUniqueStemPath(Path.GetDirectoryName(src), Path.GetFileNameWithoutExtension(src), targetExt);
                        doc = docs.GetType().InvokeMember("Open", BindingFlags.InvokeMethod, null, docs, new object[] { src, false, true });
                        try { doc.GetType().InvokeMember("SaveAs", BindingFlags.InvokeMethod, null, doc, new object[] { dest, wdFormat }); }
                        catch { doc.GetType().InvokeMember("SaveAs2", BindingFlags.InvokeMethod, null, doc, new object[] { dest, wdFormat }); }
                        try { doc.GetType().InvokeMember("Close", BindingFlags.InvokeMethod, null, doc, new object[] { false }); } catch { }
                        Marshal.ReleaseComObject(doc); doc = null;
                        if (File.Exists(dest) && new FileInfo(dest).Length > 0) { File.Delete(src); converted++; } else failed++;
                    }
                    catch
                    {
                        failed++;
                        if (doc != null) { try { doc.GetType().InvokeMember("Close", BindingFlags.InvokeMethod, null, doc, new object[] { false }); } catch { } try { Marshal.ReleaseComObject(doc); } catch { } }
                    }
                }
            }
            catch (Exception ex) { return new UnifyResult { Converted = converted, Failed = sources.Count - converted, Message = "转换异常：" + ex.Message }; }
            finally
            {
                if (docs != null) try { Marshal.ReleaseComObject(docs); } catch { }
                if (app != null) { try { officeType.InvokeMember("Quit", BindingFlags.InvokeMethod, null, app, new object[] { false }); } catch { try { officeType.InvokeMember("Quit", BindingFlags.InvokeMethod, null, app, null); } catch { } } try { Marshal.ReleaseComObject(app); } catch { } }
            }
            return new UnifyResult { Converted = converted, Failed = failed, Message = failed == 0 ? string.Format("已成功将 {0} 个文档统一转为 {1}", converted, targetExt) : string.Format("转换完成：成功 {0} 个，失败 {1} 个", converted, failed) };
        }

        public static UnifyResult UnifyFormats(List<string> files, string targetExt, Action<int, int, string> onProgress)
        {
            string tgt = (targetExt ?? "").ToLowerInvariant();
            if (tgt == ".png" || tgt == ".jpg")
            {
                List<string> imgs = new List<string>();
                foreach (string f in files)
                {
                    string ext = (Path.GetExtension(f) ?? "").ToLowerInvariant();
                    if (!ImageExts.Contains(ext) || ext == tgt || (tgt == ".jpg" && ext == ".jpeg")) continue;
                    imgs.Add(f);
                }
                if (imgs.Count == 0) return new UnifyResult { Converted = 0, Failed = 0, Message = "图片已经是 " + tgt + " 格式了" };
                int ok = 0; int fail = 0;
                for (int i = 0; i < imgs.Count; i++)
                {
                    if (onProgress != null) onProgress(i + 1, imgs.Count, Path.GetFileName(imgs[i]));
                    try { if (ConvertImageFile(imgs[i], tgt)) ok++; else fail++; } catch { fail++; }
                }
                return new UnifyResult { Converted = ok, Failed = fail, Message = fail == 0 ? string.Format("已将 {0} 张图片统一转为 {1}", ok, tgt) : string.Format("图片转换完成：成功 {0} 张，失败 {1} 张", ok, fail) };
            }
            if (tgt == ".docx" || tgt == ".pdf")
            {
                List<string> docs = new List<string>();
                foreach (string f in files) { string ext = (Path.GetExtension(f) ?? "").ToLowerInvariant(); if (DocExts.Contains(ext) && ext != tgt) docs.Add(f); }
                if (docs.Count == 0) return new UnifyResult { Converted = 0, Failed = 0, Message = "文档已经是 " + tgt + " 格式了" };
                return ConvertDocFilesWithOffice(docs, tgt, onProgress);
            }
            return new UnifyResult { Converted = 0, Failed = 0, Message = "不支持的目标格式：" + targetExt };
        }

        private static string StripQuotes(string s) { return string.IsNullOrEmpty(s) ? "" : Regex.Replace(Regex.Replace(s.Trim(), @"^[“""「《'‘]+", ""), @"[”""」》'’。；，,\s]+$", "").Trim(); }
        private static string ReplaceNoticeTokens(string s)
        {
            return Regex.Replace(StripQuotes(s), @"\{[^}]+\}|专业班级|班级|学号|姓名|名字|序号|日期", delegate(Match m)
            {
                string tok = m.Value;
                if (tok.StartsWith("{")) return tok;
                if (tok == "专业班级" || tok == "班级") return "{班级}";
                if (tok == "学号") return "{学号}";
                if (tok == "姓名" || tok == "名字") return "{姓名}";
                if (tok == "序号") return "{序号}";
                if (tok == "日期") return "{日期}";
                return tok;
            });
        }

        public static List<string> ParseSubItems(string raw)
        {
            List<string> list = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string part in Regex.Split(raw ?? "", @"[、，,;；\r\n]+"))
            {
                string t = part.Trim();
                if (t.Length > 0 && !seen.Contains(t)) { seen.Add(t); list.Add(t); }
            }
            return list;
        }

        private static string NormalizeCnDigits(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            const string cn = "一二三四五六七八九";
            string r = Regex.Replace(s, @"(?<=[实践第活动周组项次卷章课节])\s*([一二三四五六七八九])", delegate(Match m)
            {
                int idx = cn.IndexOf(m.Groups[1].Value[0]);
                return idx >= 0 ? (idx + 1).ToString() : m.Value;
            });
            r = Regex.Replace(r, @"(?<=[实践第活动周组项次卷章课节])\s*十", "10");
            return r;
        }

        public static string CleanOcrText(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string s = raw.Replace("\r\n", "\n").Replace("\r", "\n");
            s = Regex.Replace(s, @"(?i)\b([Pp]{2})[ \t]+([Tt])\b", "PPT");
            s = Regex.Replace(s, @"(?<=\d)[ \t]*[·•][ \t]*(?=\d)", "-");
            s = Regex.Replace(s, @"(?<=[\u4e00-\u9fa5，。：；、（）《》「」．])[ \t\u00a0\u3000]+(?=[\u4e00-\u9fa5，。：；、（）《》「」．])", "");
            s = Regex.Replace(s, @"(?<=[\u4e00-\u9fa5])[ \t\u00a0\u3000]+(?=\d)", "");
            s = Regex.Replace(s, @"(?<=\d)[ \t\u00a0\u3000]+(?=[\u4e00-\u9fa5])", "");
            s = Regex.Replace(s, @"(?i)(?:^|(?<=[\s#]))[x×](?:[ \t]*[x×]){0,2}[ \t]*(?=班)", "XXX");
            s = Regex.Replace(s, @"([A-Za-z0-9._%+-]+@(?:qq|163|126|gmail|outlook|foxmail|sina|sohu))[ \t""“”'‘’\.。．,，]+(?:c[ \t]*o[ \t]*m|m)(?![A-Za-z0-9])", "$1.com", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"([A-Za-z0-9._%+-]+@[A-Za-z0-9-]+)[ \t]*[\.．][ \t]*([A-Za-z]{2,4})(?![A-Za-z0-9])", "$1.$2");
            s = Regex.Replace(s, @"(?i)[ \t\u00a0\u3000]*[．\.,，][ \t\u00a0\u3000]*(zip|rar|7z|xlsx?|docx?|wps|pdf|pptx?|png|jpe?g)(?![A-Za-z0-9])", ".$1");
            s = Regex.Replace(s, @"(?i)[ \t\u00a0\u3000]*[．\.,，][ \t\u00a0\u3000]*d[ \t]*[o。0][ \t]*c[ \t]*[x×](?![A-Za-z0-9])", ".docx");
            s = Regex.Replace(s, @"(?i)(?:[ \t\u00a0\u3000]*[．\.,，][ \t\u00a0\u3000]*|(?<=[\u4e00-\u9fa50-9]))[x×又][ \t]*l?[ \t]*s[ \t]*[x×](?![A-Za-z0-9])", ".xlsx");
            s = Regex.Replace(s, @"(?m)^[ \t]*[lI][\.、][ \t]*", "1. ");
            s = Regex.Replace(s, @"(?m)^([ \t]*\d+)[ \t]*[．,，][ \t]*", "$1. ");
            s = Regex.Replace(s, @"(?m)^([ \t]*[1-9])(?=[\u4e00-\u9fa5])(?![^\n]*\.(?:zip|rar|7z|xlsx?|docx?|wps|pdf|pptx?|png|jpe?g)\b)", "$1. ");
            List<string> lines = new List<string>();
            foreach (string ln in s.Split('\n'))
            {
                string t = ln.Trim();
                if (t.Length > 0) lines.Add(t);
            }
            return string.Join("\n", lines.ToArray());
        }

        public static string FilterNoticeNoise(string cleaned)
        {
            if (string.IsNullOrEmpty(cleaned)) return "";
            Regex timeRx = new Regex(@"^\d{1,2}\s*[:：]\s*\d{2}$");
            Regex netRx = new Regex(@"(?:5G|4G|Wi-?Fi|中国移动|中国联通|中国电信)", RegexOptions.IgnoreCase);
            Regex headerRx = new Regex(@"^(?:名称|大小|修改日期|类型)$");
            Regex junkRx = new Regex(@"^(?:[0-9\s\W口回囚□■▪▫瓮团田·•@©#]+|[0-9A-Za-z口回囚□■▪▫\s\W]{1,4})$");
            Regex endMarkerRx = new Regex(@"^[丷立文]?档?结[束柬]了$");
            Regex toolbarRx = new Regex(@"^(?:编辑|阅读模式|查找替换|工具|分享|收藏|转发|返回|取消|完成|发送|语音|相册)$");
            List<string> kept = new List<string>();
            foreach (string rawLn in cleaned.Replace("\r\n", "\n").Split('\n'))
            {
                string ln = rawLn.Trim();
                if (ln.Length == 0) continue;
                if (endMarkerRx.IsMatch(ln)) break;
                if (timeRx.IsMatch(ln)) continue;
                if (ln.Length <= 14 && netRx.IsMatch(ln)) continue;
                if (headerRx.IsMatch(ln)) continue;
                if (toolbarRx.IsMatch(ln)) continue;
                if (junkRx.IsMatch(ln)) continue;
                kept.Add(ln);
            }
            return string.Join("\n", kept.ToArray());
        }

        private static string SaveUpscaledOcrPng(string imagePath)
        {
            using (System.Drawing.Image src = System.Drawing.Image.FromFile(imagePath))
            {
                double scale = 2.0;
                int w = (int)Math.Round(src.Width * scale);
                int h = (int)Math.Round(src.Height * scale);
                if (w > 3200 || h > 6400)
                {
                    double cap = Math.Min(3200.0 / src.Width, 6400.0 / src.Height);
                    if (cap < 1.0) cap = 1.0;
                    w = Math.Max(1, (int)Math.Round(src.Width * cap));
                    h = Math.Max(1, (int)Math.Round(src.Height * cap));
                }
                using (Bitmap bmp = new Bitmap(w, h))
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.Clear(Color.White);
                    g.DrawImage(src, 0, 0, w, h);
                    string tmp = Path.Combine(Path.GetTempPath(), "pharm02_ocr2x_" + Guid.NewGuid().ToString("N") + ".png");
                    bmp.Save(tmp, ImageFormat.Png);
                    return tmp;
                }
            }
        }

        public static string OcrImageFile(string imagePath, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            {
                error = "图片文件不存在";
                return "";
            }
            string workPath = Path.GetFullPath(imagePath);
            string tempUpscaled = null;
            try
            {
                tempUpscaled = SaveUpscaledOcrPng(workPath);
                workPath = tempUpscaled;
            }
            catch { }
            string ps =
                "[Console]::OutputEncoding = [System.Text.Encoding]::UTF8\n" +
                "Add-Type -AssemblyName System.Runtime.WindowsRuntime\n" +
                "$asTask = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object { $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]\n" +
                "function Await($op, $t) { $m = $asTask.MakeGenericMethod($t); $k = $m.Invoke($null, @($op)); $k.Wait() | Out-Null; $k.Result }\n" +
                "[Windows.Storage.StorageFile,Windows.Storage,ContentType=WindowsRuntime] | Out-Null\n" +
                "[Windows.Graphics.Imaging.BitmapDecoder,Windows.Graphics.Imaging,ContentType=WindowsRuntime] | Out-Null\n" +
                "[Windows.Globalization.Language,Windows.Globalization,ContentType=WindowsRuntime] | Out-Null\n" +
                "[Windows.Media.Ocr.OcrEngine,Windows.Media.Ocr,ContentType=WindowsRuntime] | Out-Null\n" +
                "$f = Await ([Windows.Storage.StorageFile]::GetFileFromPathAsync($env:OCR_IMG_PATH)) ([Windows.Storage.StorageFile])\n" +
                "$s = Await ($f.OpenAsync([Windows.Storage.FileAccessMode]::Read)) ([Windows.Storage.Streams.IRandomAccessStream])\n" +
                "$d = Await ([Windows.Graphics.Imaging.BitmapDecoder]::CreateAsync($s)) ([Windows.Graphics.Imaging.BitmapDecoder])\n" +
                "$b = Await ($d.GetSoftwareBitmapAsync()) ([Windows.Graphics.Imaging.SoftwareBitmap])\n" +
                "$e = [Windows.Media.Ocr.OcrEngine]::TryCreateFromUserProfileLanguages()\n" +
                "if (-not $e) { $e = [Windows.Media.Ocr.OcrEngine]::TryCreateFromLanguage([Windows.Globalization.Language]::new('zh-Hans-CN')) }\n" +
                "if (-not $e) { throw 'NO_OCR_LANG' }\n" +
                "$r = Await ($e.RecognizeAsync($b)) ([Windows.Media.Ocr.OcrResult])\n" +
                "foreach ($ln in $r.Lines) { [Console]::WriteLine($ln.Text) }\n";
            string encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(ps));
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo("powershell.exe", "-NoProfile -NonInteractive -EncodedCommand " + encoded);
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                psi.RedirectStandardError = true;
                psi.StandardOutputEncoding = Encoding.UTF8;
                psi.StandardErrorEncoding = Encoding.UTF8;
                psi.EnvironmentVariables["OCR_IMG_PATH"] = workPath;
                using (Process p = Process.Start(psi))
                {
                    if (p == null) { error = "无法启动系统识别组件"; return ""; }
                    StringBuilder errBuf = new StringBuilder();
                    Thread errReader = new Thread(delegate() { try { errBuf.Append(p.StandardError.ReadToEnd()); } catch { } });
                    errReader.IsBackground = true;
                    errReader.Start();
                    string stdout = p.StandardOutput.ReadToEnd();
                    if (!p.WaitForExit(20000))
                    {
                        try { p.Kill(); } catch { }
                        error = "识别超时，请换张更清晰或尺寸更小的图片";
                        return "";
                    }
                    errReader.Join(1000);
                    if (p.ExitCode != 0)
                    {
                        string es = errBuf.ToString();
                        error = es.Contains("NO_OCR_LANG")
                            ? "系统未启用中文离线识别语言包"
                            : "未能识别出文字（请确认图片清晰且系统已启用中文语言包）";
                        return "";
                    }
                    string cleaned = CleanOcrText(stdout);
                    if (cleaned.Length == 0)
                    {
                        error = "未能识别出文字（请确认图片清晰且系统已启用中文语言包）";
                        return "";
                    }
                    string filtered = FilterNoticeNoise(cleaned);
                    return filtered.Length > 0 ? filtered : cleaned;
                }
            }
            catch (Exception ex)
            {
                error = "识别失败：" + ex.Message;
                return "";
            }
            finally
            {
                if (tempUpscaled != null) { try { File.Delete(tempUpscaled); } catch { } }
            }
        }

        public static string NormalizeChatUrl(string baseUrl)
        {
            string u = (baseUrl ?? "").Trim().TrimEnd('/');
            if (u.Length == 0) return "";
            if (u.EndsWith("/chat/completions", StringComparison.OrdinalIgnoreCase)) return u;
            if (u.EndsWith("/v1", StringComparison.OrdinalIgnoreCase)
                || u.EndsWith("/v1beta", StringComparison.OrdinalIgnoreCase)
                || u.EndsWith("/openai", StringComparison.OrdinalIgnoreCase)
                || u.EndsWith("/api/v3", StringComparison.OrdinalIgnoreCase)
                || Regex.IsMatch(u, @"/v[1-4]/", RegexOptions.IgnoreCase))
                return u + "/chat/completions";
            return u + "/v1/chat/completions";
        }

        private static string EncodeImageForAiDataUrl(string imagePath)
        {
            using (System.Drawing.Image src = System.Drawing.Image.FromFile(imagePath))
            {
                int w = src.Width, h = src.Height;
                int maxSide = Math.Max(w, h);
                if (maxSide > 1024)
                {
                    double r = 1024.0 / maxSide;
                    w = Math.Max(1, (int)Math.Round(w * r));
                    h = Math.Max(1, (int)Math.Round(h * r));
                }
                using (Bitmap bmp = new Bitmap(w, h))
                using (Graphics g = Graphics.FromImage(bmp))
                using (MemoryStream ms = new MemoryStream())
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.Clear(Color.White);
                    g.DrawImage(src, 0, 0, w, h);
                    System.Drawing.Imaging.ImageCodecInfo jpgCodec = null;
                    foreach (System.Drawing.Imaging.ImageCodecInfo c in System.Drawing.Imaging.ImageCodecInfo.GetImageEncoders())
                        if (c.MimeType == "image/jpeg") { jpgCodec = c; break; }
                    if (jpgCodec != null)
                    {
                        using (System.Drawing.Imaging.EncoderParameters ep = new System.Drawing.Imaging.EncoderParameters(1))
                        {
                            ep.Param[0] = new System.Drawing.Imaging.EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 78L);
                            bmp.Save(ms, jpgCodec, ep);
                        }
                        return "data:image/jpeg;base64," + Convert.ToBase64String(ms.ToArray());
                    }
                    bmp.Save(ms, ImageFormat.Png);
                    return "data:image/png;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        private static string DictStr(Dictionary<string, object> d, string key)
        {
            object v;
            if (d == null || !d.TryGetValue(key, out v) || v == null) return "";
            return v.ToString().Trim();
        }

        private static List<string> DictStrList(Dictionary<string, object> d, string key)
        {
            List<string> list = new List<string>();
            object v;
            if (d == null || !d.TryGetValue(key, out v) || v == null) return list;
            string sv = v as string;
            if (sv != null)
            {
                foreach (string p in Regex.Split(sv, @"[、，,\r\n]+"))
                    if (p.Trim().Length > 0) list.Add(p.Trim());
                return list;
            }
            System.Collections.IEnumerable seq = v as System.Collections.IEnumerable;
            if (seq != null)
            {
                foreach (object item in seq)
                {
                    if (item == null) continue;
                    string s = item.ToString().Trim();
                    if (s.Length > 0) list.Add(s);
                }
            }
            return list;
        }

        public static string NormalizeTargetFormat(string raw)
        {
            string s = (raw ?? "").Trim().ToLowerInvariant();
            if (s.Length == 0 || s == "自动" || s == "不限" || s == "auto") return "";
            if (!s.StartsWith(".")) s = "." + s;
            if (s == ".jpeg") s = ".jpg";
            if (s == ".doc" || s == ".wps") s = ".docx";
            if (s == ".pdf" || s == ".docx" || s == ".jpg" || s == ".png") return s;
            return "";
        }

        private static bool DictBool(Dictionary<string, object> d, string key)
        {
            object v;
            if (d == null || !d.TryGetValue(key, out v) || v == null) return false;
            if (v is bool) return (bool)v;
            bool b;
            return bool.TryParse(v.ToString().Trim(), out b) && b;
        }

        public static NoticeInfo ParseAiNoticeJson(string content, string groupName, out string cleanText)
        {
            cleanText = "";
            string grp = string.IsNullOrWhiteSpace(groupName) ? CLASS_NAME : groupName.Trim();
            string s = (content ?? "").Trim();
            if (s.Length == 0) return null;
            s = Regex.Replace(s, @"^```(?:json)?\s*", "", RegexOptions.IgnoreCase);
            s = Regex.Replace(s, @"\s*```$", "");
            int l = s.IndexOf('{');
            int r = s.LastIndexOf('}');
            if (l < 0 || r <= l) return null;
            string json = s.Substring(l, r - l + 1);
            Dictionary<string, object> d = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json);
            if (d == null) return null;

            cleanText = DictStr(d, "cleanText");
            string taskName = DictStr(d, "taskName");
            string deadline = DictStr(d, "deadline");
            string template = DictStr(d, "template");
            string email = DictStr(d, "email");
            string emailSubjectRaw = DictStr(d, "emailSubject");
            string emailSubject = emailSubjectRaw.Length > 0 ? Regex.Replace(emailSubjectRaw, @"专业班级|班级|[Xx×某]{1,3}班", grp).Trim() : "";
            string reqFmt = NormalizeTargetFormat(DictStr(d, "requiredFormat"));
            List<string> subs = DictStrList(d, "subItems");
            bool bySubDir = d.ContainsKey("groupByStudentFolder") ? DictBool(d, "groupByStudentFolder") : (subs.Count >= 2);
            string specialNotes = DictStr(d, "specialNotes");
            string zipRaw = DictStr(d, "zipName");
            string zipName = zipRaw.Length > 0
                ? Regex.Replace(Regex.Replace(StripQuotes(zipRaw), @"专业班级|班级|[Xx×某]{1,3}班", grp), @"\.(?:zip|rar|7z)$", "", RegexOptions.IgnoreCase).Trim()
                : "";
            if (zipName.Length == 0 && taskName.Length > 0) zipName = grp + "-" + Sanitize(taskName);

            List<string> checks = DictStrList(d, "checklist");
            List<string> attsRaw = DictStrList(d, "attachments");
            List<string> atts = new List<string>();
            foreach (string a in attsRaw)
            {
                string na = Regex.Replace(a, @"专业班级|班级|[Xx×某]{1,3}班", grp).Trim();
                if (na.Length > 0) atts.Add(na);
            }
            string flat = Regex.Replace(cleanText, @"\s+", " ").Trim();
            return new NoticeInfo
            {
                taskName = taskName,
                deadline = deadline,
                template = template,
                zipName = zipName,
                email = email,
                emailSubject = emailSubject,
                requiredFormat = reqFmt,
                groupByStudentFolder = bySubDir,
                checklistText = string.Join("\n", checks.ToArray()),
                specialNotes = specialNotes,
                subItemsText = string.Join("、", subs.ToArray()),
                attachmentsText = string.Join("\n", atts.ToArray()),
                summary = flat.Length > 60 ? flat.Substring(0, 60) : flat
            };
        }

        private static void ApplyFastModelParams(Dictionary<string, object> payload, string model, int maxTokens)
        {
            payload["max_tokens"] = maxTokens;
            string m = (model ?? "").Trim();
            if (m.StartsWith("deepseek-v4", StringComparison.OrdinalIgnoreCase) || m.StartsWith("qwen3", StringComparison.OrdinalIgnoreCase))
                payload["enable_thinking"] = false;
        }

        private static string PostChatCompletion(string apiUrl, string apiKey, Dictionary<string, object> payload, int timeoutMs, out int statusCode, out string error)
        {
            statusCode = 0; error = "";
            string endpoint = NormalizeChatUrl(apiUrl);
            if (endpoint.Length == 0) { error = "未填写接口地址"; return ""; }
            string body = new JavaScriptSerializer { MaxJsonLength = 32 * 1024 * 1024 }.Serialize(payload);
            byte[] bytes = Encoding.UTF8.GetBytes(body);
            for (int attempt = 0; attempt < 2; attempt++)
            {
                statusCode = 0; error = "";
                try
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls12;
                    HttpWebRequest req = (HttpWebRequest)WebRequest.Create(endpoint);
                    req.Method = "POST";
                    req.ContentType = "application/json; charset=utf-8";
                    req.Timeout = timeoutMs;
                    req.ReadWriteTimeout = timeoutMs;
                    req.UserAgent = "Pharm02Collector/" + APP_VERSION;
                    if (!string.IsNullOrWhiteSpace(apiKey))
                        req.Headers["Authorization"] = "Bearer " + apiKey.Trim();
                    req.ContentLength = bytes.Length;
                    using (Stream st = req.GetRequestStream()) st.Write(bytes, 0, bytes.Length);
                    using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                    using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                    {
                        statusCode = (int)resp.StatusCode;
                        return ExtractChatContent(sr.ReadToEnd(), out error);
                    }
                }
                catch (WebException wex)
                {
                    HttpWebResponse hwr = wex.Response as HttpWebResponse;
                    string detail = "";
                    if (hwr != null)
                    {
                        statusCode = (int)hwr.StatusCode;
                        try
                        {
                            using (StreamReader sr = new StreamReader(hwr.GetResponseStream(), Encoding.UTF8))
                                detail = sr.ReadToEnd();
                        }
                        catch { }
                    }
                    if (detail.Length > 180) detail = detail.Substring(0, 180);
                    error = statusCode > 0
                        ? ("HTTP " + statusCode + (detail.Length > 0 ? "：" + Regex.Replace(detail, @"\s+", " ") : ""))
                        : wex.Message;
                    if (statusCode == 0 && attempt == 0) { Thread.Sleep(250); continue; }
                    return "";
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                    if (attempt == 0) { Thread.Sleep(250); continue; }
                    return "";
                }
            }
            return "";
        }

        private static string ExtractChatContent(string respJson, out string error)
        {
            error = "";
            try
            {
                Dictionary<string, object> root = new JavaScriptSerializer { MaxJsonLength = 16 * 1024 * 1024 }.Deserialize<Dictionary<string, object>>(respJson);
                object choicesObj;
                if (root == null || !root.TryGetValue("choices", out choicesObj)) { error = "接口返回缺少 choices"; return ""; }
                System.Collections.IEnumerable choices = choicesObj as System.Collections.IEnumerable;
                if (choices == null) { error = "接口返回 choices 格式异常"; return ""; }
                foreach (object c in choices)
                {
                    Dictionary<string, object> cd = c as Dictionary<string, object>;
                    if (cd == null || !cd.ContainsKey("message")) continue;
                    Dictionary<string, object> md = cd["message"] as Dictionary<string, object>;
                    if (md == null || !md.ContainsKey("content") || md["content"] == null) continue;
                    string str = md["content"] as string;
                    if (str != null) return str;
                    System.Collections.IEnumerable parts = md["content"] as System.Collections.IEnumerable;
                    if (parts != null)
                    {
                        StringBuilder sb = new StringBuilder();
                        foreach (object p in parts)
                        {
                            Dictionary<string, object> pd = p as Dictionary<string, object>;
                            if (pd != null && pd.ContainsKey("text") && pd["text"] != null) sb.Append(pd["text"].ToString());
                        }
                        if (sb.Length > 0) return sb.ToString();
                    }
                }
                error = "接口返回内容为空";
                return "";
            }
            catch (Exception ex) { error = "解析接口响应失败：" + ex.Message; return ""; }
        }

        public static bool TestAiConnection(string apiUrl, string apiKey, string model, out string message)
        {
            message = "";
            if (string.IsNullOrWhiteSpace(apiUrl) || string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(model))
            {
                message = "请填全接口地址、API Key 和模型名称";
                return false;
            }
            Dictionary<string, object> msg = new Dictionary<string, object>();
            msg["role"] = "user"; msg["content"] = "只回复OK";
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["model"] = model.Trim();
            payload["messages"] = new object[] { msg };
            ApplyFastModelParams(payload, model, 64);
            int code; string err;
            string reply = PostChatCompletion(apiUrl, apiKey, payload, 15000, out code, out err);
            if (!string.IsNullOrEmpty(err)) { message = "连接失败：" + err; return false; }
            message = "连接成功：" + (reply.Length > 30 ? reply.Substring(0, 30) : reply).Trim();
            return true;
        }

        public static NoticeInfo AnalyzeNoticeWithAi(string apiUrl, string apiKey, string model, string groupName, string imagePath, string rawText, out string cleanText, out string modeNote, out string error)
        {
            cleanText = ""; modeNote = ""; error = "";
            string grp = string.IsNullOrWhiteSpace(groupName) ? CLASS_NAME : groupName.Trim();
            string sysPrompt =
                "你是高校班级收作业通知解析助手，当前班级「" + grp + "」。忽略手机状态栏/编辑/阅读模式/工具栏等无关文字，只输出一个紧凑合法 JSON 对象（不要 markdown 代码块或解释）：\n" +
                "{\"cleanText\":\"1-2句极简要点总结（≤60字）\",\"taskName\":\"2-10字任务名\",\"deadline\":\"截止时间原话，无则空\",\"subItems\":[\"仅列每位同学需各自上交的多份材料短名，如实践2感想、实践4感想、证明材料；不含班委工作步骤；单份则[]\"],\"template\":\"仅限个人文件模板，用{学号}{姓名}{任务名}{班级}，默认{学号}-{姓名}-{任务名}\",\"zipName\":\"总压缩包名不含.zip（XXX班替换为" + grp + "）\",\"email\":\"收件邮箱，无则空\",\"emailSubject\":\"邮件主题要求（XXX班替换为" + grp + "），无则空\",\"attachments\":[\"最终要发出的所有文件名（XXX班替换为" + grp + "）\"],\"requiredFormat\":\".pdf/.docx/.jpg/.png或空\",\"groupByStudentFolder\":false,\"checklist\":[\"班委自己要做的事短句\"],\"specialNotes\":\"一句话提醒，无则空\"}。若通知提到把几项作业放同一个文件夹，groupByStudentFolder设为true。";
            Dictionary<string, object> sysMsg = new Dictionary<string, object>();
            sysMsg["role"] = "system"; sysMsg["content"] = sysPrompt;

            string content = "";
            int statusCode = 0;
            bool hasImage = !string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath);
            string textToSend = (rawText ?? "").Trim();

            if (hasImage)
            {
                string dataUrl;
                try { dataUrl = EncodeImageForAiDataUrl(imagePath); }
                catch (Exception ex) { error = "读取图片失败：" + ex.Message; return null; }
                Dictionary<string, object> pText = new Dictionary<string, object>();
                pText["type"] = "text"; pText["text"] = "请精准识别并结构化解析这张作业通知截图。";
                Dictionary<string, object> imgUrlObj = new Dictionary<string, object>();
                imgUrlObj["url"] = dataUrl;
                Dictionary<string, object> pImg = new Dictionary<string, object>();
                pImg["type"] = "image_url"; pImg["image_url"] = imgUrlObj;
                Dictionary<string, object> userMsg = new Dictionary<string, object>();
                userMsg["role"] = "user"; userMsg["content"] = new object[] { pText, pImg };
                Dictionary<string, object> payload = new Dictionary<string, object>();
                payload["model"] = model.Trim();
                payload["messages"] = new object[] { sysMsg, userMsg };
                payload["temperature"] = 0.1;
                ApplyFastModelParams(payload, model, 900);
                content = PostChatCompletion(apiUrl, apiKey, payload, 45000, out statusCode, out error);
                if (string.IsNullOrEmpty(error))
                {
                    modeNote = "多模态识图";
                }
                else if (statusCode == 400 || statusCode == 422)
                {
                    string ocrErr;
                    string ocrTxt = OcrImageFile(imagePath, out ocrErr);
                    if (ocrTxt.Length == 0) { error = "模型不支持图片且本地OCR失败：" + ocrErr; return null; }
                    textToSend = ocrTxt;
                    error = "";
                    modeNote = "OCR + AI 理解";
                }
                else return null;
            }

            if (content.Length == 0)
            {
                if (textToSend.Length == 0) { error = "没有可解析的通知内容"; return null; }
                Dictionary<string, object> userMsg = new Dictionary<string, object>();
                userMsg["role"] = "user"; userMsg["content"] = "请解析以下通知：\n" + textToSend;
                Dictionary<string, object> payload = new Dictionary<string, object>();
                payload["model"] = model.Trim();
                payload["messages"] = new object[] { sysMsg, userMsg };
                payload["temperature"] = 0.1;
                ApplyFastModelParams(payload, model, 900);
                content = PostChatCompletion(apiUrl, apiKey, payload, 25000, out statusCode, out error);
                if (!string.IsNullOrEmpty(error)) return null;
                if (modeNote.Length == 0) modeNote = "文本 AI 理解";
            }

            try
            {
                NoticeInfo info = ParseAiNoticeJson(content, grp, out cleanText);
                if (info == null) { error = "AI 返回格式异常，无法解析 JSON"; return null; }
                if (string.IsNullOrEmpty(cleanText) && textToSend.Length > 0) cleanText = textToSend;
                return info;
            }
            catch (Exception ex)
            {
                error = "AI 返回 JSON 解析失败：" + ex.Message;
                return null;
            }
        }

        public static NoticeInfo RefineNoticeWithAi(string apiUrl, string apiKey, string model, string groupName, NoticeInfo current, string currentCleanText, string extraInstruction, out string cleanText, out string error)
        {
            cleanText = currentCleanText ?? ""; error = "";
            string grp = string.IsNullOrWhiteSpace(groupName) ? CLASS_NAME : groupName.Trim();
            if (string.IsNullOrWhiteSpace(extraInstruction)) { error = "请输入要补充或修改的要求"; return null; }
            string sysPrompt =
                "你是高校班级收作业通知解析助手，当前班级为「" + grp + "」。请基于用户提供的【当前方案 JSON】和【补充/修改要求】，保留未涉及的字段，只按新要求修改或补充对应字段。只输出一个合法 JSON 对象（不要 markdown 代码块或解释），字段同：\n" +
                "{\"cleanText\":\"\",\"taskName\":\"\",\"deadline\":\"\",\"subItems\":[],\"template\":\"\",\"zipName\":\"\",\"email\":\"\",\"emailSubject\":\"\",\"attachments\":[],\"requiredFormat\":\".pdf/.docx/.jpg/.png或空\",\"groupByStudentFolder\":false,\"checklist\":[],\"specialNotes\":\"\"}";
            Dictionary<string, object> curMap = new Dictionary<string, object>();
            curMap["cleanText"] = currentCleanText ?? "";
            curMap["taskName"] = current != null ? (current.taskName ?? "") : "";
            curMap["deadline"] = current != null ? (current.deadline ?? "") : "";
            curMap["subItems"] = current != null ? ParseSubItems(current.subItemsText) : new List<string>();
            curMap["template"] = current != null ? (current.template ?? "") : "{学号}-{姓名}-{任务名}";
            curMap["zipName"] = current != null ? (current.zipName ?? "") : "";
            curMap["email"] = current != null ? (current.email ?? "") : "";
            curMap["emailSubject"] = current != null ? (current.emailSubject ?? "") : "";
            curMap["attachments"] = (current != null && !string.IsNullOrEmpty(current.attachmentsText)) ? new List<string>(current.attachmentsText.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)) : new List<string>();
            curMap["requiredFormat"] = current != null ? (current.requiredFormat ?? "") : "";
            curMap["groupByStudentFolder"] = current != null && current.groupByStudentFolder;
            curMap["checklist"] = (current != null && !string.IsNullOrEmpty(current.checklistText)) ? new List<string>(current.checklistText.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)) : new List<string>();
            curMap["specialNotes"] = current != null ? (current.specialNotes ?? "") : "";

            Dictionary<string, object> sysMsg = new Dictionary<string, object>();
            sysMsg["role"] = "system"; sysMsg["content"] = sysPrompt;
            Dictionary<string, object> userMsg = new Dictionary<string, object>();
            userMsg["role"] = "user";
            userMsg["content"] = "【当前方案 JSON】\n" + Json.Serialize(curMap) + "\n\n【补充/修改要求】\n" + extraInstruction.Trim();
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["model"] = model.Trim();
            payload["messages"] = new object[] { sysMsg, userMsg };
            payload["temperature"] = 0.1;
            ApplyFastModelParams(payload, model, 900);

            int code;
            string content = PostChatCompletion(apiUrl, apiKey, payload, 25000, out code, out error);
            if (!string.IsNullOrEmpty(error)) return null;
            try
            {
                NoticeInfo info = ParseAiNoticeJson(content, grp, out cleanText);
                if (info == null) { error = "AI 返回格式异常，无法解析 JSON"; return null; }
                if (string.IsNullOrEmpty(cleanText)) cleanText = currentCleanText ?? "";
                return info;
            }
            catch (Exception ex) { error = "AI 返回 JSON 解析失败：" + ex.Message; return null; }
        }

        public static string MatchSubItem(List<string> subItems, string fileName, bool isImage)
        {
            if (subItems == null || subItems.Count == 0 || string.IsNullOrWhiteSpace(fileName)) return "";
            string compact = NormalizeCnDigits(Regex.Replace(fileName, @"\s+", ""));
            // Pass 1: direct sub-item name substring match
            foreach (string item in subItems)
            {
                string ci = NormalizeCnDigits(Regex.Replace(item, @"\s+", ""));
                if (ci.Length > 0 && compact.IndexOf(ci, StringComparison.OrdinalIgnoreCase) >= 0) return item;
            }
            // Pass 2: generic token-overlap scoring (digits + 2-char CJK bi-grams + generic synonyms)
            string bestItem = "";
            int bestScore = 0, bestCount = 0;
            bool fileReflect = compact.Contains("感想") || compact.Contains("心得") || compact.Contains("体会");
            bool fileProof = compact.Contains("证明") || compact.Contains("凭证") || compact.Contains("截图") || compact.Contains("打卡") || compact.Contains("照片");
            foreach (string item in subItems)
            {
                string ci = NormalizeCnDigits(Regex.Replace(item, @"\s+", ""));
                int score = 0;
                MatchCollection nums = Regex.Matches(ci, @"\d+");
                foreach (Match nm in nums)
                {
                    if (compact.Contains(nm.Value)) score += 3;
                    else score -= 1;
                }
                HashSet<string> seenBigrams = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i + 1 < ci.Length; i++)
                {
                    char c1 = ci[i], c2 = ci[i + 1];
                    if (c1 >= '\u4e00' && c1 <= '\u9fa5' && c2 >= '\u4e00' && c2 <= '\u9fa5')
                    {
                        string bg = ci.Substring(i, 2);
                        if (seenBigrams.Add(bg) && compact.Contains(bg)) score += 2;
                    }
                }
                if (fileReflect && (ci.Contains("感想") || ci.Contains("心得") || ci.Contains("体会"))) score += 2;
                if (fileProof && (ci.Contains("证明") || ci.Contains("凭证") || ci.Contains("截图") || ci.Contains("打卡") || ci.Contains("照片"))) score += 2;
                if (score > bestScore) { bestScore = score; bestItem = item; bestCount = 1; }
                else if (score == bestScore && score > 0) bestCount++;
            }
            if (bestScore >= 2 && bestCount == 1) return bestItem;
            // Pass 3: unique fallback by image vs document type
            string typePattern = isImage ? @"图|照|证明|凭证|打卡" : @"感想|心得|报告|方案|表|总结|承诺";
            List<string> typeHits = new List<string>();
            foreach (string item in subItems)
            {
                if (Regex.IsMatch(item, typePattern)) typeHits.Add(item);
            }
            if (typeHits.Count == 1) return typeHits[0];
            return "";
        }

        private static string JoinWrappedNoticeLines(string cleaned)
        {
            if (string.IsNullOrEmpty(cleaned)) return "";
            string[] lines = cleaned.Split('\n');
            StringBuilder sb = new StringBuilder();
            Regex fileExtRx = new Regex(@"\.(?:zip|rar|7z|xlsx?|docx?|wps|pdf|pptx?|png|jpe?g)\b", RegexOptions.IgnoreCase);
            for (int i = 0; i < lines.Length; i++)
            {
                string cur = lines[i].Trim();
                if (cur.Length == 0) continue;
                if (sb.Length == 0) { sb.Append(cur); continue; }
                string prev = lines[i - 1].Trim();
                bool prevEnds = Regex.IsMatch(prev, @"[。！？；：:.]$") || fileExtRx.IsMatch(prev);
                bool curStartsList = Regex.IsMatch(cur, @"^\d+[\.、\)）]") || fileExtRx.IsMatch(cur);
                if (prevEnds || curStartsList)
                {
                    sb.Append('\n').Append(cur);
                }
                else
                {
                    char a = prev[prev.Length - 1], b = cur[0];
                    bool bothCjk = (a >= '\u4e00' && a <= '\u9fa5') && (b >= '\u4e00' && b <= '\u9fa5');
                    if (!bothCjk) sb.Append(' ');
                    sb.Append(cur);
                }
            }
            return sb.ToString();
        }

        private static string ExtractSubItemsFromJoined(string joined)
        {
            string[] patterns = new string[]
            {
                @"(?:收集|收齐|提交|上交|包括|包含|需要交|需交|交齐|材料[：:]|内容[：:]|作业[：:]|资料[：:])[^。；\n]{0,24}[：:]\s*([^，。；\n]{4,64})",
                @"(?:收集|收齐|提交|上交)(?:好)?(?:本班|全班|大家|各位|同学)?(?:同学)?(?:的)?([^，。；\n]{4,50}(?:、|和|及|与|\+|＋)[^，。；\n]{2,40})"
            };
            Regex fillerRx = new Regex(@"放在|文件夹|命名|发邮箱|发至|打分表|截止|压缩包|打包");
            Regex prefixRx = new Regex(@"^([\u4e00-\u9fa5]{1,4}\d+)[\u4e00-\u9fa5]{1,4}$");
            foreach (string pat in patterns)
            {
                foreach (Match m in Regex.Matches(joined, pat))
                {
                    string seg = m.Groups[1].Value.Trim();
                    string[] parts = Regex.Split(seg, @"[、，,+＋]|以及|和|及|与");
                    List<string> kept = new List<string>();
                    foreach (string rawPart in parts)
                    {
                        string p = StripQuotes(rawPart).Trim();
                        p = Regex.Replace(p, @"^(?:以及|还有|包括|包含|并|请)", "").Trim();
                        if (p.Length > 2) p = Regex.Replace(p, @"(?:材料|文件|文档|等)$", "").Trim();
                        if (p.Length < 2 || p.Length > 14 || fillerRx.IsMatch(p)) continue;
                        if (p.Length == 2 && kept.Count > 0)
                        {
                            Match pm = prefixRx.Match(kept[kept.Count - 1]);
                            if (pm.Success && !p.StartsWith(pm.Groups[1].Value)) p = pm.Groups[1].Value + p;
                        }
                        bool dup = false;
                        foreach (string ex in kept) if (string.Equals(ex, p, StringComparison.OrdinalIgnoreCase)) { dup = true; break; }
                        if (!dup) kept.Add(p);
                    }
                    if (kept.Count >= 2 && kept.Count <= 8) return string.Join("、", kept.ToArray());
                }
            }
            return "";
        }

        public static NoticeInfo ParseNotice(string text) { return ParseNotice(text, CLASS_NAME); }
        public static NoticeInfo ParseNotice(string text, string groupName)
        {
            string grp = string.IsNullOrWhiteSpace(groupName) ? CLASS_NAME : groupName.Trim();
            string cleaned = CleanOcrText(text ?? "");
            NoticeInfo info = new NoticeInfo { taskName = "", deadline = "", template = "", zipName = "", summary = "", email = "", subItemsText = "", attachmentsText = "" };
            if (cleaned.Length == 0) return info;
            string joined = JoinWrappedNoticeLines(cleaned);
            string flat = Regex.Replace(cleaned, @"\s+", " ");
            info.summary = flat.Length > 60 ? flat.Substring(0, 60) : flat;

            Match em = Regex.Match(cleaned, @"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}");
            if (em.Success) info.email = em.Value;

            // Generic file/attachment list extraction
            List<string> atts = new List<string>();
            HashSet<string> attSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string zipFromList = "";
            Regex fnRx = new Regex(@"([^\r\n\\/:*?""<>|]{2,48}\.(?:zip|rar|7z|xlsx?|docx?|wps|pdf|pptx?|png|jpe?g))(?![A-Za-z0-9])", RegexOptions.IgnoreCase);
            foreach (string ln in cleaned.Split('\n'))
            {
                foreach (Match fm in fnRx.Matches(ln))
                {
                    string fn = fm.Groups[1].Value.Trim();
                    fn = Regex.Replace(fn, @"^\s*(?:\d+[\.、）\)]\s*|[•·\-\*\[\]\(\)口回囚□■▪▫@©#]+\s*)", "").Trim();
                    fn = Regex.Replace(fn, @"^0(?=[\u4e00-\u9fa5])", "").Trim();
                    fn = Regex.Replace(fn, @"^[A-Za-z0-9口回囚□■▪▫\W]{1,2}\s+(?=[\u4e00-\u9fa5]|[Xx×]{2,}班)", "").Trim();
                    fn = Regex.Replace(fn, @"专业班级|班级|[Xx×某]{1,3}班", grp);
                    if (fn.Length < 4) continue;
                    if (attSet.Add(fn)) atts.Add(fn);
                    if (zipFromList.Length == 0 && fn.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                        zipFromList = fn.Substring(0, fn.Length - 4).Trim();
                }
            }
            if (atts.Count > 0) info.attachmentsText = string.Join("\n", atts.ToArray());

            // Generic multi-item extraction
            info.subItemsText = ExtractSubItemsFromJoined(joined);

            // Task name: 《…》/「…」 → zipFromList stem → verb clause
            Match bm = Regex.Match(joined, @"[《「]([^》」]{2,24})[》」]");
            if (bm.Success) info.taskName = StripQuotes(bm.Groups[1].Value);
            else if (zipFromList.Length > 0)
            {
                string tn = zipFromList;
                if (tn.StartsWith(grp, StringComparison.OrdinalIgnoreCase)) tn = tn.Substring(grp.Length);
                tn = tn.TrimStart('-', '_', ' ', '—');
                if (tn.Length > 0) info.taskName = tn;
            }
            if (info.taskName.Length == 0)
            {
                Match tm = Regex.Match(joined, @"(?:收集|收齐|提交|上交|交一下|主题为|任务[：:]\s*)(?:好)?(?:本班|大家|全班)?(?:同学)?(?:的)?([^，。；：\n]{2,20})");
                if (tm.Success) info.taskName = Regex.Replace(StripQuotes(tm.Groups[1].Value), @"\s*(?:word|pdf|excel|ppt|docx?|xlsx?|pptx?|文档|材料|附件)$", "", RegexOptions.IgnoreCase).Trim();
            }

            Match dm = Regex.Match(joined, @"(?:于|在)?((?:今天|今晚|明天|明晚|后天|本周[一二三四五六日天]|下周[一二三四五六日天]|\d{1,2}\s*月\s*\d{1,2}\s*[日号])[^，。；\n]{0,14}(?:前|之前|截止))");
            if (dm.Success) info.deadline = Regex.Replace(StripQuotes(dm.Groups[1].Value), @"\s+", "");

            Regex tplRx = new Regex(@"(?:个人文件|文件|附件|文档|截图|图片)?\s*命名(?:为|格式|要求)?[：:是为\s]*[“""「《]?([^”""」》，。；\n]{3,36})");
            foreach (Match m in tplRx.Matches(joined))
            {
                int start = Math.Max(0, m.Index - 6);
                if (Regex.IsMatch(joined.Substring(start, Math.Min(joined.Length - start, (m.Index - start) + 4)), @"(?:压缩包|打包|总文件|文件夹)")) continue;
                string cand = Regex.Replace(ReplaceNoticeTokens(m.Groups[1].Value), @"\.(?:doc|docx|pdf|png|jpe?g|xlsx?|pptx?|zip|rar)$", "", RegexOptions.IgnoreCase).Trim();
                if (cand.Length > 0) { info.template = cand; break; }
            }
            if (info.template.Length == 0 && info.subItemsText.Length > 0) info.template = "{学号}-{姓名}-{任务名}";

            Match zm = Regex.Match(joined, @"(?:压缩包|打包|总文件|文件夹)(?:命名|名称|名)?(?:为|要求)?[：:是为\s]*[“""「《]?([^”""」》，。；\n]{2,40})");
            if (zm.Success) info.zipName = Regex.Replace(Regex.Replace(StripQuotes(zm.Groups[1].Value), @"专业班级|班级|[Xx×某]{1,3}班", grp), @"\.(?:zip|rar|7z)$", "", RegexOptions.IgnoreCase).Trim();
            else if (zipFromList.Length > 0) info.zipName = zipFromList;
            else if (info.taskName.Length > 0) info.zipName = grp + "-" + Sanitize(info.taskName);
            if (info.subItemsText.Length > 0) info.groupByStudentFolder = true;
            return info;
        }

        public static FolderStatus ScanFolder(List<Student> roster, string taskDir) { return ScanFolder(roster, taskDir, null); }
        public static FolderStatus ScanFolder(List<Student> roster, string taskDir, List<string> subItems)
        {
            Dictionary<string, List<string>> map = new Dictionary<string, List<string>>();
            Dictionary<string, List<string>> missingMap = new Dictionary<string, List<string>>();
            List<string> files = new List<string>(); List<string> pendingFiles = new List<string>();
            if (Directory.Exists(taskDir))
            {
                foreach (string f in Directory.GetFiles(taskDir))
                {
                    string name = Path.GetFileName(f); if (IsJunk(name)) continue;
                    files.Add(f); Student s = MatchStudent(roster, name);
                    if (s != null) { string k = StudentKey(s); if (!map.ContainsKey(k)) map[k] = new List<string>(); map[k].Add(f); }
                }
                foreach (string subDir in Directory.GetDirectories(taskDir))
                {
                    string dName = Path.GetFileName(subDir);
                    if (string.Equals(dName, "_待确认", StringComparison.OrdinalIgnoreCase)) continue;
                    Student folderStu = MatchStudent(roster, dName);
                    foreach (string f in Directory.GetFiles(subDir))
                    {
                        string name = Path.GetFileName(f); if (IsJunk(name)) continue;
                        files.Add(f);
                        Student s = MatchStudent(roster, name) ?? folderStu;
                        if (s != null) { string k = StudentKey(s); if (!map.ContainsKey(k)) map[k] = new List<string>(); map[k].Add(f); }
                    }
                }
                files.Sort(StringComparer.OrdinalIgnoreCase);
                string pDir = Path.Combine(taskDir, "_待确认");
                if (Directory.Exists(pDir)) { foreach (string f in Directory.GetFiles(pDir)) if (!IsJunk(Path.GetFileName(f))) pendingFiles.Add(f); pendingFiles.Sort(StringComparer.OrdinalIgnoreCase); }
            }
            bool multi = subItems != null && subItems.Count > 0;
            List<Student> submitted = new List<Student>(); List<Student> partial = new List<Student>(); List<Student> missing = new List<Student>();
            foreach (Student s in roster)
            {
                string k = StudentKey(s);
                if (!map.ContainsKey(k))
                {
                    missing.Add(s);
                    if (multi) missingMap[k] = new List<string>(subItems);
                    continue;
                }
                if (!multi) { submitted.Add(s); continue; }
                HashSet<string> covered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (string fp in map[k])
                {
                    string tag = MatchSubItem(subItems, Path.GetFileName(fp), IsImage(fp));
                    if (tag.Length > 0) covered.Add(tag);
                }
                List<string> missItems = new List<string>();
                foreach (string item in subItems) if (!covered.Contains(item)) missItems.Add(item);
                if (missItems.Count == 0) submitted.Add(s);
                else { partial.Add(s); missingMap[k] = missItems; }
            }
            return new FolderStatus { Submitted = submitted, Partial = partial, Missing = missing, FilesByStudent = map, MissingSubItemsByStudent = missingMap, Files = files, PendingFiles = pendingFiles };
        }

        private static string CsvEscape(string s) { return "\"" + (s ?? "").Replace("\"", "\"\"") + "\""; }
        public static string ExportCsv(List<Student> roster, string taskDir, string csvPath) { return ExportCsv(roster, taskDir, csvPath, null); }
        public static string ExportCsv(List<Student> roster, string taskDir, string csvPath, List<string> subItems)
        {
            FolderStatus st = ScanFolder(roster, taskDir, subItems); StringBuilder sb = new StringBuilder();
            bool multi = subItems != null && subItems.Count > 0;
            if (!multi)
            {
                sb.AppendLine("\"序号\",\"学号\",\"姓名\",\"状态\",\"文件\"");
                foreach (Student s in roster)
                {
                    string k = StudentKey(s);
                    bool done = st.FilesByStudent.ContainsKey(k);
                    List<string> names = new List<string>(); if (done) foreach (string p in st.FilesByStudent[k]) names.Add(Path.GetFileName(p));
                    sb.AppendLine(string.Join(",", new string[] { CsvEscape(s.index.ToString()), CsvEscape(s.id ?? ""), CsvEscape(s.name), CsvEscape(done ? "已交" : "未交"), CsvEscape(string.Join(" | ", names.ToArray())) }));
                }
            }
            else
            {
                List<string> header = new List<string> { CsvEscape("序号"), CsvEscape("学号"), CsvEscape("姓名") };
                foreach (string item in subItems) header.Add(CsvEscape(item));
                header.Add(CsvEscape("完成数")); header.Add(CsvEscape("状态")); header.Add(CsvEscape("文件"));
                sb.AppendLine(string.Join(",", header.ToArray()));
                foreach (Student s in roster)
                {
                    string k = StudentKey(s);
                    List<string> stuFiles = st.FilesByStudent.ContainsKey(k) ? st.FilesByStudent[k] : new List<string>();
                    List<string> missItems = st.MissingSubItemsByStudent.ContainsKey(k) ? st.MissingSubItemsByStudent[k] : new List<string>();
                    HashSet<string> missSet = new HashSet<string>(missItems, StringComparer.OrdinalIgnoreCase);
                    List<string> row = new List<string> { CsvEscape(s.index.ToString()), CsvEscape(s.id ?? ""), CsvEscape(s.name) };
                    int got = 0;
                    foreach (string item in subItems) { bool ok = !missSet.Contains(item); if (ok) got++; row.Add(CsvEscape(ok ? "已交" : "未交")); }
                    row.Add(CsvEscape(got + "/" + subItems.Count));
                    row.Add(CsvEscape(got == subItems.Count ? "全齐" : (stuFiles.Count > 0 ? "缺项" : "未交")));
                    List<string> names = new List<string>(); foreach (string p in stuFiles) names.Add(Path.GetFileName(p));
                    row.Add(CsvEscape(string.Join(" | ", names.ToArray())));
                    sb.AppendLine(string.Join(",", row.ToArray()));
                }
            }
            string parent = Path.GetDirectoryName(csvPath); if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
            File.WriteAllText(csvPath, sb.ToString(), new UTF8Encoding(true));
            return csvPath;
        }

        public static void BuildZip(string taskDir, string zipPath) { BuildZip(taskDir, zipPath, null, false); }
        public static void BuildZip(string taskDir, string zipPath, List<Student> roster, bool groupByStudentFolder)
        {
            string parent = Path.GetDirectoryName(zipPath); if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
            if (File.Exists(zipPath)) File.Delete(zipPath);
            string rootFolder = Path.GetFileNameWithoutExtension(zipPath); int prefixLen = taskDir.TrimEnd('\\', '/').Length + 1;
            using (ZipArchive zip = ZipFile.Open(zipPath, ZipArchiveMode.Create, Encoding.UTF8))
                foreach (string f in Directory.GetFiles(taskDir, "*", SearchOption.AllDirectories))
                {
                    string fileName = Path.GetFileName(f);
                    if (IsJunk(fileName)) continue;
                    string rel = f.Substring(prefixLen).Replace('\\', '/');
                    if (rel.StartsWith("_待确认/", StringComparison.OrdinalIgnoreCase) || string.Equals(rel, "_待确认", StringComparison.OrdinalIgnoreCase)) continue;
                    string entryPath = rootFolder + "/" + rel;
                    if (groupByStudentFolder && roster != null && !rel.Contains("/"))
                    {
                        Student stu = MatchStudent(roster, fileName);
                        if (stu != null)
                        {
                            string stuFolder = Sanitize(string.IsNullOrEmpty(stu.id) ? stu.name : stu.id + "-" + stu.name);
                            entryPath = rootFolder + "/" + stuFolder + "/" + fileName;
                        }
                    }
                    zip.CreateEntryFromFile(f, entryPath, CompressionLevel.Optimal);
                }
        }

        public static int BatchRenameTaskFiles(List<Student> roster, string taskDir, string template, string taskName) { return BatchRenameTaskFiles(roster, taskDir, template, taskName, CLASS_NAME); }
        public static int BatchRenameTaskFiles(List<Student> roster, string taskDir, string template, string taskName, string groupName)
        {
            return BatchRenameTaskFiles(roster, taskDir, template, taskName, groupName, null);
        }
        public static int BatchRenameTaskFiles(List<Student> roster, string taskDir, string template, string taskName, string groupName, List<string> subItems)
        {
            FolderStatus st = ScanFolder(roster, taskDir, subItems);
            List<KeyValuePair<string, string>> moves = new List<KeyValuePair<string, string>>();
            bool multi = subItems != null && subItems.Count > 0;
            foreach (KeyValuePair<string, List<string>> kv in st.FilesByStudent)
            {
                Student stu = roster.Find(delegate(Student s) { return StudentKey(s) == kv.Key; });
                if (stu == null) continue;
                kv.Value.Sort(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> tagCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < kv.Value.Count; i++)
                {
                    string src = kv.Value[i];
                    string fDir = Path.GetDirectoryName(src);
                    string tag = taskName;
                    if (multi)
                    {
                        string hit = MatchSubItem(subItems, Path.GetFileName(src), IsImage(src));
                        if (hit.Length > 0) tag = hit;
                    }
                    string tk = fDir + "|" + tag;
                    int seq = tagCounts.ContainsKey(tk) ? (tagCounts[tk] + 1) : 1;
                    tagCounts[tk] = seq;
                    string dest = Path.Combine(fDir, FormatName(template, stu, tag, Path.GetExtension(src), seq, groupName));
                    if (!string.Equals(src, dest, StringComparison.OrdinalIgnoreCase))
                        moves.Add(new KeyValuePair<string, string>(src, dest));
                }
            }
            if (moves.Count == 0) return 0;
            // Two-pass via temp names inside each file's own folder to preserve per-student subfolders and avoid collisions
            List<KeyValuePair<string, string>> stage = new List<KeyValuePair<string, string>>();
            foreach (KeyValuePair<string, string> mv in moves)
            {
                string fDir = Path.GetDirectoryName(mv.Key);
                string tmp = Path.Combine(fDir, "__ren_tmp_" + Guid.NewGuid().ToString("N") + Path.GetExtension(mv.Key));
                File.Move(mv.Key, tmp);
                stage.Add(new KeyValuePair<string, string>(tmp, mv.Value));
            }
            int renamed = 0;
            foreach (KeyValuePair<string, string> mv in stage)
            {
                string finalDest = mv.Value;
                string fDir = Path.GetDirectoryName(finalDest);
                if (File.Exists(finalDest))
                    finalDest = NextUniqueStemPath(fDir, Path.GetFileNameWithoutExtension(finalDest), Path.GetExtension(finalDest));
                File.Move(mv.Key, finalDest);
                renamed++;
            }
            return renamed;
        }

        public static void CleanEmptyStudentDirs(string taskDir)
        {
            if (string.IsNullOrEmpty(taskDir) || !Directory.Exists(taskDir)) return;
            foreach (string subDir in Directory.GetDirectories(taskDir))
            {
                string dName = Path.GetFileName(subDir);
                if (string.Equals(dName, "_待确认", StringComparison.OrdinalIgnoreCase)) continue;
                try
                {
                    if (Directory.GetFiles(subDir).Length == 0 && Directory.GetDirectories(subDir).Length == 0)
                        Directory.Delete(subDir, false);
                }
                catch { }
            }
        }

        public static int UnpackZipIntoTask(string zipPath, string taskDir, List<Student> roster, string template, string taskName, out string lastSaved) { return UnpackZipIntoTask(zipPath, taskDir, roster, template, taskName, CLASS_NAME, null, out lastSaved); }
        public static int UnpackZipIntoTask(string zipPath, string taskDir, List<Student> roster, string template, string taskName, string groupName, out string lastSaved) { return UnpackZipIntoTask(zipPath, taskDir, roster, template, taskName, groupName, null, out lastSaved); }
        public static int UnpackZipIntoTask(string zipPath, string taskDir, List<Student> roster, string template, string taskName, string groupName, List<string> subItems, out string lastSaved)
        {
            return UnpackZipIntoTask(zipPath, taskDir, roster, template, taskName, groupName, subItems, false, null, out lastSaved);
        }
        public static int UnpackZipIntoTask(string zipPath, string taskDir, List<Student> roster, string template, string taskName, string groupName, List<string> subItems, bool useStudentSubFolders, Student fallbackStudent, out string lastSaved)
        {
            lastSaved = ""; int count = 0; Directory.CreateDirectory(taskDir); string pendingDir = Path.Combine(taskDir, "_待确认");
            using (FileStream fs = File.OpenRead(zipPath))
            using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Read, false, Encoding.GetEncoding(936)))
            {
                foreach (ZipArchiveEntry e in zip.Entries)
                {
                    string norm = (e.FullName ?? "").Replace('\\', '/');
                    if (norm.EndsWith("/") || norm.IndexOf("__MACOSX/", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                    string baseName = Path.GetFileName(norm); if (IsJunk(baseName) || baseName == "00_提交情况清单.txt") continue;
                    Student stu = MatchStudent(roster, baseName);
                    if (stu == null) { string[] parts = norm.Split('/'); for (int i = parts.Length - 2; i >= 0 && stu == null; i--) stu = MatchStudent(roster, parts[i]); }
                    if (stu == null) stu = fallbackStudent;
                    string subTag = (subItems != null && subItems.Count > 0) ? MatchSubItem(subItems, norm, IsImage(baseName)) : "";
                    string dest = stu != null
                        ? NextAvailablePath(StudentSaveDir(taskDir, stu, useStudentSubFolders), template, stu, subTag.Length > 0 ? subTag : taskName, Path.GetExtension(baseName), groupName)
                        : NextUniqueStemPath(pendingDir, "待确认_" + DateTime.Now.ToString("HHmmss") + "_" + Sanitize(Path.GetFileNameWithoutExtension(baseName)), Path.GetExtension(baseName));
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    e.ExtractToFile(dest, true); lastSaved = dest; count++;
                }
            }
            return count;
        }

        public static string MakeThumb(string srcPath, string destPath, int maxPx)
        {
            if (!File.Exists(srcPath) || !IsImage(srcPath)) return "";
            try
            {
                string dir = Path.GetDirectoryName(destPath); if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(srcPath)))
                using (System.Drawing.Image src = System.Drawing.Image.FromStream(ms))
                {
                    double scale = Math.Min((double)maxPx / src.Width, (double)maxPx / src.Height); if (scale > 1.0) scale = 1.0;
                    int w = Math.Max(1, (int)Math.Round(src.Width * scale)); int h = Math.Max(1, (int)Math.Round(src.Height * scale));
                    using (Bitmap bmp = new Bitmap(w, h)) using (Graphics g = Graphics.FromImage(bmp))
                    { g.Clear(Color.White); g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(src, 0, 0, w, h); bmp.Save(destPath, ImageFormat.Jpeg); }
                }
                return destPath;
            }
            catch { return ""; }
        }

        public static Bitmap LoadBitmapUnlocked(string path)
        {
            try { if (!File.Exists(path)) return null; using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(path))) using (System.Drawing.Image img = System.Drawing.Image.FromStream(ms)) return new Bitmap(img); }
            catch { return null; }
        }

        public static Icon CreateAppIcon()
        {
            using (Bitmap bmp = new Bitmap(64, 64)) using (Graphics g = Graphics.FromImage(bmp))
            using (GraphicsPath path = DrawUtil.RoundRect(new RectangleF(2, 2, 60, 60), 15))
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(0, 113, 227))) using (SolidBrush fg = new SolidBrush(Color.White))
            using (Font f = new Font("Microsoft YaHei UI", 24f, System.Drawing.FontStyle.Bold))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.SmoothingMode = SmoothingMode.AntiAlias; g.Clear(Color.Transparent); g.FillPath(bg, path);
                g.DrawString("02", f, fg, new RectangleF(0, 2, 64, 62), sf);
                IntPtr hIcon = bmp.GetHicon();
                try { return (Icon)Icon.FromHandle(hIcon).Clone(); } finally { Native.DestroyIcon(hIcon); }
            }
        }

        public static List<HistoryEntry> LoadHistory(string path) { return LoadJson<List<HistoryEntry>>(path, new List<HistoryEntry>()); }
        public static void AddHistory(string path, HistoryEntry entry)
        {
            List<HistoryEntry> list = LoadHistory(path); list.Insert(0, entry);
            if (list.Count > 100) list.RemoveRange(100, list.Count - 100);
            SaveJson(path, list);
        }

        public static bool IsChatWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return false;
            uint pid; Native.GetWindowThreadProcessId(hwnd, out pid); if (pid == 0) return false;
            try { return ChatProcs.Contains(Process.GetProcessById((int)pid).ProcessName); } catch { return false; }
        }

        public static bool IsChatCachePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            return path.IndexOf("WeChat Files", StringComparison.OrdinalIgnoreCase) >= 0
                || path.IndexOf("xwechat_files", StringComparison.OrdinalIgnoreCase) >= 0
                || path.IndexOf("Tencent Files", StringComparison.OrdinalIgnoreCase) >= 0
                || path.IndexOf("\\Temp\\", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static IntPtr FindOpenChatWindow(IntPtr preferredHwnd)
        {
            if (preferredHwnd != IntPtr.Zero && Native.IsWindow(preferredHwnd) && Native.IsWindowVisible(preferredHwnd) && IsChatWindow(preferredHwnd))
                return preferredHwnd;
            try
            {
                foreach (Process proc in Process.GetProcesses())
                {
                    try
                    {
                        if (!ChatProcs.Contains(proc.ProcessName)) continue;
                        IntPtr h = proc.MainWindowHandle;
                        if (h != IntPtr.Zero && Native.IsWindowVisible(h)) return h;
                    }
                    catch { }
                }
            }
            catch { }
            return IntPtr.Zero;
        }

        public static string ReadActiveChatPeerName(IntPtr hwnd)
        {
            hwnd = FindOpenChatWindow(hwnd);
            if (hwnd == IntPtr.Zero) return "";
            string title = Native.ReadTitle(hwnd).Trim();
            if (title.Length > 0 && title != "微信" && title != "WeChat" && title != "QQ" && title != "TIM") return title;
            try
            {
                AutomationElement root = AutomationElement.FromHandle(hwnd); if (root == null) return "";
                AutomationElementCollection edits = root.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit));
                int maxEdits = Math.Min(edits.Count, 20);
                for (int i = 0; i < maxEdits; i++)
                {
                    try
                    {
                        string ename = (edits[i].Current.Name ?? "").Trim();
                        if (ename.Length == 0 || ename.Length > 40 || ename == "搜索" || ename.Equals("Search", StringComparison.OrdinalIgnoreCase)) continue;
                        return ename;
                    }
                    catch { }
                }
            }
            catch { }
            return "";
        }

        public static Student DetectActiveStudent(List<Student> roster, IntPtr hwnd)
        {
            hwnd = FindOpenChatWindow(hwnd);
            if (hwnd == IntPtr.Zero) return null;
            Student byTitle = MatchStudent(roster, Native.ReadTitle(hwnd)); if (byTitle != null) return byTitle;
            try
            {
                AutomationElement root = AutomationElement.FromHandle(hwnd); if (root == null) return null;
                // Pass 2: WeChat 4.x/3.x chat composer Edit carries active peer name directly
                bool sawComposer = false;
                AutomationElementCollection edits = root.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit));
                int maxEdits = Math.Min(edits.Count, 20);
                for (int i = 0; i < maxEdits; i++)
                {
                    try
                    {
                        string ename = edits[i].Current.Name;
                        if (string.IsNullOrWhiteSpace(ename) || ename.Length > 40 || ename == "搜索" || ename.Equals("Search", StringComparison.OrdinalIgnoreCase)) continue;
                        sawComposer = true;
                        Student found = MatchStudent(roster, ename); if (found != null) return found;
                    }
                    catch { }
                }
                // If we already read the active chat composer name (e.g. group chat or 文件传输助手), don't guess from message text
                if (sawComposer) return null;
                // Pass 3: Fallback scan of top-right header Text nodes
                Rect wr = root.Current.BoundingRectangle; if (wr.IsEmpty || wr.Width <= 0 || wr.Height <= 0) return null;
                double minLeft = wr.Width >= 560 ? wr.Left + wr.Width * 0.20 : wr.Left;
                double maxTop = wr.Top + Math.Max(180, wr.Height * 0.15);
                AutomationElementCollection nodes = root.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text));
                int maxScan = Math.Min(nodes.Count, 400);
                for (int i = 0; i < maxScan; i++)
                {
                    try
                    {
                        Rect r = nodes[i].Current.BoundingRectangle; if (r.IsEmpty || r.Top < wr.Top || r.Top > maxTop || r.Left < minLeft) continue;
                        string name = nodes[i].Current.Name; if (string.IsNullOrWhiteSpace(name) || name.Length > 40) continue;
                        Student found = MatchStudent(roster, name); if (found != null) return found;
                    }
                    catch { }
                }
            }
            catch { }
            return null;
        }

        private static byte[] ReadBytesFromSource(string src, int timeoutMs)
        {
            if (src.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || src.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(src);
                req.Timeout = timeoutMs; req.ReadWriteTimeout = timeoutMs; req.UserAgent = "Pharm02Collector/" + APP_VERSION;
                using (WebResponse resp = req.GetResponse()) using (Stream st = resp.GetResponseStream()) using (MemoryStream ms = new MemoryStream()) { st.CopyTo(ms); return ms.ToArray(); }
            }
            return File.ReadAllBytes(src.StartsWith("file:///", StringComparison.OrdinalIgnoreCase) ? new Uri(src).LocalPath : src);
        }

        private static byte[] ReadBytesFromMirrors(string urlSpec, int timeoutMs, bool bustCache)
        {
            Exception lastErr = new Exception("无可用更新地址");
            foreach (string raw in (urlSpec ?? "").Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string u = raw.Trim();
                if (u.Length == 0) continue;
                try
                {
                    if (bustCache && (u.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || u.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
                        u += (u.Contains("?") ? "&t=" : "?t=") + DateTime.UtcNow.Ticks;
                    byte[] data = ReadBytesFromSource(u, timeoutMs);
                    if (data != null && data.Length > 0) return data;
                }
                catch (Exception ex) { lastErr = ex; }
            }
            throw lastErr;
        }

        public static UpdateResult CheckUpdate(string manifestUrl, string currentVersion, string targetExePath)
        {
            if (string.IsNullOrWhiteSpace(manifestUrl))
                return new UpdateResult { Updated = false, NewVersion = currentVersion, Message = "未配置更新地址（可在「设置与名单」填写）" };
            try
            {
                UpdateManifest mf = Json.Deserialize<UpdateManifest>(Encoding.UTF8.GetString(ReadBytesFromMirrors(manifestUrl, 4500, true)));
                if (mf == null || string.IsNullOrEmpty(mf.version) || string.IsNullOrEmpty(mf.exeUrl))
                    return new UpdateResult { Updated = false, NewVersion = currentVersion, Message = "更新清单缺少 version 或 exeUrl" };
                if (new Version(mf.version) <= new Version(currentVersion))
                    return new UpdateResult { Updated = false, NewVersion = currentVersion, Message = "已是最新版本 v" + currentVersion };
                byte[] exeBytes = ReadBytesFromMirrors(mf.exeUrl, 12000, false);
                if (exeBytes.Length < 1024 || exeBytes[0] != (byte)'M' || exeBytes[1] != (byte)'Z')
                    return new UpdateResult { Updated = false, NewVersion = currentVersion, Message = "下载文件校验失败，已取消更新" };
                string newPath = targetExePath + ".new";
                File.WriteAllBytes(newPath, exeBytes);
                return new UpdateResult { Updated = true, NewVersion = mf.version, NewExePath = newPath, Message = "发现新版本 v" + mf.version + (string.IsNullOrEmpty(mf.notes) ? "" : "：" + mf.notes) };
            }
            catch (Exception ex) { return new UpdateResult { Updated = false, NewVersion = currentVersion, Message = "检查更新失败：" + ex.Message }; }
        }
    }

    // -------- Full-Size macOS-Style Desktop App (v3.3.0, Custom TitleBar + Explicit Responsive Layout) --------
    class MainForm : Form
    {
        private readonly string _appDir, _exePath, _configPath, _rosterPath, _groupsPath, _historyPath, _thumbsDir;
        private List<GroupProfile> _groups;
        private GroupProfile _activeGroup;
        private List<Student> _roster;
        private string _saveRoot, _template, _manifestUrl, _aiApiUrl = "", _aiApiKey = "", _aiModel = "";
        private string _deadline = "", _customZipName = "", _targetEmail = "", _emailSubject = "", _requiredFormat = "", _specialNotes = "", _activeSubItem = "", _activeView = "overview", _rosterFilter = "all";
        private bool _groupByStudentFolder = false, _loadingTaskPlan = false;
        private List<string> _subItems = new List<string>();
        private List<string> _extraAttachments = new List<string>();
        private List<string> _checklistItems = new List<string>();
        private HashSet<string> _checkedItems = new HashSet<string>(StringComparer.Ordinal);
        private readonly Panel _subItemBar;
        private string _selectedStudentId = "", _pendingFilePath = "", _latestImagePath = "", _lastSavedPath = "";
        private readonly HashSet<string> _selectedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private bool _paused = false, _converting = false;
        private int _ignoreClipUntil = 0;

        private readonly Native.WinEventDelegate _winEventDelegate;
        private readonly IntPtr _winEventHook;
        private readonly Icon _appIcon;
        private IntPtr _lastChatHwnd = IntPtr.Zero;

        private readonly Color _bg = Color.FromArgb(245, 245, 247);
        private readonly Color _sideBg = Color.FromArgb(236, 236, 240);
        private readonly Color _text = Color.FromArgb(29, 29, 31);
        private readonly Color _muted = Color.FromArgb(110, 110, 115);
        private readonly Color _blue = Color.FromArgb(0, 113, 227);
        private readonly Color _green = Color.FromArgb(36, 138, 61);

        // Layout containers (explicit SizeChanged layout — zero Anchor=Right drift!)
        private readonly Panel _sidebar, _titleBar, _topBar, _actionStrip, _galBar, _viewHost, _viewOverview, _viewFiles, _viewPending, _viewHistory, _viewSettings;
        private readonly AppleCard _dropOverlay;
        private readonly DropZoneCard _dropZone;
        private readonly Label _dropOverlayLbl;
        private int _lastGalleryW = 0;
        private string _defaultDropText = "";
        private bool _draggingFiles = false;
        private readonly Label _lblWinTitle;
        private readonly AppleButton _btnWinPin, _btnWinMin, _btnWinMax, _btnWinClose;
        private readonly AppleCard _heroCard, _planCard, _ovFormatBanner, _galFormatBanner, _selBanner, _setCard1, _setCard2, _setCard3;

        // TopBar controls
        private readonly Label _lblTaskTag, _lblTopHint;
        private readonly AppleInput _inTask, _inSummary;
        private readonly AppleButton _btnNotice, _btnZip;

        // Sidebar
        private readonly BrandLogo _brandLogo;
        private readonly AppleButton _btnGroupSwitch;
        private readonly NavButton _navOverview, _navFiles, _navPending, _navHistory, _navSettings;
        private readonly AppleButton _btnListenPill;

        // Overview controls
        private readonly AppleThumb _heroThumb;
        private readonly Label _lblCount, _lblFeedback;
        private readonly AppleProgress _progress;
        private readonly AppleButton _btnUndo, _btnOpenDir, _btnPendingQuick;
        private bool _hasUndo, _hasPendingQuick, _selHasFiles;
        private readonly Label _planSummaryLbl;
        private readonly AppleButton _btnPlanOpen;
        private readonly Label _ovFormatLbl;
        private readonly ComboBox _ovFormatCmb;
        private readonly AppleButton _ovFormatBtn;
        private readonly AppleButton _btnImpDir, _btnRemind, _btnCsv, _btnClearAllOv;
        private readonly AppleButton _fltMissing, _fltDone, _fltAll;
        private readonly Label _lblSel;
        private readonly AppleButton _btnSelAlias, _btnSelPick, _btnSelOpen, _btnSelDel, _btnSelCancel;
        private readonly FlowLayoutPanel _rosterGrid;

        // Gallery controls
        private readonly AppleButton _btnSelectAll, _btnDelSelected, _btnGalClear;
        private readonly Label _lblSearchTag, _galFormatLbl, _galleryEmpty;
        private readonly AppleInput _inFileSearch;
        private readonly ComboBox _galFormatCmb;
        private readonly AppleButton _galFormatBtn;
        private readonly FlowLayoutPanel _galleryFlow;
        private List<string> _visibleGalleryFiles = new List<string>();

        // Pending / History / Settings controls
        private readonly FlowLayoutPanel _historyFlow, _pendingStudentsFlow;
        private readonly AppleCard _pendingLeft;
        private readonly AppleThumb _pendingThumb;
        private readonly AppleButton _btnPendingOpen, _btnPendingDel, _btnPendingClear;
        private readonly ComboBox _cmbPendingSub;
        private readonly Label _pendingTitle, _pendingEmpty;
        private readonly Panel _pendingSplit;
        private readonly List<AppleButton> _setPresetBtns = new List<AppleButton>();
        private readonly AppleInput _setTpl, _setRoot, _setUrl;
        private readonly AppleButton _btnBrowseRoot, _btnCheckUpd, _btnSaveAll;
        private readonly TextBox _setRoster;
        private readonly List<System.Drawing.Image> _disposableGalleryImgs = new List<System.Drawing.Image>();
        private readonly List<System.Drawing.Image> _disposableHistoryImgs = new List<System.Drawing.Image>();

        public MainForm()
        {
            _exePath = Application.ExecutablePath;
            _appDir = Path.GetDirectoryName(_exePath);
            _configPath = Path.Combine(_appDir, "config.json");
            _rosterPath = Path.Combine(_appDir, "roster.json");
            _groupsPath = Path.Combine(_appDir, "groups.json");
            _historyPath = Path.Combine(_appDir, "history.json");
            _thumbsDir = Path.Combine(_appDir, "thumbs");

            AppConfig cfg = Core.LoadJson<AppConfig>(_configPath, new AppConfig());
            string defaultTpl = string.IsNullOrWhiteSpace(cfg.template) ? "{学号}-{姓名}-{任务名}" : cfg.template;
            _groups = Core.LoadGroups(_groupsPath, _rosterPath, defaultTpl);
            _activeGroup = _groups.Find(delegate(GroupProfile g) { return g.name == cfg.activeGroup; }) ?? _groups[0];
            _roster = _activeGroup.roster;
            _template = string.IsNullOrWhiteSpace(_activeGroup.template) ? defaultTpl : _activeGroup.template;
            _manifestUrl = cfg.updateManifestUrl ?? "";
            _aiApiUrl = string.IsNullOrWhiteSpace(cfg.aiApiUrl) ? Core.DEFAULT_AI_URL : cfg.aiApiUrl;
            _aiModel = string.IsNullOrWhiteSpace(cfg.aiModel) ? Core.DEFAULT_AI_MODEL : cfg.aiModel;
            _aiApiKey = !string.IsNullOrWhiteSpace(cfg.aiApiKey) ? cfg.aiApiKey : (Environment.GetEnvironmentVariable("DASHSCOPE_API_KEY") ?? "");
            _saveRoot = string.IsNullOrWhiteSpace(cfg.saveRoot) ? Path.Combine(_appDir, "收集箱") : cfg.saveRoot;
            try { Directory.CreateDirectory(_saveRoot); }
            catch { _saveRoot = Path.Combine(_appDir, "收集箱"); Directory.CreateDirectory(_saveRoot); }

            _appIcon = Core.CreateAppIcon();
            Icon = _appIcon;
            Text = "药学 02 班收图助手";
            ClientSize = new System.Drawing.Size(1120, 720);
            MinimumSize = new System.Drawing.Size(1040, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = _bg;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            AllowDrop = true;
            DoubleBuffered = true;
            KeyPreview = true;

            // ---- Integrated Custom Title Bar (keeps Sizable + Aero Snap + Win11 rounded corners) ----
            _titleBar = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = _bg };
            _titleBar.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(228, 228, 232) });
            _lblWinTitle = new Label { Text = "沛沛专属 · " + _activeGroup.name, Font = new Font("Microsoft YaHei UI", 9.5f, System.Drawing.FontStyle.Bold), ForeColor = _muted, BackColor = _bg, AutoSize = true, Location = new System.Drawing.Point(16, 10) };
            Action<MouseEventArgs> titleMouseDown = delegate(MouseEventArgs me)
            {
                if (me.Button != MouseButtons.Left) return;
                if (me.Clicks == 2) { ToggleMaximize(); return; }
                Native.ReleaseCapture();
                Native.SendMessage(Handle, Native.WM_NCLBUTTONDOWN, (IntPtr)Native.HTCAPTION, IntPtr.Zero);
            };
            _titleBar.MouseDown += delegate(object s, MouseEventArgs me) { titleMouseDown(me); };
            _lblWinTitle.MouseDown += delegate(object s, MouseEventArgs me) { titleMouseDown(me); };

            _btnWinPin = new AppleButton { Text = "置顶", Pill = true, Subtle = true, Size = new System.Drawing.Size(74, 26), Font = new Font("Microsoft YaHei UI", 8.5f, System.Drawing.FontStyle.Bold) };
            _btnWinPin.Click += delegate
            {
                TopMost = !TopMost;
                _btnWinPin.Primary = TopMost;
                _btnWinPin.Subtle = !TopMost;
                _btnWinPin.Text = TopMost ? "已置顶" : "置顶";
                _btnWinPin.Invalidate();
                _lblFeedback.Text = TopMost ? "已开启窗口置顶" : "已取消窗口置顶";
            };
            _btnWinMin = new AppleButton { Text = "—", CornerRadius = 0, Subtle = true, Size = new System.Drawing.Size(46, 37), Font = new Font("Microsoft YaHei UI", 10f) };
            _btnWinMin.Click += delegate { WindowState = FormWindowState.Minimized; };
            _btnWinMax = new AppleButton { Text = "□", CornerRadius = 0, Subtle = true, Size = new System.Drawing.Size(46, 37), Font = new Font("Microsoft YaHei UI", 10f) };
            _btnWinMax.Click += delegate { ToggleMaximize(); };
            _btnWinClose = new AppleButton { Text = "✕", CornerRadius = 0, Subtle = true, CloseStyle = true, Size = new System.Drawing.Size(46, 37), Font = new Font("Microsoft YaHei UI", 10f) };
            _btnWinClose.Click += delegate { Close(); };
            _titleBar.Controls.Add(_lblWinTitle); _titleBar.Controls.Add(_btnWinPin);
            _titleBar.Controls.Add(_btnWinMin); _titleBar.Controls.Add(_btnWinMax); _titleBar.Controls.Add(_btnWinClose);
            _titleBar.SizeChanged += delegate { LayoutTitleBar(); };
            Resize += delegate { _btnWinMax.Text = WindowState == FormWindowState.Maximized ? "❐" : "□"; if (WindowState != FormWindowState.Minimized) LayoutAll(); };

            // ---- Left macOS Sidebar ----
            _sidebar = new Panel { Dock = DockStyle.Left, Width = 226, BackColor = _sideBg };
            _sidebar.Controls.Add(new Panel { Dock = DockStyle.Right, Width = 1, BackColor = Color.FromArgb(218, 218, 224) });
            _brandLogo = new BrandLogo { LabelText = Core.GroupBadgeText(_activeGroup.name), Location = new System.Drawing.Point(18, 19), Size = new System.Drawing.Size(42, 42) };
            _sidebar.Controls.Add(_brandLogo);
            _btnGroupSwitch = new AppleButton { Text = _activeGroup.name + " ▾", Subtle = true, CornerRadius = 7, Location = new System.Drawing.Point(66, 46), Size = new System.Drawing.Size(142, 26), Font = new Font("Microsoft YaHei UI", 9f) };
            _btnGroupSwitch.Click += delegate { ShowGroupMenu(); };
            _sidebar.Controls.Add(_btnGroupSwitch);
            _sidebar.Controls.Add(new Label { Text = "沛沛专属", Font = new Font("Microsoft YaHei UI", 16.5f, System.Drawing.FontStyle.Bold), ForeColor = _text, BackColor = Color.Transparent, Location = new System.Drawing.Point(68, 15), AutoSize = true });

            _navOverview = new NavButton { Text = "总览与核对", Active = true, Location = new System.Drawing.Point(14, 86), Width = 197 };
            _navFiles    = new NavButton { Text = "已收文件", Location = new System.Drawing.Point(14, 132), Width = 197 };
            _navPending  = new NavButton { Text = "待确认", Location = new System.Drawing.Point(14, 178), Width = 197 };
            _navHistory  = new NavButton { Text = "导出历史", Location = new System.Drawing.Point(14, 224), Width = 197 };
            _navSettings = new NavButton { Text = "设置与名单", Location = new System.Drawing.Point(14, 270), Width = 197 };
            _navOverview.Click += delegate { SwitchView("overview"); };
            _navFiles.Click    += delegate { SwitchView("files"); };
            _navPending.Click  += delegate { SwitchView("pending"); };
            _navHistory.Click  += delegate { SwitchView("history"); };
            _navSettings.Click += delegate { SwitchView("settings"); };
            _sidebar.Controls.Add(_navOverview); _sidebar.Controls.Add(_navFiles); _sidebar.Controls.Add(_navPending);
            _sidebar.Controls.Add(_navHistory); _sidebar.Controls.Add(_navSettings);

            Panel sideBottom = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = _sideBg };
            _btnListenPill = new AppleButton { Text = "● 微信复制自动收图", Pill = true, Location = new System.Drawing.Point(16, 10), Size = new System.Drawing.Size(194, 34), Font = new Font("Microsoft YaHei UI", 8.8f) };
            _btnListenPill.Click += delegate
            {
                _paused = !_paused;
                _btnListenPill.Text = _paused ? "○ 已暂停自动收图" : "● 微信复制自动收图";
                _lblFeedback.Text = _paused ? "已暂停自动收图" : "在微信/QQ 复制图片会自动归档";
            };
            sideBottom.Controls.Add(_btnListenPill);
            _sidebar.Controls.Add(sideBottom);

            // ---- Right Workspace ----
            Panel workspace = new Panel { Dock = DockStyle.Fill, BackColor = _bg };

            // Top Global Toolbar (Natural 1 -> 2 -> 3 flow)
            _topBar = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = _bg };
            _topBar.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(228, 228, 232) });
            _btnNotice = new AppleButton { Text = "1. 识别通知", Primary = true, CornerRadius = 10, Size = new System.Drawing.Size(114, 36), Font = new Font("Microsoft YaHei UI", 9.5f, System.Drawing.FontStyle.Bold) };
            _btnNotice.Click += delegate { ShowNoticeDialog(); };
            _lblTaskTag = new Label { Text = "任务", ForeColor = _muted, AutoSize = true };
            _inTask = new AppleInput { Value = "心理测评", Height = 34 };
            _inTask.ValueChanged += delegate { if (_loadingTaskPlan) return; _selectedFiles.Clear(); _selectedStudentId = ""; LoadTaskPlan(); RebuildSubItemBar(); RefreshAll(""); };
            _lblTopHint = new Label { Text = "先点左侧识别老师要求，也可直接拖入文件", ForeColor = _muted, Font = new Font("Microsoft YaHei UI", 8.8f), AutoEllipsis = true, Height = 22 };
            _inSummary = new AppleInput { Height = 34, Visible = false };
            _btnZip = new AppleButton { Text = "打包 ZIP", Green = true, Pill = true, Size = new System.Drawing.Size(124, 38), Font = new Font("Microsoft YaHei UI", 10f, System.Drawing.FontStyle.Bold) };
            _btnZip.Click += delegate { ExportZip(); };
            _topBar.Controls.Add(_btnNotice); _topBar.Controls.Add(_lblTaskTag); _topBar.Controls.Add(_inTask); _topBar.Controls.Add(_lblTopHint); _topBar.Controls.Add(_btnZip);
            _topBar.SizeChanged += delegate { LayoutTopBar(); };

            _viewHost = new Panel { Dock = DockStyle.Fill, BackColor = _bg, Padding = new Padding(22, 16, 22, 16) };

            // --- View 1: Overview ---
            _viewOverview = new Panel { Dock = DockStyle.Fill, BackColor = _bg };
            _heroCard = new AppleCard { Dock = DockStyle.Top, Height = 158, CornerRadius = 16 };
            _heroThumb = new AppleThumb { Size = new System.Drawing.Size(179, 130), CornerRadius = 12 };
            _heroThumb.Click += delegate { ShowZoomPreview(!string.IsNullOrEmpty(_latestImagePath) && File.Exists(_latestImagePath) ? _latestImagePath : _lastSavedPath); };
            _lblCount = new Label { Text = "已收 0 / " + _roster.Count, Font = new Font("Microsoft YaHei UI", 18.5f, System.Drawing.FontStyle.Bold), ForeColor = _text, BackColor = Color.White, Height = 38 };
            _progress = new AppleProgress { Height = 8 };
            _lblFeedback = new Label { Text = "拖入文件 / ZIP，或复制图片自动存名", ForeColor = _muted, BackColor = Color.White, Height = 30, AutoEllipsis = true };
            _btnPendingQuick = new AppleButton { Text = "处理待确认", Amber = true, CornerRadius = 8, Size = new System.Drawing.Size(112, 30), Visible = false };
            _btnPendingQuick.Click += delegate { SwitchView("pending"); };
            _btnUndo = new AppleButton { Text = "撤回", CornerRadius = 8, Size = new System.Drawing.Size(60, 30), Visible = false };
            _btnUndo.Click += delegate { UndoLastSaved(); };
            _btnOpenDir = new AppleButton { Text = "打开目录", CornerRadius = 8, Size = new System.Drawing.Size(88, 30) };
            _btnOpenDir.Click += delegate { Process.Start("explorer.exe", "\"" + GetTaskDir(true) + "\""); };
            _heroCard.Controls.Add(_btnPendingQuick); _heroCard.Controls.Add(_btnUndo); _heroCard.Controls.Add(_btnOpenDir); _heroCard.Controls.Add(_heroThumb);
            _heroCard.Controls.Add(_lblCount); _heroCard.Controls.Add(_progress); _heroCard.Controls.Add(_lblFeedback);
            _heroCard.SizeChanged += delegate { LayoutHeroCard(); };

            _planCard = new AppleCard { Dock = DockStyle.Top, Height = 44, CornerRadius = 12, FillColor = Color.FromArgb(240, 246, 255), BorderColor = Color.FromArgb(196, 220, 255), Visible = false };
            _planSummaryLbl = new Label { ForeColor = Color.FromArgb(0, 73, 153), BackColor = Color.FromArgb(240, 246, 255), Font = new Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold), Height = 22, AutoEllipsis = true };
            _btnPlanOpen = new AppleButton { Text = "查看要求与待办", CornerRadius = 8, Size = new System.Drawing.Size(126, 28), Font = new Font("Microsoft YaHei UI", 8.5f, System.Drawing.FontStyle.Bold) };
            _btnPlanOpen.Click += delegate { ShowChecklistDialog(); };
            _planCard.Controls.Add(_planSummaryLbl); _planCard.Controls.Add(_btnPlanOpen);
            _planCard.SizeChanged += delegate { LayoutPlanCard(); };

            _ovFormatBanner = BuildFormatBanner(out _ovFormatLbl, out _ovFormatCmb, out _ovFormatBtn);

            _actionStrip = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = _bg };
            _btnImpDir = new AppleButton { Text = "导入文件夹", CornerRadius = 9, Size = new System.Drawing.Size(96, 32) };
            _btnImpDir.Click += delegate { PickFolderAndImport(); };
            _btnRemind = new AppleButton { Text = "复制催交", CornerRadius = 9, Size = new System.Drawing.Size(86, 32) };
            _btnRemind.Click += delegate { ShowMissingDialog(); };
            _btnCsv = new AppleButton { Text = "导出核对表", CornerRadius = 9, Size = new System.Drawing.Size(98, 32) };
            _btnCsv.Click += delegate { ExportCsvAction(); };
            _btnClearAllOv = new AppleButton { Text = "清空本次", Danger = true, CornerRadius = 9, Size = new System.Drawing.Size(84, 32) };
            _btnClearAllOv.Click += delegate { ClearAllTaskFiles(); };

            _fltMissing = new AppleButton { Text = "未交", Pill = true, Size = new System.Drawing.Size(88, 30) };
            _fltDone    = new AppleButton { Text = "已交", Pill = true, Size = new System.Drawing.Size(88, 30) };
            _fltAll     = new AppleButton { Text = "全部", Selected = true, Pill = true, Size = new System.Drawing.Size(88, 30) };
            _fltMissing.Click += delegate { _rosterFilter = "missing"; RefreshAll(""); };
            _fltDone.Click    += delegate { _rosterFilter = "done"; RefreshAll(""); };
            _fltAll.Click     += delegate { _rosterFilter = "all"; RefreshAll(""); };
            _actionStrip.Controls.Add(_btnImpDir); _actionStrip.Controls.Add(_btnRemind);
            _actionStrip.Controls.Add(_btnCsv); _actionStrip.Controls.Add(_btnClearAllOv);
            _actionStrip.Controls.Add(_fltMissing); _actionStrip.Controls.Add(_fltDone); _actionStrip.Controls.Add(_fltAll);
            _actionStrip.SizeChanged += delegate { LayoutActionStrip(); };

            _selBanner = new AppleCard { Dock = DockStyle.Top, Height = 52, CornerRadius = 12, FillColor = Color.FromArgb(232, 242, 255), BorderColor = Color.FromArgb(186, 216, 255), Visible = false };
            _lblSel = new Label { ForeColor = Color.FromArgb(0, 73, 153), BackColor = Color.FromArgb(232, 242, 255), Font = new Font("Microsoft YaHei UI", 9.5f, System.Drawing.FontStyle.Bold), Height = 22, AutoEllipsis = true };
            _btnSelAlias = new AppleButton { Text = "备注昵称", CornerRadius = 8, Size = new System.Drawing.Size(88, 30) };
            _btnSelAlias.Click += delegate { ShowAliasDialog(); };
            _btnSelPick = new AppleButton { Text = "选文件给他", Primary = true, CornerRadius = 8, Size = new System.Drawing.Size(104, 30) };
            _btnSelPick.Click += delegate { PickFileForSelectedStudent(); };
            _btnSelOpen = new AppleButton { Text = "打开文件", CornerRadius = 8, Size = new System.Drawing.Size(96, 30), Visible = false };
            _btnSelOpen.Click += delegate { OpenSelectedStudentFile(); };
            _btnSelDel = new AppleButton { Text = "删除他的", Danger = true, CornerRadius = 8, Size = new System.Drawing.Size(92, 30), Visible = false };
            _btnSelDel.Click += delegate { DeleteSelectedStudentFiles(); };
            _btnSelCancel = new AppleButton { Text = "取消", CornerRadius = 8, Size = new System.Drawing.Size(58, 30) };
            _btnSelCancel.Click += delegate { _selectedStudentId = ""; RefreshAll(""); };
            _selBanner.Controls.Add(_lblSel); _selBanner.Controls.Add(_btnSelAlias); _selBanner.Controls.Add(_btnSelPick); _selBanner.Controls.Add(_btnSelOpen); _selBanner.Controls.Add(_btnSelDel); _selBanner.Controls.Add(_btnSelCancel);
            _selBanner.SizeChanged += delegate { LayoutSelBanner(); };

            _dropZone = new DropZoneCard { Dock = DockStyle.Top, Height = 136 };
            _dropZone.Click += delegate { PickFilesAndImport(); };

            _subItemBar = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = _bg, Visible = false };

            _rosterGrid = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = _bg, Padding = new Padding(0, 8, 0, 10) };

            _viewOverview.Controls.Add(_rosterGrid);
            _viewOverview.Controls.Add(_selBanner);
            _viewOverview.Controls.Add(_actionStrip);
            _viewOverview.Controls.Add(_subItemBar);
            _viewOverview.Controls.Add(_dropZone);
            _viewOverview.Controls.Add(_ovFormatBanner);
            _viewOverview.Controls.Add(_planCard);
            _viewOverview.Controls.Add(_heroCard);

            // --- View 2: Gallery ---
            _viewFiles = new Panel { Dock = DockStyle.Fill, BackColor = _bg, Visible = false };
            _galBar = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = _bg };
            _btnSelectAll = new AppleButton { Text = "全选", CornerRadius = 9, Size = new System.Drawing.Size(88, 32) };
            _btnSelectAll.Click += delegate { ToggleSelectAllGallery(); };
            _btnDelSelected = new AppleButton { Text = "删除所选 (0)", Danger = true, CornerRadius = 9, Size = new System.Drawing.Size(118, 32), Enabled = false };
            _btnDelSelected.Click += delegate { DeleteSelectedGalleryFiles(); };
            _btnGalClear = new AppleButton { Text = "清空全部", Danger = true, CornerRadius = 9, Size = new System.Drawing.Size(92, 32) };
            _btnGalClear.Click += delegate { ClearAllTaskFiles(); };
            _lblSearchTag = new Label { Text = "搜索", ForeColor = _muted, AutoSize = true };
            _inFileSearch = new AppleInput { Size = new System.Drawing.Size(210, 32) };
            _inFileSearch.ValueChanged += delegate { RefreshAll(""); };
            _galBar.Controls.Add(_btnSelectAll); _galBar.Controls.Add(_btnDelSelected); _galBar.Controls.Add(_btnGalClear);
            _galBar.Controls.Add(_lblSearchTag); _galBar.Controls.Add(_inFileSearch);
            _galBar.SizeChanged += delegate { LayoutGalBar(); };

            _galFormatBanner = BuildFormatBanner(out _galFormatLbl, out _galFormatCmb, out _galFormatBtn);
            _galleryEmpty = new Label { Text = "暂无文件，拖入即可导入", ForeColor = _muted, Font = new Font("Microsoft YaHei UI", 11f), Dock = DockStyle.Top, Height = 64, TextAlign = ContentAlignment.MiddleCenter };
            _galleryFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = _bg, Padding = new Padding(0, 8, 0, 12) };
            _viewFiles.Controls.Add(_galleryFlow); _viewFiles.Controls.Add(_galleryEmpty);
            _viewFiles.Controls.Add(_galFormatBanner); _viewFiles.Controls.Add(_galBar);

            // --- View 3: Pending Split Triage ---
            _viewPending = new Panel { Dock = DockStyle.Fill, BackColor = _bg, Visible = false };
            _pendingEmpty = new Label { Text = "全部文件已识别归档", ForeColor = _green, Font = new Font("Microsoft YaHei UI", 12f, System.Drawing.FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            _pendingSplit = new Panel { Dock = DockStyle.Fill, BackColor = _bg, Visible = false };
            _pendingLeft = new AppleCard { Dock = DockStyle.Left, Width = 364, CornerRadius = 16 };
            _pendingThumb = new AppleThumb { Location = new System.Drawing.Point(16, 16), Size = new System.Drawing.Size(330, 348), CornerRadius = 12 };
            _pendingThumb.Click += delegate { ShowZoomPreview(_pendingFilePath); };
            _pendingTitle = new Label { ForeColor = _text, BackColor = Color.White, Font = new Font("Microsoft YaHei UI", 9.5f, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(18, 374), Size = new System.Drawing.Size(328, 42), AutoEllipsis = true };
            _btnPendingOpen = new AppleButton { Text = "打开", Primary = true, CornerRadius = 10, Size = new System.Drawing.Size(96, 36) };
            _btnPendingOpen.Click += delegate { ShowZoomPreview(_pendingFilePath); };
            _btnPendingDel = new AppleButton { Text = "删除", Danger = true, CornerRadius = 10, Size = new System.Drawing.Size(96, 36) };
            _btnPendingDel.Click += delegate { DeletePending(); };
            _btnPendingClear = new AppleButton { Text = "清空待确认", Subtle = true, CornerRadius = 10, Size = new System.Drawing.Size(122, 36) };
            _btnPendingClear.Click += delegate { ClearAllPending(); };
            _pendingLeft.Controls.Add(_pendingThumb); _pendingLeft.Controls.Add(_pendingTitle);
            _pendingLeft.Controls.Add(_btnPendingOpen); _pendingLeft.Controls.Add(_btnPendingDel); _pendingLeft.Controls.Add(_btnPendingClear);
            _pendingLeft.SizeChanged += delegate { LayoutPendingLeft(); };

            Panel pendingRight = new Panel { Dock = DockStyle.Fill, BackColor = _bg, Padding = new Padding(20, 4, 0, 0) };
            Panel pendingHeader = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = _bg };
            AppleButton btnAddMember = new AppleButton { Text = "+ 新建成员归档", Primary = true, CornerRadius = 8, Dock = DockStyle.Right, Width = 148, Font = new Font("Microsoft YaHei UI", 9f) };
            btnAddMember.Click += delegate { ShowAddMemberAndAssignDialog(); };
            Panel pendingSubWrap = new Panel { Dock = DockStyle.Right, Width = 128, BackColor = _bg, Padding = new Padding(0, 5, 8, 0) };
            _cmbPendingSub = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Top, Font = new Font("Microsoft YaHei UI", 8.8f), Visible = false };
            pendingSubWrap.Controls.Add(_cmbPendingSub);
            pendingHeader.Controls.Add(new Label { Text = "点击对应成员归档", Font = new Font("Microsoft YaHei UI", 10.5f, System.Drawing.FontStyle.Bold), ForeColor = _text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft });
            pendingHeader.Controls.Add(pendingSubWrap);
            pendingHeader.Controls.Add(btnAddMember);
            pendingRight.Controls.Add(pendingHeader);
            _pendingStudentsFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = _bg };
            pendingRight.Controls.Add(_pendingStudentsFlow);
            _pendingStudentsFlow.BringToFront();
            _pendingSplit.Controls.Add(pendingRight); _pendingSplit.Controls.Add(_pendingLeft);
            _viewPending.Controls.Add(_pendingSplit); _viewPending.Controls.Add(_pendingEmpty);

            // --- View 4: Export History ---
            _viewHistory = new Panel { Dock = DockStyle.Fill, BackColor = _bg, Visible = false };
            _historyFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = _bg };
            _viewHistory.Controls.Add(_historyFlow);
            _viewHistory.Resize += delegate { if (_activeView == "history") RebuildHistoryView(Core.LoadHistory(_historyPath)); };

            // --- View 5: Inline Settings & Roster ---
            _viewSettings = new Panel { Dock = DockStyle.Fill, BackColor = _bg, AutoScroll = true, Visible = false };
            _setCard1 = new AppleCard { Location = new System.Drawing.Point(0, 0), Size = new System.Drawing.Size(784, 210), CornerRadius = 16 };
            _setCard1.Controls.Add(new Label { Text = "命名与保存", Font = new Font("Microsoft YaHei UI", 11f, System.Drawing.FontStyle.Bold), BackColor = Color.White, Location = new System.Drawing.Point(20, 16), AutoSize = true });
            Student sample = _roster.Find(delegate(Student s) { return s.name == "黄沛玲"; }) ?? (_roster.Count > 0 ? _roster[0] : new Student { index = 1, id = "20264830222", name = "黄沛玲" });
            string[] presets = new string[] { "{学号}-{姓名}-{任务名}", "{班级}-{学号}-{姓名}-{任务名}", "{学号}_{姓名}", "{序号}-{学号}-{姓名}" };
            for (int i = 0; i < presets.Length; i++)
            {
                string tpl = presets[i];
                AppleButton pb = new AppleButton { Text = Path.GetFileNameWithoutExtension(Core.FormatName(tpl, sample, "心理测评", ".png", 1)), CornerRadius = 9, Height = 34, Font = new Font("Microsoft YaHei UI", 8.5f) };
                pb.Click += delegate { _setTpl.Value = tpl; };
                _setPresetBtns.Add(pb); _setCard1.Controls.Add(pb);
            }
            _setTpl = new AppleInput { Value = _template, Height = 34 };
            _setCard1.Controls.Add(_setTpl);
            _setCard1.Controls.Add(new Label { Text = "保存目录", ForeColor = _muted, BackColor = Color.White, Location = new System.Drawing.Point(20, 150), AutoSize = true });
            _setRoot = new AppleInput { Value = _saveRoot, Height = 34 };
            _btnBrowseRoot = new AppleButton { Text = "浏览…", CornerRadius = 9, Size = new System.Drawing.Size(86, 34) };
            _btnBrowseRoot.Click += delegate { using (FolderBrowserDialog fbd = new FolderBrowserDialog { SelectedPath = _setRoot.Value }) if (fbd.ShowDialog(this) == DialogResult.OK) _setRoot.Value = fbd.SelectedPath; };
            _setCard1.Controls.Add(_setRoot); _setCard1.Controls.Add(_btnBrowseRoot);

            _setCard2 = new AppleCard { Location = new System.Drawing.Point(0, 224), Size = new System.Drawing.Size(784, 98), CornerRadius = 16 };
            _setCard2.Controls.Add(new Label { Text = "自动更新（v" + Core.APP_VERSION + "）", Font = new Font("Microsoft YaHei UI", 10.5f, System.Drawing.FontStyle.Bold), BackColor = Color.White, Location = new System.Drawing.Point(20, 16), AutoSize = true });
            _setUrl = new AppleInput { Value = _manifestUrl, Height = 34 };
            _btnCheckUpd = new AppleButton { Text = "立即检查", CornerRadius = 9, Size = new System.Drawing.Size(102, 34) };
            _btnCheckUpd.Click += delegate { UpdateResult upd = Core.CheckUpdate(_setUrl.Value.Trim(), Core.APP_VERSION, _exePath); if (upd.Updated) PromptApplyUpdate(upd); else System.Windows.Forms.MessageBox.Show(this, upd.Message, "检查更新"); };
            _setCard2.Controls.Add(_setUrl); _setCard2.Controls.Add(_btnCheckUpd);

            _setCard3 = new AppleCard { Location = new System.Drawing.Point(0, 336), Size = new System.Drawing.Size(784, 240), CornerRadius = 16 };
            _setCard3.Controls.Add(new Label { Text = "班级名单", Font = new Font("Microsoft YaHei UI", 10.5f, System.Drawing.FontStyle.Bold), BackColor = Color.White, Location = new System.Drawing.Point(20, 14), AutoSize = true });
            _setRoster = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 10f), Height = 136 };
            FillRosterEditorText();
            _btnSaveAll = new AppleButton { Text = "保存全部设置与名单", Primary = true, Pill = true, Size = new System.Drawing.Size(184, 36) };
            _btnSaveAll.Click += delegate { SaveAllSettings(); };
            _setCard3.Controls.Add(_setRoster); _setCard3.Controls.Add(_btnSaveAll);
            _viewSettings.Controls.Add(_setCard1); _viewSettings.Controls.Add(_setCard2); _viewSettings.Controls.Add(_setCard3);
            _viewSettings.SizeChanged += delegate { LayoutSettingsCards(); };

            _dropOverlay = new AppleCard { Dock = DockStyle.Top, Height = 58, CornerRadius = 14, FillColor = Color.FromArgb(238, 245, 255), BorderColor = _blue, BorderWidth = 2f, Visible = false };
            _dropOverlayLbl = new Label { Dock = DockStyle.Fill, Font = new Font("Microsoft YaHei UI", 12f, System.Drawing.FontStyle.Bold), ForeColor = Color.FromArgb(0, 82, 178), BackColor = Color.FromArgb(238, 245, 255), TextAlign = ContentAlignment.MiddleCenter };
            _dropOverlay.Controls.Add(_dropOverlayLbl);

            _viewHost.Controls.Add(_viewOverview); _viewHost.Controls.Add(_viewFiles); _viewHost.Controls.Add(_viewPending);
            _viewHost.Controls.Add(_viewHistory); _viewHost.Controls.Add(_viewSettings);
            _viewHost.Controls.Add(_dropOverlay);
            workspace.Controls.Add(_viewHost); workspace.Controls.Add(_topBar);
            Controls.Add(workspace); Controls.Add(_sidebar); Controls.Add(_titleBar);

            WireDropTarget(this);
            _rosterGrid.SizeChanged += delegate { LayoutRosterPills(_rosterGrid, 4, 168); };
            _pendingStudentsFlow.SizeChanged += delegate { LayoutRosterPills(_pendingStudentsFlow, 2, 156); };
            _galleryFlow.SizeChanged += delegate
            {
                if (_activeView == "files" && Math.Abs(_galleryFlow.ClientSize.Width - _lastGalleryW) >= 28)
                    RebuildGallery(Core.ScanFolder(_roster, GetTaskDir(false)));
            };
            Deactivate += delegate { HideDropOverlay(); };
            KeyDown += OnFormKeyDown;

            _winEventDelegate = OnWinEvent;
            _winEventHook = Native.SetWinEventHook(Native.EVENT_SYSTEM_FOREGROUND, Native.EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, _winEventDelegate, 0, 0, Native.WINEVENT_OUTOFCONTEXT);
            IntPtr fgHwnd = Native.GetForegroundWindow();
            if (Core.IsChatWindow(fgHwnd)) _lastChatHwnd = fgHwnd;

            LayoutAll();
            RefreshAll("");

            if (!string.IsNullOrWhiteSpace(_manifestUrl))
            {
                ThreadPool.QueueUserWorkItem(delegate
                {
                    UpdateResult upd = Core.CheckUpdate(_manifestUrl, Core.APP_VERSION, _exePath);
                    if (upd.Updated && !IsDisposed) BeginInvoke(new Action(delegate { PromptApplyUpdate(upd); }));
                });
            }
        }

        // -------- Full-Window Recursive Drop Target & Dynamic Hint --------
        private void WireDropTarget(Control root)
        {
            if (root is StudentPill || root is TextBox) return;
            root.AllowDrop = true;
            root.DragEnter += OnAnyDragEnter;
            root.DragLeave += OnAnyDragLeave;
            root.DragDrop += OnAnyDragDrop;
            foreach (Control child in root.Controls) WireDropTarget(child);
        }

        private void HideDropOverlay()
        {
            _draggingFiles = false;
            if (_dropOverlay.Visible) _dropOverlay.Visible = false;
            if (_dropZone.DragActive)
            {
                _dropZone.DragActive = false;
                _dropZone.MainText = "拖入文件 / 文件夹 / ZIP 到这里";
                _dropZone.Invalidate();
            }
        }

        private void OnAnyDragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            e.Effect = DragDropEffects.Copy;
            if (!_draggingFiles)
            {
                string hint = "松手导入到「" + (string.IsNullOrWhiteSpace(_inTask.Value) ? "未命名任务" : _inTask.Value.Trim()) + "」（拖到具体同学卡片可直接归属）";
                Student sel = !string.IsNullOrEmpty(_selectedStudentId) ? _roster.Find(delegate(Student s) { return Core.StudentKey(s) == _selectedStudentId; }) : null;
                if (sel != null) hint = "松手归档给「" + sel.name + "」";
                else
                {
                    try
                    {
                        string[] paths = (string[])e.Data.GetData(DataFormats.FileDrop);
                        if (paths != null && paths.Length > 0 && !Directory.Exists(paths[0]) && !paths[0].EndsWith(".zip", StringComparison.OrdinalIgnoreCase) && Core.MatchStudent(_roster, Path.GetFileName(paths[0])) == null)
                        {
                            Student peer = Core.DetectActiveStudent(_roster, _lastChatHwnd);
                            if (peer != null) hint = "松手归档给「" + peer.name + "」（已识别当前聊天窗口）";
                        }
                    }
                    catch { }
                }
                _draggingFiles = true;
                _defaultDropText = hint;
                _dropOverlayLbl.Text = hint;
                _dropZone.DragActive = true;
                _dropZone.MainText = hint;
                _dropZone.Invalidate();
                if (_activeView != "overview")
                {
                    _dropOverlay.Visible = true;
                    _dropOverlay.BringToFront();
                }
            }
        }

        private void OnAnyDragLeave(object sender, EventArgs e)
        {
            if (!RectangleToScreen(ClientRectangle).Contains(Cursor.Position)) HideDropOverlay();
        }

        private void OnAnyDragDrop(object sender, DragEventArgs e)
        {
            HideDropOverlay();
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            string[] paths = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (paths == null) return;
            Student forced = !string.IsNullOrEmpty(_selectedStudentId) ? _roster.Find(delegate(Student s) { return Core.StudentKey(s) == _selectedStudentId; }) : null;
            HandleDroppedPaths(paths, forced, true);
            if (forced != null) { _selectedStudentId = ""; RefreshAll(""); }
        }

        // -------- Explicit Responsive Layout (eliminates WinForms Anchor=Right bugs) --------
        private int TopWidth() { return Math.Max(600, ClientSize.Width - _sidebar.Width); }
        private int HostWidth() { return Math.Max(600, TopWidth() - _viewHost.Padding.Horizontal); }

        private void ToggleMaximize() { WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized; }

        private void LayoutSidebar(int formW)
        {
            int sideW = Math.Max(210, Math.Min(260, (int)(formW * 0.19)));
            if (_sidebar.Width != sideW) _sidebar.Width = sideW;
            _btnGroupSwitch.Width = Math.Max(110, sideW - 76);
            _navOverview.Width = sideW - 28;
            _navFiles.Width = sideW - 28;
            _navPending.Width = sideW - 28;
            _navHistory.Width = sideW - 28;
            _navSettings.Width = sideW - 28;
            _btnListenPill.Width = sideW - 32;
        }

        public void LayoutAll()
        {
            LayoutSidebar(ClientSize.Width);
            PerformLayout();
            int topW = TopWidth();
            int hostW = HostWidth();
            LayoutTitleBar(Math.Max(600, ClientSize.Width));
            LayoutTopBar(topW);
            LayoutHeroCard(hostW);
            LayoutPlanCard(hostW);
            LayoutFormatBanner(_ovFormatBanner, _ovFormatLbl, _ovFormatCmb, _ovFormatBtn, hostW);
            LayoutActionStrip(hostW);
            LayoutSelBanner(hostW);
            LayoutGalBar(hostW);
            LayoutFormatBanner(_galFormatBanner, _galFormatLbl, _galFormatCmb, _galFormatBtn, hostW);
            int plW = Math.Max(364, Math.Min(560, (int)(hostW * 0.42)));
            if (_pendingLeft.Width != plW) _pendingLeft.Width = plW;
            LayoutPendingLeft(plW, Math.Max(360, ClientSize.Height - 38 - 68 - _viewHost.Padding.Vertical));
            LayoutSettingsCards(hostW);
            LayoutRosterPills(_rosterGrid, 4, 168);
            LayoutRosterPills(_pendingStudentsFlow, 2, 156);
        }

        private void LayoutPendingLeft()
        {
            int w = _pendingLeft.Visible && _pendingLeft.ClientSize.Width >= 300 ? _pendingLeft.ClientSize.Width : Math.Max(364, Math.Min(560, (int)(HostWidth() * 0.42)));
            int h = _pendingLeft.Visible && _pendingLeft.ClientSize.Height >= 300 ? _pendingLeft.ClientSize.Height : Math.Max(360, ClientSize.Height - 38 - 68 - _viewHost.Padding.Vertical);
            LayoutPendingLeft(w, h);
        }
        private void LayoutPendingLeft(int w, int h)
        {
            int thumbH = Math.Max(220, h - 134);
            _pendingThumb.Location = new System.Drawing.Point(16, 16);
            _pendingThumb.Size = new System.Drawing.Size(w - 32, thumbH);
            _pendingTitle.Location = new System.Drawing.Point(18, thumbH + 26);
            _pendingTitle.Size = new System.Drawing.Size(w - 36, 42);
            int btnY = h - 52;
            int gap = 8;
            int bw = (w - 32 - gap * 2) / 3;
            _btnPendingOpen.Location = new System.Drawing.Point(16, btnY); _btnPendingOpen.Size = new System.Drawing.Size(bw, 36);
            _btnPendingDel.Location = new System.Drawing.Point(16 + bw + gap, btnY); _btnPendingDel.Size = new System.Drawing.Size(bw, 36);
            _btnPendingClear.Location = new System.Drawing.Point(16 + (bw + gap) * 2, btnY); _btnPendingClear.Size = new System.Drawing.Size(w - 32 - (bw + gap) * 2, 36);
        }

        private void LayoutRosterPills(FlowLayoutPanel flow, int minCols, int targetW)
        {
            if (flow.Controls.Count == 0) return;
            int baseW = flow.Visible && flow.ClientSize.Width >= 360
                ? flow.ClientSize.Width
                : (flow == _rosterGrid ? HostWidth() : Math.Max(360, HostWidth() - _pendingLeft.Width - 20));
            int availW = Math.Max(360, baseW - SystemInformation.VerticalScrollBarWidth - 6);
            int cols = Math.Max(minCols, (availW + 10) / targetW);
            int pillW = Math.Max(136, (availW - (cols - 1) * 10) / cols);
            int pillH = availW >= 1100 ? 50 : 44;
            flow.SuspendLayout();
            foreach (Control c in flow.Controls)
                if (c is StudentPill && (c.Width != pillW || c.Height != pillH)) c.Size = new System.Drawing.Size(pillW, pillH);
            flow.ResumeLayout();
        }

        private void LayoutTitleBar() { LayoutTitleBar(Math.Max(600, _titleBar.ClientSize.Width >= 300 ? _titleBar.ClientSize.Width : ClientSize.Width)); }
        private void LayoutTitleBar(int w)
        {
            if (w < 300) return;
            _btnWinClose.Location = new System.Drawing.Point(w - _btnWinClose.Width, 0);
            _btnWinMax.Location = new System.Drawing.Point(_btnWinClose.Left - _btnWinMax.Width, 0);
            _btnWinMin.Location = new System.Drawing.Point(_btnWinMax.Left - _btnWinMin.Width, 0);
            _btnWinPin.Location = new System.Drawing.Point(_btnWinMin.Left - 8 - _btnWinPin.Width, 5);
        }

        private void LayoutTopBar() { LayoutTopBar(_topBar.ClientSize.Width >= 300 ? _topBar.ClientSize.Width : TopWidth()); }
        private void LayoutTopBar(int w)
        {
            if (w < 300) return;
            int pad = 22;
            _btnZip.Location = new System.Drawing.Point(w - pad - _btnZip.Width, 15);
            _btnNotice.Location = new System.Drawing.Point(pad, 16);
            _lblTaskTag.Location = new System.Drawing.Point(_btnNotice.Right + 14, 24);
            _inTask.Location = new System.Drawing.Point(_lblTaskTag.Right + 8, 17);
            _inTask.Width = Math.Max(160, Math.Min(250, (int)(w * 0.24)));
            int hintLeft = _inTask.Right + 14;
            _lblTopHint.Location = new System.Drawing.Point(hintLeft, 24);
            _lblTopHint.Width = Math.Max(80, _btnZip.Left - 14 - hintLeft);
        }

        private void LayoutPlanCard() { LayoutPlanCard(_planCard.Visible && _planCard.ClientSize.Width >= 260 ? _planCard.ClientSize.Width : HostWidth()); }
        private void LayoutPlanCard(int w)
        {
            if (w < 260) return;
            _btnPlanOpen.Location = new System.Drawing.Point(w - 12 - _btnPlanOpen.Width, 8);
            _planSummaryLbl.Location = new System.Drawing.Point(16, 12);
            _planSummaryLbl.Width = Math.Max(80, _btnPlanOpen.Left - 12 - 16);
        }

        private void LayoutHeroCard() { LayoutHeroCard(_heroCard.Visible && _heroCard.ClientSize.Width >= 300 ? _heroCard.ClientSize.Width : HostWidth()); }
        private void LayoutHeroCard(int w)
        {
            if (w < 300) return;
            int heroH = Math.Max(118, Math.Min(146, (int)(ClientSize.Height * 0.16)));
            if (_heroCard.Height != heroH) _heroCard.Height = heroH;
            int dzH = Math.Max(82, Math.Min(110, (int)(ClientSize.Height * 0.12)));
            if (_dropZone.Height != dzH) _dropZone.Height = dzH;
            int thH = heroH - 22;
            int thW = Math.Max(118, Math.Min(208, (int)(thH * 1.45)));
            _heroThumb.Size = new System.Drawing.Size(thW, thH);
            _heroThumb.Location = new System.Drawing.Point(w - 16 - thW, 11);
            int rightEdge = _heroThumb.Left - 18;
            _lblCount.Location = new System.Drawing.Point(22, 14);
            _lblCount.Width = Math.Max(120, rightEdge - 22);
            _progress.Location = new System.Drawing.Point(24, (int)(heroH * 0.49));
            _progress.Width = Math.Max(120, rightEdge - 24);

            // Pack visible right buttons tightly using desired flags (WinForms .Visible getter is false before Show)
            int btnY = heroH - 42;
            int cursor = rightEdge;
            _btnOpenDir.Location = new System.Drawing.Point(cursor - _btnOpenDir.Width, btnY);
            cursor = _btnOpenDir.Left - 8;
            if (_hasUndo) { _btnUndo.Location = new System.Drawing.Point(cursor - _btnUndo.Width, btnY); cursor = _btnUndo.Left - 8; }
            else _btnUndo.Location = new System.Drawing.Point(_btnOpenDir.Left, btnY);
            if (_hasPendingQuick) { _btnPendingQuick.Location = new System.Drawing.Point(cursor - _btnPendingQuick.Width, btnY); cursor = _btnPendingQuick.Left - 8; }
            else _btnPendingQuick.Location = new System.Drawing.Point(_btnOpenDir.Left, btnY);
            _lblFeedback.Location = new System.Drawing.Point(24, heroH - 38);
            _lblFeedback.Width = Math.Max(80, cursor - 4 - 24);
        }

        private void LayoutFormatBanner(AppleCard banner, Label lbl, ComboBox cmb, AppleButton btn)
        {
            LayoutFormatBanner(banner, lbl, cmb, btn, banner.Visible && banner.ClientSize.Width >= 260 ? banner.ClientSize.Width : HostWidth());
        }
        private void LayoutFormatBanner(AppleCard banner, Label lbl, ComboBox cmb, AppleButton btn, int w)
        {
            if (w < 260) return;
            btn.Location = new System.Drawing.Point(w - 12 - btn.Width, 10);
            cmb.Location = new System.Drawing.Point(btn.Left - 8 - cmb.Width, 12);
            lbl.Location = new System.Drawing.Point(16, 15);
            lbl.Width = Math.Max(80, cmb.Left - 12 - 16);
        }

        private void LayoutActionStrip() { LayoutActionStrip(_actionStrip.Visible && _actionStrip.ClientSize.Width >= 400 ? _actionStrip.ClientSize.Width : HostWidth()); }
        private void LayoutActionStrip(int w)
        {
            if (w < 400) return;
            int x = 0;
            AppleButton[] lefts = new AppleButton[] { _btnImpDir, _btnRemind, _btnCsv, _btnClearAllOv };
            foreach (AppleButton b in lefts) { b.Location = new System.Drawing.Point(x, 9); x += b.Width + 8; }

            _fltAll.Location = new System.Drawing.Point(w - _fltAll.Width, 10);
            _fltDone.Location = new System.Drawing.Point(_fltAll.Left - 6 - _fltDone.Width, 10);
            _fltMissing.Location = new System.Drawing.Point(_fltDone.Left - 6 - _fltMissing.Width, 10);
        }

        private void LayoutSelBanner() { LayoutSelBanner(_selBanner.Visible && _selBanner.ClientSize.Width >= 300 ? _selBanner.ClientSize.Width : HostWidth()); }
        private void LayoutSelBanner(int w)
        {
            if (w < 300) return;
            _btnSelCancel.Location = new System.Drawing.Point(w - 12 - _btnSelCancel.Width, 11);
            int rightCursor = _btnSelCancel.Left - 8;
            if (_selHasFiles) { _btnSelDel.Location = new System.Drawing.Point(rightCursor - _btnSelDel.Width, 11); rightCursor = _btnSelDel.Left - 8; }
            if (_selHasFiles) { _btnSelOpen.Location = new System.Drawing.Point(rightCursor - _btnSelOpen.Width, 11); rightCursor = _btnSelOpen.Left - 8; }
            _btnSelPick.Location = new System.Drawing.Point(rightCursor - _btnSelPick.Width, 11); rightCursor = _btnSelPick.Left - 8;
            _btnSelAlias.Location = new System.Drawing.Point(rightCursor - _btnSelAlias.Width, 11);
            _lblSel.Location = new System.Drawing.Point(16, 15);
            _lblSel.Width = Math.Max(80, _btnSelAlias.Left - 12 - 16);
        }

        private void LayoutGalBar() { LayoutGalBar(_galBar.Visible && _galBar.ClientSize.Width >= 400 ? _galBar.ClientSize.Width : HostWidth()); }
        private void LayoutGalBar(int w)
        {
            if (w < 400) return;
            _btnSelectAll.Location = new System.Drawing.Point(0, 8);
            _btnDelSelected.Location = new System.Drawing.Point(_btnSelectAll.Right + 8, 8);
            _btnGalClear.Location = new System.Drawing.Point(_btnDelSelected.Right + 8, 8);
            _inFileSearch.Location = new System.Drawing.Point(w - _inFileSearch.Width, 8);
            _lblSearchTag.Location = new System.Drawing.Point(_inFileSearch.Left - _lblSearchTag.Width - 8, 15);
        }

        private void LayoutSettingsCards() { LayoutSettingsCards(_viewSettings.Visible && _viewSettings.ClientSize.Width >= 600 ? _viewSettings.ClientSize.Width : HostWidth()); }
        private void LayoutSettingsCards(int hostW)
        {
            int cw = Math.Max(640, hostW - 26);
            _setCard1.Width = cw; _setCard2.Width = cw; _setCard3.Width = cw;

            int gap = 10; int pbW = (cw - 40 - gap * 3) / 4;
            for (int i = 0; i < _setPresetBtns.Count; i++)
            {
                _setPresetBtns[i].Location = new System.Drawing.Point(20 + i * (pbW + gap), 50);
                _setPresetBtns[i].Width = pbW;
            }
            _setTpl.Location = new System.Drawing.Point(20, 96); _setTpl.Width = cw - 40;
            _btnBrowseRoot.Location = new System.Drawing.Point(cw - 20 - _btnBrowseRoot.Width, 142);
            _setRoot.Location = new System.Drawing.Point(92, 142); _setRoot.Width = _btnBrowseRoot.Left - 10 - 92;

            _btnCheckUpd.Location = new System.Drawing.Point(cw - 20 - _btnCheckUpd.Width, 48);
            _setUrl.Location = new System.Drawing.Point(20, 48); _setUrl.Width = _btnCheckUpd.Left - 10 - 20;

            _setRoster.Location = new System.Drawing.Point(20, 44); _setRoster.Width = cw - 40;
            _btnSaveAll.Location = new System.Drawing.Point(cw - 20 - _btnSaveAll.Width, 188);
        }

        // Exposed for --selftest bounds verification across window sizes
        public List<string> VerifyAllLayoutBounds()
        {
            LayoutAll();
            int topW = TopWidth();
            int hostW = HostWidth();
            int setW = Math.Max(640, hostW - 26);
            List<string> issues = new List<string>();
            CheckContainer(issues, "titleBar", _titleBar, Math.Max(600, ClientSize.Width));
            if (_btnWinPin.Right > _btnWinMin.Left)
                issues.Add(string.Format("titleBar overlap: pin.R={0} > min.L={1}", _btnWinPin.Right, _btnWinMin.Left));
            CheckContainer(issues, "topBar", _topBar, topW);
            CheckContainer(issues, "heroCard", _heroCard, hostW);
            CheckContainer(issues, "planCard", _planCard, hostW);
            CheckContainer(issues, "ovFormatBanner", _ovFormatBanner, hostW);
            CheckContainer(issues, "actionStrip", _actionStrip, hostW);
            CheckContainer(issues, "selBanner", _selBanner, hostW);
            CheckContainer(issues, "galBar", _galBar, hostW);
            CheckContainer(issues, "galFormatBanner", _galFormatBanner, hostW);
            CheckContainer(issues, "pendingLeft", _pendingLeft, _pendingLeft.Width);
            CheckContainer(issues, "setCard1", _setCard1, setW);
            CheckContainer(issues, "setCard2", _setCard2, setW);
            CheckContainer(issues, "setCard3", _setCard3, setW);
            if (_heroThumb.Width < 118)
                issues.Add("heroThumb too small: W=" + _heroThumb.Width);
            if (_dropZone.Height < 82)
                issues.Add("dropZone too small: H=" + _dropZone.Height);
            if (_hasPendingQuick && _lblFeedback.Right > _btnPendingQuick.Left)
                issues.Add(string.Format("heroCard overlap: lblFeedback.R={0} > pendingQuick.L={1}", _lblFeedback.Right, _btnPendingQuick.Left));
            if (_hasUndo && _lblFeedback.Right > _btnUndo.Left)
                issues.Add(string.Format("heroCard overlap: lblFeedback.R={0} > undo.L={1}", _lblFeedback.Right, _btnUndo.Left));
            return issues;
        }

        private void CheckContainer(List<string> issues, string name, Control parent, int pw)
        {
            foreach (Control c in parent.Controls)
            {
                if (c.Dock != DockStyle.None) continue;
                if (c.Left < 0 || c.Right > pw + 1 || c.Width < 24)
                    issues.Add(string.Format("{0}.{1}: L={2} R={3} W={4} parentW={5}", name, c.Text ?? c.GetType().Name, c.Left, c.Right, c.Width, pw));
            }
        }

        private AppleCard BuildFormatBanner(out Label lbl, out ComboBox cmb, out AppleButton btn)
        {
            AppleCard banner = new AppleCard { Dock = DockStyle.Top, Height = 50, CornerRadius = 12, FillColor = Color.FromArgb(255, 248, 236), BorderColor = Color.FromArgb(252, 224, 174), Visible = false };
            Label l = new Label { ForeColor = Color.FromArgb(178, 80, 0), BackColor = Color.FromArgb(255, 248, 236), Font = new Font("Microsoft YaHei UI", 9.5f, System.Drawing.FontStyle.Bold), Height = 22, AutoEllipsis = true };
            ComboBox c = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Size = new System.Drawing.Size(92, 26), Font = new Font("Microsoft YaHei UI", 9.5f) };
            AppleButton b = new AppleButton { Text = "一键统一格式", Primary = true, CornerRadius = 8, Size = new System.Drawing.Size(132, 30) };
            b.Click += delegate { RunFormatUnify(c.SelectedItem != null ? c.SelectedItem.ToString() : ""); };
            banner.Controls.Add(l); banner.Controls.Add(c); banner.Controls.Add(b);
            banner.SizeChanged += delegate { LayoutFormatBanner(banner, l, c, b); };
            lbl = l; cmb = c; btn = b;
            return banner;
        }

        private void OnFormKeyDown(object sender, KeyEventArgs e)
        {
            bool inTextBox = ActiveControl is TextBox;
            if (e.KeyCode == Keys.F5) { e.Handled = true; RefreshAll("已刷新"); return; }
            if (inTextBox) return;
            if (e.Control && e.KeyCode == Keys.V) { e.Handled = true; PasteFromClipboard(); return; }
            if (_activeView == "files")
            {
                if (e.Control && e.KeyCode == Keys.A) { e.Handled = true; SelectAllVisibleGallery(true); }
                else if (e.KeyCode == Keys.Delete && _selectedFiles.Count > 0) { e.Handled = true; DeleteSelectedGalleryFiles(); }
            }
        }

        private void SaveConfig()
        {
            Core.SaveJson(_configPath, new AppConfig { updateManifestUrl = _manifestUrl, saveRoot = _saveRoot, template = _template, activeGroup = _activeGroup.name, aiApiUrl = _aiApiUrl, aiApiKey = _aiApiKey, aiModel = _aiModel });
        }

        private void SaveGroups()
        {
            _activeGroup.roster = _roster;
            _activeGroup.template = _template;
            Core.SaveJson(_groupsPath, _groups);
            if (_activeGroup.name == Core.CLASS_NAME) Core.SaveJson(_rosterPath, _roster);
        }

        private void UpdatePresetButtons()
        {
            string[] presets = new string[] { "{学号}-{姓名}-{任务名}", "{班级}-{学号}-{姓名}-{任务名}", "{学号}_{姓名}", "{序号}-{学号}-{姓名}" };
            Student sample = _roster.Find(delegate(Student s) { return s.name == "黄沛玲"; }) ?? (_roster.Count > 0 ? _roster[0] : new Student { index = 1, id = "20264830222", name = "张三" });
            for (int i = 0; i < _setPresetBtns.Count && i < presets.Length; i++)
                _setPresetBtns[i].Text = Path.GetFileNameWithoutExtension(Core.FormatName(presets[i], sample, "心理测评", ".png", 1, _activeGroup.name));
        }

        private void SwitchGroup(GroupProfile g)
        {
            if (g == null) return;
            _activeGroup = g;
            _roster = g.roster;
            _template = string.IsNullOrWhiteSpace(g.template) ? (_roster.Exists(delegate(Student x) { return !string.IsNullOrEmpty(x.id); }) ? "{学号}-{姓名}-{任务名}" : "{姓名}-{任务名}") : g.template;
            _setTpl.Value = _template;
            _brandLogo.LabelText = Core.GroupBadgeText(g.name);
            _btnGroupSwitch.Text = g.name + " ▾";
            _lblWinTitle.Text = "沛沛专属 · " + g.name;
            _customZipName = "";
            _selectedFiles.Clear();
            _selectedStudentId = "";
            _lastSavedPath = "";
            _latestImagePath = "";
            SetThumbImage(_heroThumb, "", false);
            FillRosterEditorText();
            UpdatePresetButtons();
            SaveConfig();
            RefreshAll("已切换到「" + g.name + "」（" + _roster.Count + " 人）");
        }

        private void ShowGroupMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip { Font = Font };
            foreach (GroupProfile g in _groups)
            {
                GroupProfile captured = g;
                ToolStripMenuItem item = new ToolStripMenuItem(g.name + "（" + g.roster.Count + " 人）") { Checked = g == _activeGroup };
                item.Click += delegate { SwitchGroup(captured); };
                menu.Items.Add(item);
            }
            menu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem addItem = new ToolStripMenuItem("+ 新建分组 / 自动提取人名…");
            addItem.Click += delegate { ShowNewGroupDialog(); };
            menu.Items.Add(addItem);
            if (_groups.Count > 1)
            {
                ToolStripMenuItem delItem = new ToolStripMenuItem("删除当前分组「" + _activeGroup.name + "」");
                delItem.Click += delegate
                {
                    if (System.Windows.Forms.MessageBox.Show(this, "确定删除分组「" + _activeGroup.name + "」吗？（已收集的文件保留在硬盘目录中）", "删除分组", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                    _groups.Remove(_activeGroup);
                    Core.SaveJson(_groupsPath, _groups);
                    SwitchGroup(_groups[0]);
                };
                menu.Items.Add(delItem);
            }
            menu.Show(_btnGroupSwitch, new System.Drawing.Point(0, _btnGroupSwitch.Height + 4));
        }

        private void AppendExtractedToEditor(string[] paths, AppleInput inName, TextBox tbPeople, Label lblHint)
        {
            string suggested;
            List<Student> found = Core.ExtractPeopleFromPaths(paths, out suggested);
            if (string.IsNullOrWhiteSpace(inName.Value) && !string.IsNullOrWhiteSpace(suggested)) inName.Value = suggested;
            List<Student> existing = Core.ParseRosterLines(tbPeople.Text);
            HashSet<string> seen = new HashSet<string>();
            foreach (Student s in existing) seen.Add(Core.StudentKey(s));
            int added = 0;
            StringBuilder sb = new StringBuilder(tbPeople.Text.TrimEnd());
            foreach (Student s in found)
            {
                string k = Core.StudentKey(s);
                if (seen.Contains(k)) continue;
                seen.Add(k);
                if (sb.Length > 0) sb.AppendLine();
                sb.Append(string.IsNullOrEmpty(s.id) ? s.name : (s.id + " " + s.name));
                added++;
            }
            tbPeople.Text = sb.ToString();
            lblHint.Text = added > 0 ? string.Format("已自动提取 {0} 人（可继续编辑或再拖入其他文件）", added) : "未从文件名识别出新人名，请手动输入或换文件再试";
        }

        private void ShowNewGroupDialog()
        {
            Form dlg = new Form { Text = "新建分组 / 自动提取人名", ClientSize = new System.Drawing.Size(520, 470), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = _bg, Font = Font, AllowDrop = true };
            dlg.HandleCreated += delegate { Native.BlendTitleBar(dlg.Handle, _bg); };

            dlg.Controls.Add(new Label { Text = "分组名称", ForeColor = _muted, Location = new System.Drawing.Point(20, 22), AutoSize = true });
            AppleInput inName = new AppleInput { Location = new System.Drawing.Point(94, 14), Size = new System.Drawing.Size(406, 34) };
            dlg.Controls.Add(inName);

            AppleButton bFiles = new AppleButton { Text = "从文件 / ZIP 提取人名", CornerRadius = 9, Location = new System.Drawing.Point(20, 62), Size = new System.Drawing.Size(176, 34) };
            AppleButton bDir = new AppleButton { Text = "从文件夹提取", CornerRadius = 9, Location = new System.Drawing.Point(206, 62), Size = new System.Drawing.Size(130, 34) };
            Label lblHint = new Label { Text = "支持直接拖入文件/文件夹/ZIP，或粘贴名单（每行：学号 姓名，或仅姓名）", ForeColor = _muted, Location = new System.Drawing.Point(20, 108), Size = new System.Drawing.Size(480, 22), AutoEllipsis = true };
            TextBox tbPeople = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, Location = new System.Drawing.Point(20, 134), Size = new System.Drawing.Size(480, 266), Font = new Font("Consolas", 10f), AllowDrop = true };

            bFiles.Click += delegate { using (OpenFileDialog ofd = new OpenFileDialog { Multiselect = true, Title = "选择文件或 ZIP 自动提取人名" }) if (ofd.ShowDialog(dlg) == DialogResult.OK) AppendExtractedToEditor(ofd.FileNames, inName, tbPeople, lblHint); };
            bDir.Click += delegate { using (FolderBrowserDialog fbd = new FolderBrowserDialog { Description = "选择文件夹自动提取人名" }) if (fbd.ShowDialog(dlg) == DialogResult.OK) AppendExtractedToEditor(new string[] { fbd.SelectedPath }, inName, tbPeople, lblHint); };

            DragEventHandler onEnter = delegate(object s, DragEventArgs e) { if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy; };
            DragEventHandler onDrop = delegate(object s, DragEventArgs e) { if (e.Data.GetDataPresent(DataFormats.FileDrop)) AppendExtractedToEditor((string[])e.Data.GetData(DataFormats.FileDrop), inName, tbPeople, lblHint); };
            dlg.DragEnter += onEnter; dlg.DragDrop += onDrop; tbPeople.DragEnter += onEnter; tbPeople.DragDrop += onDrop;

            AppleButton bCreate = new AppleButton { Text = "创建并切换", Primary = true, Pill = true, Location = new System.Drawing.Point(356, 414), Size = new System.Drawing.Size(144, 38) };
            bCreate.Click += delegate
            {
                string gName = Core.Sanitize(inName.Value).Trim();
                if (string.IsNullOrEmpty(gName)) { System.Windows.Forms.MessageBox.Show(dlg, "请输入分组名称（如：药学01班、年级办公室、校办公室）。"); return; }
                if (_groups.Exists(delegate(GroupProfile g) { return string.Equals(g.name, gName, StringComparison.OrdinalIgnoreCase); }))
                { System.Windows.Forms.MessageBox.Show(dlg, "已存在同名分组「" + gName + "」。"); return; }
                List<Student> members = Core.ParseRosterLines(tbPeople.Text);
                string tpl = members.Exists(delegate(Student x) { return !string.IsNullOrEmpty(x.id); }) ? "{学号}-{姓名}-{任务名}" : "{姓名}-{任务名}";
                GroupProfile ng = new GroupProfile { name = gName, template = tpl, roster = members };
                _groups.Add(ng);
                Core.SaveJson(_groupsPath, _groups);
                SwitchGroup(ng);
                dlg.Close();
            };

            dlg.Controls.Add(bFiles); dlg.Controls.Add(bDir); dlg.Controls.Add(lblHint); dlg.Controls.Add(tbPeople); dlg.Controls.Add(bCreate);
            dlg.ShowDialog(this);
        }

        private void ShowAddMemberAndAssignDialog()
        {
            if (string.IsNullOrEmpty(_pendingFilePath) || !File.Exists(_pendingFilePath)) return;
            string dummy;
            List<Student> guess = Core.ExtractPeopleFromPaths(new string[] { _pendingFilePath }, out dummy);
            Form dlg = new Form { Text = "新建成员并归档", ClientSize = new System.Drawing.Size(400, 194), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = _bg, Font = Font };
            dlg.HandleCreated += delegate { Native.BlendTitleBar(dlg.Handle, _bg); };
            dlg.Controls.Add(new Label { Text = "姓名", ForeColor = _muted, Location = new System.Drawing.Point(20, 26), AutoSize = true });
            AppleInput inN = new AppleInput { Value = guess.Count > 0 ? guess[0].name : "", Location = new System.Drawing.Point(84, 18), Size = new System.Drawing.Size(294, 34) };
            dlg.Controls.Add(new Label { Text = "学号/工号", ForeColor = _muted, Location = new System.Drawing.Point(20, 72), AutoSize = true });
            AppleInput inId = new AppleInput { Value = guess.Count > 0 ? guess[0].id : "", Location = new System.Drawing.Point(84, 64), Size = new System.Drawing.Size(294, 34) };
            AppleButton bOk = new AppleButton { Text = "添加并归档", Primary = true, Pill = true, Location = new System.Drawing.Point(242, 128), Size = new System.Drawing.Size(136, 38) };
            bOk.Click += delegate
            {
                string nm = inN.Value.Trim();
                if (nm.Length == 0) { System.Windows.Forms.MessageBox.Show(dlg, "请输入成员姓名。"); return; }
                Student stu = new Student { index = _roster.Count + 1, id = inId.Value.Trim(), name = nm };
                string key = Core.StudentKey(stu);
                Student existing = _roster.Find(delegate(Student x) { return Core.StudentKey(x) == key; });
                if (existing == null) { _roster.Add(stu); SaveGroups(); FillRosterEditorText(); existing = stu; }
                AssignPendingTo(existing);
                dlg.Close();
            };
            dlg.Controls.Add(inN); dlg.Controls.Add(inId); dlg.Controls.Add(bOk);
            dlg.ShowDialog(this);
        }

        private void ShowAliasDialog()
        {
            Student stu = _roster.Find(delegate(Student s) { return Core.StudentKey(s) == _selectedStudentId; });
            if (stu == null) return;
            string wechatPeer = Core.ReadActiveChatPeerName(_lastChatHwnd);
            bool showFill = !string.IsNullOrEmpty(wechatPeer) && !string.Equals(wechatPeer, stu.name, StringComparison.Ordinal);

            Form dlg = new Form { Text = "给「" + stu.name + "」备注昵称", ClientSize = new System.Drawing.Size(430, showFill ? 210 : 168), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = _bg, Font = Font };
            dlg.HandleCreated += delegate { Native.BlendTitleBar(dlg.Handle, _bg); };
            dlg.Controls.Add(new Label { Text = "昵称/简称/微信名（多个用、或空格隔开）", ForeColor = _muted, Location = new System.Drawing.Point(20, 18), AutoSize = true });
            AppleInput inAl = new AppleInput { Value = stu.aliases ?? "", Location = new System.Drawing.Point(20, 44), Size = new System.Drawing.Size(390, 34) };
            dlg.Controls.Add(inAl);
            int btnY = 104;
            if (showFill)
            {
                AppleButton bFill = new AppleButton { Text = "填入当前微信名（" + wechatPeer + "）", CornerRadius = 9, Location = new System.Drawing.Point(20, 92), Size = new System.Drawing.Size(390, 34) };
                bFill.Click += delegate
                {
                    string cur = (inAl.Value ?? "").Trim();
                    if (cur.IndexOf(wechatPeer, StringComparison.OrdinalIgnoreCase) < 0)
                        inAl.Value = cur.Length == 0 ? wechatPeer : (cur + "、" + wechatPeer);
                };
                dlg.Controls.Add(bFill);
                btnY = 148;
            }
            AppleButton bSave = new AppleButton { Text = "保存备注", Primary = true, Pill = true, Location = new System.Drawing.Point(274, btnY), Size = new System.Drawing.Size(136, 38) };
            bSave.Click += delegate
            {
                stu.aliases = (inAl.Value ?? "").Trim();
                SaveGroups();
                FillRosterEditorText();
                RefreshAll("已保存备注：" + stu.name);
                dlg.Close();
            };
            dlg.Controls.Add(bSave);
            dlg.ShowDialog(this);
        }

        private void FillRosterEditorText()
        {
            StringBuilder sb = new StringBuilder();
            foreach (Student s in _roster)
            {
                if (string.IsNullOrEmpty(s.id)) sb.AppendLine(string.IsNullOrEmpty(s.aliases) ? s.name : (s.name + "（" + s.aliases + "）"));
                else sb.AppendLine(string.IsNullOrEmpty(s.aliases) ? (s.id + " " + s.name) : (s.id + " " + s.name + " " + s.aliases));
            }
            _setRoster.Text = sb.ToString();
        }

        private void MaybeOfferBatchRename(string oldTpl, string newTpl)
        {
            if (string.Equals(oldTpl, newTpl, StringComparison.Ordinal)) return;
            string dir = GetTaskDir(false);
            FolderStatus st = Core.ScanFolder(_roster, dir);
            int matched = 0; foreach (List<string> l in st.FilesByStudent.Values) matched += l.Count;
            if (matched == 0) return;
            if (System.Windows.Forms.MessageBox.Show(this, "当前任务已有 " + matched + " 个已归属文件，是否按新模板一键重命名？", "批量重命名", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int n = Core.BatchRenameTaskFiles(_roster, dir, newTpl, _inTask.Value, _activeGroup.name, _subItems);
                _selectedFiles.Clear();
                RefreshAll("已按新模板重命名 " + n + " 个文件");
            }
        }

        private void SaveAllSettings()
        {
            List<Student> parsed = Core.ParseRosterLines(_setRoster.Text);
            if (parsed.Count == 0 && _activeGroup.name == Core.CLASS_NAME) { System.Windows.Forms.MessageBox.Show(this, "默认班级名单不能为空，请按「学号 姓名」或「姓名」每行一条填写。"); return; }
            string oldTpl = _template;
            _roster = parsed;
            if (!string.IsNullOrWhiteSpace(_setTpl.Value)) _template = _setTpl.Value.Trim();
            if (!string.IsNullOrWhiteSpace(_setRoot.Value)) { _saveRoot = _setRoot.Value.Trim(); Directory.CreateDirectory(_saveRoot); }
            _manifestUrl = _setUrl.Value.Trim();
            SaveGroups();
            SaveConfig();
            UpdatePresetButtons();
            RefreshAll("已保存全部设置与名单（" + _roster.Count + " 人）");
            MaybeOfferBatchRename(oldTpl, _template);
            SwitchView("overview");
        }

        private void SwitchView(string view)
        {
            _activeView = view;
            _navOverview.Active = view == "overview"; _navOverview.Invalidate();
            _navFiles.Active    = view == "files";    _navFiles.Invalidate();
            _navPending.Active  = view == "pending";  _navPending.Invalidate();
            _navHistory.Active  = view == "history";  _navHistory.Invalidate();
            _navSettings.Active = view == "settings"; _navSettings.Invalidate();
            _viewOverview.Visible = view == "overview"; _viewFiles.Visible = view == "files";
            _viewPending.Visible = view == "pending"; _viewHistory.Visible = view == "history"; _viewSettings.Visible = view == "settings";
            LayoutAll();
            RefreshAll("");
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e); Native.BlendTitleBar(Handle, _bg); Native.AddClipboardFormatListener(Handle);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Native.RemoveClipboardFormatListener(Handle);
            if (_winEventHook != IntPtr.Zero) Native.UnhookWinEvent(_winEventHook);
            DisposeImages(_disposableGalleryImgs); DisposeImages(_disposableHistoryImgs);
            if (_heroThumb.Image != null) _heroThumb.Image.Dispose();
            if (_pendingThumb.Image != null) _pendingThumb.Image.Dispose();
            if (_appIcon != null) _appIcon.Dispose();
            base.OnFormClosing(e);
        }

        private void DisposeImages(List<System.Drawing.Image> list)
        {
            foreach (System.Drawing.Image img in list) { try { img.Dispose(); } catch { } }
            list.Clear();
        }

        private void OnWinEvent(IntPtr hook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint thread, uint time)
        {
            if (hwnd != IntPtr.Zero && hwnd != Handle && Core.IsChatWindow(hwnd)) _lastChatHwnd = hwnd;
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_NCCALCSIZE && m.WParam != IntPtr.Zero)
            {
                Native.NCCALCSIZE_PARAMS ncp = (Native.NCCALCSIZE_PARAMS)Marshal.PtrToStructure(m.LParam, typeof(Native.NCCALCSIZE_PARAMS));
                int fx = Native.GetSystemMetrics(Native.SM_CXSIZEFRAME) + Native.GetSystemMetrics(Native.SM_CXPADDEDBORDER);
                int fy = Native.GetSystemMetrics(Native.SM_CYSIZEFRAME) + Native.GetSystemMetrics(Native.SM_CXPADDEDBORDER);
                ncp.rgrc0.Left += fx;
                ncp.rgrc0.Right -= fx;
                ncp.rgrc0.Bottom -= fy;
                if (WindowState == FormWindowState.Maximized) ncp.rgrc0.Top += fy;
                Marshal.StructureToPtr(ncp, m.LParam, false);
                m.Result = IntPtr.Zero;
                return;
            }
            if (m.Msg == Native.WM_NCHITTEST)
            {
                base.WndProc(ref m);
                if (m.Result == (IntPtr)1 && WindowState == FormWindowState.Normal)
                {
                    System.Drawing.Point pt = PointToClient(Cursor.Position);
                    if (pt.Y <= 6)
                    {
                        if (pt.X <= 8) m.Result = (IntPtr)Native.HTTOPLEFT;
                        else if (pt.X >= ClientSize.Width - 8) m.Result = (IntPtr)Native.HTTOPRIGHT;
                        else m.Result = (IntPtr)Native.HTTOP;
                    }
                }
                return;
            }
            if (m.Msg == Native.WM_CLIPBOARDUPDATE) OnClipboardChanged();
            base.WndProc(ref m);
        }

        private void OnClipboardChanged()
        {
            if (_paused || _roster.Count == 0 || Environment.TickCount < _ignoreClipUntil) return;
            // Only auto-capture when a WeChat/QQ window is focused so Explorer/browser copies are never hijacked
            if (!Core.IsChatWindow(Native.GetForegroundWindow())) return;
            PasteFromClipboard();
        }

        private void PasteFromClipboard()
        {
            if (_roster.Count == 0) return;
            try
            {
                Student forced = !string.IsNullOrEmpty(_selectedStudentId) ? _roster.Find(delegate(Student s) { return Core.StudentKey(s) == _selectedStudentId; }) : null;
                if (System.Windows.Forms.Clipboard.ContainsFileDropList())
                {
                    var files = System.Windows.Forms.Clipboard.GetFileDropList();
                    string[] arr = new string[files.Count]; files.CopyTo(arr, 0);
                    HandleDroppedPaths(arr, forced, true);
                    if (forced != null) { _selectedStudentId = ""; RefreshAll(""); }
                    return;
                }
                if (System.Windows.Forms.Clipboard.ContainsImage())
                {
                    using (System.Drawing.Image img = System.Windows.Forms.Clipboard.GetImage())
                        if (img != null) { SaveClipboardImage(img, forced); if (forced != null) { _selectedStudentId = ""; RefreshAll(""); } }
                }
            }
            catch { }
        }

        private string GetTaskDir(bool createIfMissing)
        {
            string t = Core.Sanitize(_inTask.Value);
            string taskFolder = string.IsNullOrEmpty(t) ? "未命名任务" : t;
            string dir = _activeGroup.name == Core.CLASS_NAME
                ? Path.Combine(_saveRoot, taskFolder)
                : Path.Combine(Path.Combine(_saveRoot, Core.Sanitize(_activeGroup.name)), taskFolder);
            if (createIfMissing) Directory.CreateDirectory(dir);
            return dir;
        }

        private void SetThumbImage(AppleThumb box, string path, bool trackLatest)
        {
            if (box.Image != null) { System.Drawing.Image old = box.Image; box.Image = null; old.Dispose(); }
            if (!string.IsNullOrEmpty(path) && File.Exists(path) && Core.IsImage(path))
            {
                Bitmap bmp = Core.LoadBitmapUnlocked(path);
                if (bmp != null) { box.Image = bmp; box.BadgeText = ""; if (trackLatest) _latestImagePath = path; return; }
            }
            if (trackLatest) _latestImagePath = "";
            string ext = Path.GetExtension(path ?? "").TrimStart('.').ToUpperInvariant();
            box.BadgeText = string.IsNullOrEmpty(ext) ? "预览" : (trackLatest ? ext : ext + "\n点击打开");
        }

        private void ShowZoomPreview(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            if (!Core.IsImage(path))
            {
                try { Process.Start(path); }
                catch (Exception ex) { _lblFeedback.Text = "无法打开文件：" + ex.Message; }
                return;
            }
            Bitmap bmp = Core.LoadBitmapUnlocked(path); if (bmp == null) return;
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            Form dlg = new Form
            {
                Text = Path.GetFileName(path),
                ClientSize = new System.Drawing.Size(Math.Max(960, (int)(wa.Width * 0.82)), Math.Max(680, (int)(wa.Height * 0.82))),
                FormBorderStyle = FormBorderStyle.Sizable,
                MaximizeBox = true,
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(24, 24, 26),
                KeyPreview = true
            };
            PictureBox pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = bmp, Cursor = Cursors.Hand };
            pb.Click += delegate { dlg.Close(); };
            dlg.KeyDown += delegate(object s, KeyEventArgs e) { if (e.KeyCode == Keys.Escape) dlg.Close(); };
            dlg.FormClosed += delegate { bmp.Dispose(); };
            dlg.Controls.Add(pb); dlg.ShowDialog(this);
        }

        private void UpdateFormatBanner(AppleCard banner, Label lbl, ComboBox cmb, AppleButton btn, FormatAnalysis fa, List<string> files)
        {
            string req = Core.NormalizeTargetFormat(_requiredFormat);
            int mismatch = 0;
            if (req.Length > 0 && files != null)
            {
                foreach (string f in files)
                {
                    string ext = Core.NormalizeTargetFormat(Path.GetExtension(f));
                    if (ext != req && !string.Equals(Path.GetExtension(f), req, StringComparison.OrdinalIgnoreCase)) mismatch++;
                }
            }
            bool needReq = req.Length > 0 && mismatch > 0;
            banner.Visible = fa.IsMixed || needReq;
            if (!banner.Visible) return;
            lbl.Text = needReq
                ? ("老师要求统一为 " + req + "（当前有 " + mismatch + " 个文件需转换）")
                : ("格式不统一：" + fa.Summary);
            string prev = cmb.SelectedItem != null ? cmb.SelectedItem.ToString() : "";
            cmb.Items.Clear();
            foreach (string opt in fa.TargetOptions) cmb.Items.Add(opt);
            if (needReq && cmb.Items.IndexOf(req) < 0) cmb.Items.Insert(0, req);
            int targetIdx = needReq ? cmb.Items.IndexOf(req) : cmb.Items.IndexOf(prev);
            cmb.SelectedIndex = targetIdx >= 0 ? targetIdx : Math.Max(0, cmb.Items.IndexOf(fa.RecommendedExt));
            btn.Enabled = !_converting;
            btn.Text = _converting ? "转换中…" : "一键统一格式";
            LayoutFormatBanner(banner, lbl, cmb, btn);
        }

        private string ResolveTaskTagForFile(string fileName, bool isImage)
        {
            if (_subItems.Count == 0) return _inTask.Value;
            if (!string.IsNullOrEmpty(_activeSubItem)) return _activeSubItem;
            string hit = Core.MatchSubItem(_subItems, fileName, isImage);
            return hit.Length > 0 ? hit : _inTask.Value;
        }

        private void RebuildSubItemBar() { RebuildSubItemBar(null); }
        private void RebuildSubItemBar(FolderStatus st)
        {
            _subItemBar.SuspendLayout();
            _subItemBar.Controls.Clear();
            _subItemBar.Visible = _subItems.Count > 0;
            if (_subItems.Count == 0) { _subItemBar.ResumeLayout(); return; }

            AppleButton btnExit = new AppleButton { Text = "退出多材料", Subtle = true, CornerRadius = 7, Dock = DockStyle.Right, Width = 88, Font = new Font("Microsoft YaHei UI", 8.5f) };
            btnExit.Click += delegate { _subItems.Clear(); _activeSubItem = ""; RebuildSubItemBar(); RefreshAll("已退出多材料模式"); };
            _subItemBar.Controls.Add(btnExit);

            FlowLayoutPanel flow = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = _bg, WrapContents = false, Padding = new Padding(0, 5, 0, 0) };
            flow.Controls.Add(new Label { Text = "查看：", ForeColor = _muted, AutoSize = true, Margin = new Padding(2, 6, 4, 0) });

            string allLabel = st != null
                ? string.Format("全部{0}项 (全齐 {1}/{2})", _subItems.Count, st.Submitted.Count, _roster.Count)
                : ("全部" + _subItems.Count + "项");
            AppleButton bAuto = new AppleButton { Text = allLabel, Pill = true, Selected = string.IsNullOrEmpty(_activeSubItem), Size = new System.Drawing.Size(Math.Max(92, allLabel.Length * 11 + 26), 28), Margin = new Padding(0, 0, 6, 0), Font = new Font("Microsoft YaHei UI", 8.5f) };
            bAuto.Click += delegate { _activeSubItem = ""; RefreshAll(""); };
            flow.Controls.Add(bAuto);

            foreach (string item in _subItems)
            {
                string captured = item;
                string label = item;
                if (st != null)
                {
                    int doneCnt = 0;
                    foreach (Student s in _roster)
                    {
                        string k = Core.StudentKey(s);
                        if (st.FilesByStudent.ContainsKey(k) && (!st.MissingSubItemsByStudent.ContainsKey(k) || !st.MissingSubItemsByStudent[k].Contains(item)))
                            doneCnt++;
                    }
                    label = string.Format("{0} ({1}/{2})", item, doneCnt, _roster.Count);
                }
                AppleButton bItem = new AppleButton { Text = label, Pill = true, Selected = _activeSubItem == item, Size = new System.Drawing.Size(Math.Max(88, label.Length * 11 + 26), 28), Margin = new Padding(0, 0, 6, 0), Font = new Font("Microsoft YaHei UI", 8.5f) };
                bItem.Click += delegate { _activeSubItem = captured; RefreshAll(""); };
                flow.Controls.Add(bItem);
            }
            _subItemBar.Controls.Add(flow);
            flow.BringToFront();
            _subItemBar.ResumeLayout();
        }

        private void RefreshAll(string msg)
        {
            FolderStatus st = Core.ScanFolder(_roster, GetTaskDir(false), _subItems);
            List<HistoryEntry> hist = Core.LoadHistory(_historyPath);
            FormatAnalysis fa = Core.AnalyzeFormats(st.Files);
            bool multi = _subItems.Count > 0;
            int notComplete = st.Missing.Count + st.Partial.Count;

            HashSet<string> existingSet = new HashSet<string>(st.Files, StringComparer.OrdinalIgnoreCase);
            _selectedFiles.RemoveWhere(delegate(string p) { return !existingSet.Contains(p); });

            _navFiles.Badge = st.Files.Count > 0 ? st.Files.Count.ToString() : ""; _navFiles.Invalidate();
            _navPending.Badge = st.PendingFiles.Count > 0 ? st.PendingFiles.Count.ToString() : "";
            _navPending.AmberBadge = st.PendingFiles.Count > 0; _navPending.Invalidate();
            _navHistory.Badge = hist.Count > 0 ? hist.Count.ToString() : ""; _navHistory.Invalidate();
            _navOverview.Badge = notComplete > 0 ? notComplete.ToString() : ""; _navOverview.Invalidate();

            if (multi) RebuildSubItemBar(st);
            bool itemView = multi && !string.IsNullOrEmpty(_activeSubItem);
            int itemDoneCnt = 0, itemMissCnt = 0;
            if (itemView)
            {
                foreach (Student s in _roster)
                {
                    string k = Core.StudentKey(s);
                    bool d = st.FilesByStudent.ContainsKey(k) && (!st.MissingSubItemsByStudent.ContainsKey(k) || !st.MissingSubItemsByStudent[k].Contains(_activeSubItem));
                    if (d) itemDoneCnt++; else itemMissCnt++;
                }
                _lblCount.Text = string.Format("「{0}」已交 {1} / {2}  ·  未交 {3} 人", _activeSubItem, itemDoneCnt, _roster.Count, itemMissCnt);
                _lblCount.ForeColor = itemMissCnt == 0 && _roster.Count > 0 ? _green : _text;
                _progress.Value = _roster.Count > 0 ? (int)Math.Round(100.0 * itemDoneCnt / _roster.Count) : 0;
            }
            else if (multi)
            {
                _lblCount.Text = string.Format("文件夹全齐 {0} / {1}  ·  缺项 {2}  ·  未交 {3}", st.Submitted.Count, _roster.Count, st.Partial.Count, st.Missing.Count);
                _lblCount.ForeColor = notComplete == 0 && _roster.Count > 0 ? _green : _text;
                _progress.Value = _roster.Count > 0 ? (int)Math.Round(100.0 * st.Submitted.Count / _roster.Count) : 0;
            }
            else
            {
                _lblCount.Text = string.Format("已收 {0} / {1}  ·  未交 {2} 人", st.Submitted.Count, _roster.Count, st.Missing.Count);
                _lblCount.ForeColor = notComplete == 0 && _roster.Count > 0 ? _green : _text;
                _progress.Value = _roster.Count > 0 ? (int)Math.Round(100.0 * st.Submitted.Count / _roster.Count) : 0;
            }
            if (!string.IsNullOrEmpty(msg)) _lblFeedback.Text = msg;
            _hasUndo = !string.IsNullOrEmpty(_lastSavedPath) && File.Exists(_lastSavedPath);
            _hasPendingQuick = st.PendingFiles.Count > 0;
            _btnUndo.Visible = _hasUndo;
            _btnPendingQuick.Visible = _hasPendingQuick;
            if (_hasPendingQuick) _btnPendingQuick.Text = "待确认 (" + st.PendingFiles.Count + ")";
            LayoutHeroCard();

            UpdateFormatBanner(_ovFormatBanner, _ovFormatLbl, _ovFormatCmb, _ovFormatBtn, fa, st.Files);
            UpdateFormatBanner(_galFormatBanner, _galFormatLbl, _galFormatCmb, _galFormatBtn, fa, st.Files);
            UpdatePlanCardAndHint();

            // Live filter pill counts
            _fltMissing.Text = itemView ? ("未交 " + itemMissCnt) : (multi ? ("未齐 " + notComplete) : ("未交 " + st.Missing.Count));
            _fltDone.Text = itemView ? ("已交 " + itemDoneCnt) : (multi ? ("全齐 " + st.Submitted.Count) : ("已交 " + st.Submitted.Count));
            _fltAll.Text = "全部 " + _roster.Count;
            _fltAll.Selected = _rosterFilter == "all";
            _fltMissing.Selected = _rosterFilter == "missing";
            _fltDone.Selected = _rosterFilter == "done";

            Student selStu = !string.IsNullOrEmpty(_selectedStudentId) ? _roster.Find(delegate(Student s) { return Core.StudentKey(s) == _selectedStudentId; }) : null;
            _selBanner.Visible = selStu != null;
            if (selStu != null)
            {
                string sk = Core.StudentKey(selStu);
                bool hasFiles = st.FilesByStudent.ContainsKey(sk);
                _selHasFiles = hasFiles;
                _btnSelOpen.Text = _groupByStudentFolder ? "打开文件夹" : "打开文件";
                if (multi)
                {
                    List<string> miss = st.MissingSubItemsByStudent.ContainsKey(sk) ? st.MissingSubItemsByStudent[sk] : new List<string>();
                    List<string> marks = new List<string>();
                    int doneCnt = 0;
                    foreach (string sub in _subItems)
                    {
                        bool ok = hasFiles && !miss.Contains(sub);
                        if (ok) doneCnt++;
                        marks.Add((ok ? "✓" : "✗") + sub);
                    }
                    _lblSel.Text = string.Format("{0}（{1}/{2}）：{3}", selStu.name, doneCnt, _subItems.Count, string.Join("  ", marks.ToArray()));
                }
                else
                {
                    _lblSel.Text = string.IsNullOrEmpty(selStu.aliases)
                        ? string.Format("{0} · 粘贴或拖入文件归属给 TA", selStu.name)
                        : string.Format("{0}（昵称：{1}）· 粘贴或拖入归属", selStu.name, selStu.aliases);
                }
                _btnSelOpen.Visible = hasFiles;
                _btnSelDel.Visible = hasFiles;
                LayoutSelBanner();
            }

            if (_activeView == "overview") RebuildRosterGrid(st);
            else if (_activeView == "files") RebuildGallery(st);
            else if (_activeView == "pending") RebuildPendingView(st);
            else if (_activeView == "history") RebuildHistoryView(hist);
        }

        private StudentPill CreateStudentPill(Student stu, bool isDone, int fileCount, bool isSelected, Action<Student> onClick, bool enableDrop)
        {
            StudentPill pill = new StudentPill { Student = stu, IsSubmitted = isDone, FileCount = fileCount, IsSelected = isSelected };
            pill.Click += delegate { onClick(stu); };
            if (enableDrop)
            {
                if (isDone) pill.DoubleClick += delegate { OpenStudentFile(Core.StudentKey(stu)); };
                pill.DragEnter += delegate(object s, DragEventArgs e)
                {
                    if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
                    e.Effect = DragDropEffects.Copy;
                    pill.IsDragHover = true; pill.Invalidate();
                    string msg = "松手直接归属给「" + stu.name + "」";
                    _dropZone.DragActive = true; _dropZone.MainText = msg; _dropZone.Invalidate();
                    _dropOverlayLbl.Text = msg;
                    if (_activeView != "overview") { _dropOverlay.Visible = true; _dropOverlay.BringToFront(); }
                };
                pill.DragLeave += delegate
                {
                    pill.IsDragHover = false; pill.Invalidate();
                    if (!string.IsNullOrEmpty(_defaultDropText))
                    {
                        _dropOverlayLbl.Text = _defaultDropText;
                        if (_draggingFiles) { _dropZone.MainText = _defaultDropText; _dropZone.Invalidate(); }
                    }
                };
                pill.DragDrop += delegate(object s, DragEventArgs e)
                {
                    pill.IsDragHover = false; pill.Invalidate();
                    HideDropOverlay();
                    if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
                    string[] paths = (string[])e.Data.GetData(DataFormats.FileDrop);
                    if (paths != null) HandleDroppedPaths(paths, stu, false);
                };
            }
            return pill;
        }

        // 未交 -> 缺项 -> 全齐 排序，查漏一眼看清
        private void RebuildRosterGrid(FolderStatus st)
        {
            _rosterGrid.SuspendLayout();
            _rosterGrid.Controls.Clear();
            List<Student> ordered = new List<Student>();
            if (_rosterFilter == "missing") { ordered.AddRange(st.Missing); ordered.AddRange(st.Partial); }
            else if (_rosterFilter == "done") ordered.AddRange(st.Submitted);
            else { ordered.AddRange(st.Missing); ordered.AddRange(st.Partial); ordered.AddRange(st.Submitted); }

            bool multi = _subItems.Count > 0;
            bool itemView = multi && !string.IsNullOrEmpty(_activeSubItem);
            if (itemView)
            {
                List<Student> itemDone = new List<Student>(), itemMiss = new List<Student>();
                foreach (Student s in _roster)
                {
                    string k = Core.StudentKey(s);
                    bool d = st.FilesByStudent.ContainsKey(k) && (!st.MissingSubItemsByStudent.ContainsKey(k) || !st.MissingSubItemsByStudent[k].Contains(_activeSubItem));
                    if (d) itemDone.Add(s); else itemMiss.Add(s);
                }
                ordered.Clear();
                if (_rosterFilter == "missing") ordered.AddRange(itemMiss);
                else if (_rosterFilter == "done") ordered.AddRange(itemDone);
                else { ordered.AddRange(itemMiss); ordered.AddRange(itemDone); }
                HashSet<string> doneSet = new HashSet<string>(); foreach (Student ds in itemDone) doneSet.Add(Core.StudentKey(ds));
                foreach (Student s in ordered)
                {
                    string k = Core.StudentKey(s);
                    bool isDone = doneSet.Contains(k);
                    StudentPill pill = CreateStudentPill(s, isDone, st.FilesByStudent.ContainsKey(k) ? st.FilesByStudent[k].Count : 0, k == _selectedStudentId, delegate(Student picked)
                    { string pk = Core.StudentKey(picked); _selectedStudentId = _selectedStudentId == pk ? "" : pk; RefreshAll(""); }, true);
                    _rosterGrid.Controls.Add(pill);
                }
                _rosterGrid.ResumeLayout();
                LayoutRosterPills(_rosterGrid, 4, 168);
                return;
            }
            HashSet<string> fullSet = new HashSet<string>(); foreach (Student fs in st.Submitted) fullSet.Add(Core.StudentKey(fs));
            HashSet<string> partSet = new HashSet<string>(); foreach (Student ps in st.Partial) partSet.Add(Core.StudentKey(ps));

            foreach (Student s in ordered)
            {
                string k = Core.StudentKey(s);
                bool hasAny = st.FilesByStudent.ContainsKey(k);
                bool isFull = fullSet.Contains(k);
                bool isPart = partSet.Contains(k);
                StudentPill pill = CreateStudentPill(s, isFull, hasAny ? st.FilesByStudent[k].Count : 0, k == _selectedStudentId, delegate(Student picked)
                { string pk = Core.StudentKey(picked); _selectedStudentId = _selectedStudentId == pk ? "" : pk; RefreshAll(""); }, true);
                pill.IsPartial = isPart;
                if (multi && (isPart || isFull))
                {
                    int missCnt = st.MissingSubItemsByStudent.ContainsKey(k) ? st.MissingSubItemsByStudent[k].Count : 0;
                    pill.PillBadge = (_subItems.Count - missCnt) + "/" + _subItems.Count;
                }
                _rosterGrid.Controls.Add(pill);
            }
            _rosterGrid.ResumeLayout();
            LayoutRosterPills(_rosterGrid, 4, 168);
        }

        private void UpdateGallerySelectionButtons()
        {
            bool allSel = _visibleGalleryFiles.Count > 0 && _visibleGalleryFiles.TrueForAll(delegate(string p) { return _selectedFiles.Contains(p); });
            _btnSelectAll.Text = allSel ? "取消全选" : "全选";
            _btnDelSelected.Text = "删除所选 (" + _selectedFiles.Count + ")";
            _btnDelSelected.Enabled = _selectedFiles.Count > 0;
        }

        private void SelectAllVisibleGallery(bool selectAll)
        {
            foreach (string p in _visibleGalleryFiles) { if (selectAll) _selectedFiles.Add(p); else _selectedFiles.Remove(p); }
            RefreshAll("");
        }
        private void ToggleSelectAllGallery() { SelectAllVisibleGallery(!(_visibleGalleryFiles.Count > 0 && _visibleGalleryFiles.TrueForAll(delegate(string p) { return _selectedFiles.Contains(p); }))); }

        private void RebuildGallery(FolderStatus st)
        {
            DisposeImages(_disposableGalleryImgs);
            string kw = (_inFileSearch.Value ?? "").Trim();
            string tDir = GetTaskDir(false).TrimEnd('\\', '/');
            _visibleGalleryFiles = new List<string>();
            foreach (string f in st.Files)
            {
                string fParent = (Path.GetDirectoryName(f) ?? "").TrimEnd('\\', '/');
                string fParentName = string.Equals(fParent, tDir, StringComparison.OrdinalIgnoreCase) ? "" : Path.GetFileName(fParent);
                if (kw.Length > 0
                    && Path.GetFileName(f).IndexOf(kw, StringComparison.OrdinalIgnoreCase) < 0
                    && fParentName.IndexOf(kw, StringComparison.OrdinalIgnoreCase) < 0) continue;
                _visibleGalleryFiles.Add(f);
            }
            UpdateGallerySelectionButtons();
            _galleryFlow.SuspendLayout(); _galleryFlow.Controls.Clear();
            _galleryEmpty.Visible = _visibleGalleryFiles.Count == 0;
            int availW = Math.Max(500, (_galleryFlow.Visible && _galleryFlow.ClientSize.Width >= 500 ? _galleryFlow.ClientSize.Width : HostWidth()) - SystemInformation.VerticalScrollBarWidth - 8);
            _lastGalleryW = availW;
            int cols = Math.Max(3, (availW + 14) / 246);
            int cardW = Math.Max(200, Math.Min(290, (availW - (cols - 1) * 14) / cols));
            int thumbW = cardW - 24;
            int thumbH = Math.Max(126, (int)(thumbW * 0.62));
            int cardH = thumbH + 92;
            foreach (string f in _visibleGalleryFiles)
            {
                string filePath = f; bool isSel = _selectedFiles.Contains(filePath);
                AppleCard tile = new AppleCard
                {
                    Size = new System.Drawing.Size(cardW, cardH), CornerRadius = 14, Margin = new Padding(0, 0, 14, 14),
                    BorderColor = isSel ? _blue : Color.FromArgb(228, 228, 232), BorderWidth = isSel ? 2f : 1f,
                    FillColor = isSel ? Color.FromArgb(242, 247, 255) : Color.White, Cursor = Cursors.Hand
                };
                CheckBox chk = new CheckBox { Checked = isSel, Location = new System.Drawing.Point(10, 9), AutoSize = true, BackColor = tile.FillColor, Cursor = Cursors.Hand };
                Label extLbl = new Label { Text = Path.GetExtension(filePath).ToLowerInvariant(), ForeColor = _muted, BackColor = tile.FillColor, Font = new Font("Microsoft YaHei UI", 7.5f, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(cardW - 60, 10), Size = new System.Drawing.Size(48, 16), TextAlign = ContentAlignment.MiddleRight };
                AppleThumb th = new AppleThumb { Location = new System.Drawing.Point(12, 30), Size = new System.Drawing.Size(thumbW, thumbH), CornerRadius = 10 };
                if (Core.IsImage(filePath)) { Bitmap bmp = Core.LoadBitmapUnlocked(filePath); if (bmp != null) { th.Image = bmp; th.BadgeText = ""; _disposableGalleryImgs.Add(bmp); } }
                else th.BadgeText = Path.GetExtension(filePath).TrimStart('.').ToUpperInvariant();
                th.Click += delegate { ShowZoomPreview(filePath); };
                string fParent2 = (Path.GetDirectoryName(filePath) ?? "").TrimEnd('\\', '/');
                string displayName = string.Equals(fParent2, tDir, StringComparison.OrdinalIgnoreCase) ? Path.GetFileName(filePath) : (Path.GetFileName(fParent2) + " / " + Path.GetFileName(filePath));
                Label lbl = new Label { Text = displayName, BackColor = tile.FillColor, ForeColor = _text, Font = new Font("Microsoft YaHei UI", 8.5f), Location = new System.Drawing.Point(12, thumbH + 34), Size = new System.Drawing.Size(thumbW, 22), AutoEllipsis = true };
                AppleButton open = new AppleButton { Text = "打开", Primary = true, CornerRadius = 7, Location = new System.Drawing.Point(12, thumbH + 58), Size = new System.Drawing.Size(54, 24), Font = new Font("Microsoft YaHei UI", 8f) };
                open.Click += delegate { ShowZoomPreview(filePath); };
                AppleButton del = new AppleButton { Text = "删除", Danger = true, CornerRadius = 7, Location = new System.Drawing.Point(cardW - 66, thumbH + 58), Size = new System.Drawing.Size(54, 24), Font = new Font("Microsoft YaHei UI", 8f) };
                del.Click += delegate
                {
                    if (System.Windows.Forms.MessageBox.Show(this, "确定删除「" + Path.GetFileName(filePath) + "」吗？", "删除文件", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    try { File.Delete(filePath); _selectedFiles.Remove(filePath); Core.CleanEmptyStudentDirs(GetTaskDir(false)); RefreshAll("已删除：" + Path.GetFileName(filePath)); }
                    catch (Exception ex) { RefreshAll("删除失败：" + ex.Message); }
                };

                bool syncing = false;
                Action<bool> applyTileStyle = delegate(bool selected)
                {
                    Color fill = selected ? Color.FromArgb(242, 247, 255) : Color.White;
                    tile.BorderColor = selected ? _blue : Color.FromArgb(228, 228, 232);
                    tile.BorderWidth = selected ? 2f : 1f;
                    tile.FillColor = fill;
                    chk.BackColor = fill; extLbl.BackColor = fill; lbl.BackColor = fill;
                    syncing = true; chk.Checked = selected; syncing = false;
                    tile.Invalidate();
                };
                Action toggleTile = delegate
                {
                    bool nowSel = !_selectedFiles.Contains(filePath);
                    if (nowSel) _selectedFiles.Add(filePath); else _selectedFiles.Remove(filePath);
                    applyTileStyle(nowSel);
                    UpdateGallerySelectionButtons();
                };
                chk.CheckedChanged += delegate
                {
                    if (syncing) return;
                    bool nowSel = chk.Checked;
                    if (nowSel) _selectedFiles.Add(filePath); else _selectedFiles.Remove(filePath);
                    applyTileStyle(nowSel);
                    UpdateGallerySelectionButtons();
                };
                tile.Click += delegate { toggleTile(); }; lbl.Click += delegate { toggleTile(); };
                tile.Controls.Add(chk); tile.Controls.Add(extLbl); tile.Controls.Add(th); tile.Controls.Add(lbl); tile.Controls.Add(open); tile.Controls.Add(del);
                _galleryFlow.Controls.Add(tile);
            }
            _galleryFlow.ResumeLayout();
        }

        private void DeleteSelectedGalleryFiles()
        {
            if (_selectedFiles.Count == 0) return;
            if (System.Windows.Forms.MessageBox.Show(this, "确定删除选中的 " + _selectedFiles.Count + " 个文件吗？（仅删除本软件任务目录内的副本）", "批量删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int ok = 0; int fail = 0;
            foreach (string p in new List<string>(_selectedFiles)) { try { if (File.Exists(p)) File.Delete(p); ok++; } catch { fail++; } }
            _selectedFiles.Clear();
            RefreshAll(fail == 0 ? "已删除 " + ok + " 个文件" : "已删除 " + ok + " 个，失败 " + fail + " 个");
        }

        private void ClearAllTaskFiles()
        {
            FolderStatus st = Core.ScanFolder(_roster, GetTaskDir(false));
            if (st.Files.Count == 0 && st.PendingFiles.Count == 0) { RefreshAll("当前任务目录本来就是空的"); return; }
            if (System.Windows.Forms.MessageBox.Show(this, "确定清空当前任务的全部 " + (st.Files.Count + st.PendingFiles.Count) + " 个文件（含待确认）吗？", "清空本次", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            int ok = 0;
            foreach (string p in st.Files) { try { File.Delete(p); ok++; } catch { } }
            foreach (string p in st.PendingFiles) { try { File.Delete(p); ok++; } catch { } }
            Core.CleanEmptyStudentDirs(GetTaskDir(false));
            _selectedFiles.Clear(); _lastSavedPath = ""; _latestImagePath = ""; _selectedStudentId = "";
            SetThumbImage(_heroThumb, "", false); RefreshAll("已清空 " + ok + " 个文件");
        }

        private void DeleteSelectedStudentFiles()
        {
            FolderStatus st = Core.ScanFolder(_roster, GetTaskDir(false));
            if (!st.FilesByStudent.ContainsKey(_selectedStudentId)) return;
            Student stu = _roster.Find(delegate(Student s) { return Core.StudentKey(s) == _selectedStudentId; });
            List<string> list = st.FilesByStudent[_selectedStudentId];
            if (System.Windows.Forms.MessageBox.Show(this, "确定删除 " + (stu != null ? stu.name : "") + " 的 " + list.Count + " 个文件吗？", "删除文件", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            foreach (string p in list) { try { File.Delete(p); } catch { } }
            Core.CleanEmptyStudentDirs(GetTaskDir(false));
            _selectedStudentId = ""; RefreshAll("已删除该同学文件");
        }

        private void RunFormatUnify(string targetExt)
        {
            if (_converting || string.IsNullOrEmpty(targetExt)) return;
            FolderStatus st = Core.ScanFolder(_roster, GetTaskDir(false));
            if (st.Files.Count == 0) return;
            _converting = true; _ovFormatBtn.Enabled = false; _galFormatBtn.Enabled = false;
            _ovFormatBtn.Text = "转换中…"; _galFormatBtn.Text = "转换中…";
            _lblFeedback.Text = "正在统一转为 " + targetExt + "…";
            List<string> snapshot = new List<string>(st.Files);

            ThreadPool.QueueUserWorkItem(delegate
            {
                UnifyResult res = Core.UnifyFormats(snapshot, targetExt, delegate(int cur, int total, string name)
                { if (!IsDisposed) BeginInvoke(new Action(delegate { _lblFeedback.Text = string.Format("正在转换 ({0}/{1})：{2}", cur, total, name); })); });
                if (!IsDisposed) BeginInvoke(new Action(delegate { _converting = false; _selectedFiles.Clear(); RefreshAll(res.Message); }));
            });
        }

        private void RebuildPendingView(FolderStatus st)
        {
            _cmbPendingSub.Visible = _subItems.Count > 0;
            if (_subItems.Count > 0)
            {
                string prev = _cmbPendingSub.SelectedItem != null ? _cmbPendingSub.SelectedItem.ToString() : "";
                _cmbPendingSub.Items.Clear();
                _cmbPendingSub.Items.Add("自动识别");
                foreach (string item in _subItems) _cmbPendingSub.Items.Add(item);
                int idx = _cmbPendingSub.Items.IndexOf(!string.IsNullOrEmpty(_activeSubItem) ? _activeSubItem : prev);
                _cmbPendingSub.SelectedIndex = idx >= 0 ? idx : 0;
            }
            if (st.PendingFiles.Count == 0) { _pendingFilePath = ""; _pendingSplit.Visible = false; _pendingEmpty.Visible = true; return; }
            _pendingEmpty.Visible = false; _pendingSplit.Visible = true;
            _pendingFilePath = st.PendingFiles[0]; SetThumbImage(_pendingThumb, _pendingFilePath, false);
            _pendingTitle.Text = string.Format("({0} 待处理) {1}", st.PendingFiles.Count, Path.GetFileName(_pendingFilePath));
            _pendingStudentsFlow.SuspendLayout(); _pendingStudentsFlow.Controls.Clear();
            foreach (Student s in st.Missing) _pendingStudentsFlow.Controls.Add(CreateStudentPill(s, false, 0, false, delegate(Student picked) { AssignPendingTo(picked); }, false));
            foreach (Student s in st.Partial)
            {
                StudentPill pp = CreateStudentPill(s, false, st.FilesByStudent[Core.StudentKey(s)].Count, false, delegate(Student picked) { AssignPendingTo(picked); }, false);
                pp.IsPartial = true;
                int mc = st.MissingSubItemsByStudent.ContainsKey(Core.StudentKey(s)) ? st.MissingSubItemsByStudent[Core.StudentKey(s)].Count : 0;
                pp.PillBadge = (_subItems.Count - mc) + "/" + _subItems.Count;
                _pendingStudentsFlow.Controls.Add(pp);
            }
            foreach (Student s in st.Submitted) _pendingStudentsFlow.Controls.Add(CreateStudentPill(s, true, st.FilesByStudent[Core.StudentKey(s)].Count, false, delegate(Student picked) { AssignPendingTo(picked); }, false));
            _pendingStudentsFlow.ResumeLayout();
            LayoutRosterPills(_pendingStudentsFlow, 2, 156);
        }

        private void ClearAllPending()
        {
            FolderStatus st = Core.ScanFolder(_roster, GetTaskDir(false)); if (st.PendingFiles.Count == 0) return;
            if (System.Windows.Forms.MessageBox.Show(this, "确定删除全部 " + st.PendingFiles.Count + " 个待确认文件吗？", "清空待确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            foreach (string p in st.PendingFiles) { try { File.Delete(p); } catch { } }
            RefreshAll("已清空待确认文件");
        }

        private void RebuildHistoryView(List<HistoryEntry> hist)
        {
            DisposeImages(_disposableHistoryImgs);
            _historyFlow.SuspendLayout(); _historyFlow.Controls.Clear();
            int cardW = Math.Max(640, _viewHistory.ClientSize.Width - 28);
            if (hist.Count == 0) _historyFlow.Controls.Add(new Label { Text = "暂无导出记录", ForeColor = _muted, Font = new Font("Microsoft YaHei UI", 10.5f), AutoSize = true, Margin = new Padding(8, 24, 0, 0) });
            else
            {
                for (int i = 0; i < hist.Count; i++)
                {
                    int idx = i;
                    HistoryEntry rec = hist[i];
                    AppleCard row = new AppleCard { Size = new System.Drawing.Size(cardW, 108), CornerRadius = 15, Margin = new Padding(0, 0, 0, 12) };
                    AppleThumb pb = new AppleThumb { Location = new System.Drawing.Point(14, 14), Size = new System.Drawing.Size(80, 80), CornerRadius = 10, BadgeText = "ZIP" };
                    if (!string.IsNullOrEmpty(rec.thumbPath) && File.Exists(rec.thumbPath)) { Bitmap bmp = Core.LoadBitmapUnlocked(rec.thumbPath); if (bmp != null) { pb.Image = bmp; pb.BadgeText = ""; _disposableHistoryImgs.Add(bmp); } }
                    string tp = rec.thumbPath ?? ""; pb.Click += delegate { if (!string.IsNullOrEmpty(tp)) ShowZoomPreview(tp); };
                    row.Controls.Add(pb);
                    row.Controls.Add(new Label { Text = rec.taskName + "   ·   已交 " + rec.submittedCount + " / " + rec.totalCount, Font = new Font("Microsoft YaHei UI", 11f, System.Drawing.FontStyle.Bold), BackColor = Color.White, Location = new System.Drawing.Point(110, 16), Size = new System.Drawing.Size(Math.Max(120, cardW - 386), 24), AutoEllipsis = true });
                    row.Controls.Add(new Label { Text = rec.time ?? "", ForeColor = _muted, BackColor = Color.White, Font = new Font("Microsoft YaHei UI", 9f), Location = new System.Drawing.Point(110, 44), Size = new System.Drawing.Size(Math.Max(120, cardW - 386), 20) });
                    string miss = (rec.missingNames != null && rec.missingNames.Length > 0) ? "未交：" + string.Join("、", rec.missingNames) : "已交齐";
                    row.Controls.Add(new Label { Text = string.IsNullOrEmpty(rec.summary) ? miss : rec.summary + "  |  " + miss, ForeColor = _text, BackColor = Color.White, Location = new System.Drawing.Point(110, 68), Size = new System.Drawing.Size(Math.Max(120, cardW - 386), 24), AutoEllipsis = true });
                    AppleButton loadBtn = new AppleButton { Text = "载入任务", CornerRadius = 9, Location = new System.Drawing.Point(cardW - 260, 36), Size = new System.Drawing.Size(84, 36) };
                    loadBtn.Click += delegate { _inTask.Value = rec.taskName ?? ""; _inSummary.Value = rec.summary ?? ""; SwitchView("overview"); };
                    string zp = rec.zipPath ?? "";
                    AppleButton loc = new AppleButton { Text = "定位包", CornerRadius = 9, Location = new System.Drawing.Point(cardW - 168, 36), Size = new System.Drawing.Size(82, 36), Enabled = !string.IsNullOrEmpty(zp) && File.Exists(zp) };
                    loc.Click += delegate { Process.Start("explorer.exe", "/select,\"" + zp + "\""); };
                    AppleButton delHist = new AppleButton { Text = "删除", Danger = true, CornerRadius = 9, Location = new System.Drawing.Point(cardW - 78, 36), Size = new System.Drawing.Size(60, 36) };
                    delHist.Click += delegate
                    {
                        if (System.Windows.Forms.MessageBox.Show(this, "确定删除这条导出记录吗？（不会删除已生成的 ZIP 文件）", "删除记录", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                        List<HistoryEntry> cur = Core.LoadHistory(_historyPath);
                        if (idx >= 0 && idx < cur.Count) { cur.RemoveAt(idx); Core.SaveJson(_historyPath, cur); }
                        RefreshAll("已删除导出记录");
                    };
                    row.Controls.Add(loadBtn); row.Controls.Add(loc); row.Controls.Add(delHist);
                    _historyFlow.Controls.Add(row);
                }
            }
            _historyFlow.ResumeLayout();
        }

        private void HandleDroppedPaths(string[] paths, Student forced, bool allowChatDetect)
        {
            string dir = GetTaskDir(true);
            Student batchChatStu = (forced == null && allowChatDetect) ? Core.DetectActiveStudent(_roster, _lastChatHwnd) : null;
            // If user drops 2..8 files at once from one student's chat and >=1 matches ONE unique student, merge unnamed siblings into that same student's folder
            Student batchSiblingStu = null;
            if (forced == null && paths.Length >= 2 && paths.Length <= 8)
            {
                HashSet<string> hitKeys = new HashSet<string>();
                Student onlyStu = null;
                bool hasDir = false;
                foreach (string p in paths)
                {
                    if (Directory.Exists(p)) { hasDir = true; break; }
                    Student m = Core.MatchStudent(_roster, Path.GetFileName(p));
                    if (m != null && hitKeys.Add(Core.StudentKey(m))) onlyStu = m;
                }
                if (!hasDir && hitKeys.Count == 1) batchSiblingStu = onlyStu;
            }
            Student batchFallbackStu = batchSiblingStu ?? batchChatStu;
            int okCount = 0; int pendingCount = 0; int zipCount = 0; string errMsg = "";
            Student lastMergedStu = null;
            HashSet<string> touchedStuKeys = new HashSet<string>();
            foreach (string p in paths)
            {
                if (Directory.Exists(p))
                {
                    string rootTrim = p.TrimEnd('\\', '/');
                    string rootName = Path.GetFileName(rootTrim);
                    foreach (string f in Directory.GetFiles(p, "*", SearchOption.AllDirectories))
                    {
                        string relDir = Path.GetDirectoryName(f.Substring(rootTrim.Length).TrimStart('\\', '/')) ?? "";
                        string hint = relDir.Length > 0 ? (rootName + "/" + relDir) : rootName;
                        Student hitStu;
                        int r = SaveFile(f, dir, forced, batchChatStu, hint, out hitStu);
                        if (r == 1) { okCount++; if (hitStu != null) { lastMergedStu = hitStu; touchedStuKeys.Add(Core.StudentKey(hitStu)); } }
                        else if (r == 2) pendingCount++;
                    }
                }
                else if (File.Exists(p))
                {
                    if (forced == null && p.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            string lastSaved;
                            Student zipFallback = Core.MatchStudent(_roster, Path.GetFileName(p)) ?? batchChatStu;
                            int n = Core.UnpackZipIntoTask(p, dir, _roster, _template, _inTask.Value, _activeGroup.name, _subItems, _groupByStudentFolder, zipFallback, out lastSaved);
                            _lastSavedPath = "";
                            if (!string.IsNullOrEmpty(lastSaved)) SetThumbImage(_heroThumb, lastSaved, true);
                            zipCount += n;
                        }
                        catch (Exception ex) { errMsg = "ZIP 读取失败：" + ex.Message; }
                    }
                    else
                    {
                        Student hitStu;
                        int r = SaveFile(p, dir, forced, batchFallbackStu, "", out hitStu);
                        if (r == 1) { okCount++; if (hitStu != null) { lastMergedStu = hitStu; touchedStuKeys.Add(Core.StudentKey(hitStu)); } }
                        else if (r == 2) pendingCount++;
                    }
                }
            }
            if (!string.IsNullOrEmpty(_lastSavedPath) && File.Exists(_lastSavedPath)) SetThumbImage(_heroThumb, _lastSavedPath, true);
            string msg;
            int total = okCount + pendingCount + zipCount;
            if (!string.IsNullOrEmpty(errMsg) && total == 0) msg = errMsg;
            else if (total == 1 && okCount == 1) msg = "已保存：" + Path.GetFileName(_lastSavedPath);
            else if (total == 1 && pendingCount == 1) msg = "未认出同学，已放入左侧「待确认」";
            else if (_groupByStudentFolder && okCount >= 2 && touchedStuKeys.Count == 1 && lastMergedStu != null && pendingCount == 0 && zipCount == 0)
                msg = string.Format("已自动合并 {0} 个文件到「{1}」文件夹", okCount, Core.StudentFolderName(lastMergedStu));
            else if (zipCount > 0 && okCount == 0 && pendingCount == 0) msg = "已解包导入 " + zipCount + " 个文件";
            else if (total > 0) msg = pendingCount > 0 ? string.Format("已导入 {0} 个文件（含 {1} 个待确认）", total, pendingCount) : string.Format("已导入 {0} 个文件", total);
            else msg = "没有可导入的文件";
            RefreshAll(msg);
        }

        private int SaveFile(string srcPath, string dir, Student forced, Student fallbackStu, string hintText, out Student resolvedStu)
        {
            resolvedStu = null;
            string origName = Path.GetFileName(srcPath); if (Core.IsJunk(origName)) return 0;
            Student stu = forced ?? Core.MatchStudent(_roster, origName);
            if (stu == null && !string.IsNullOrEmpty(hintText)) stu = Core.MatchStudent(_roster, hintText);
            if (stu == null) stu = fallbackStu;
            if (stu != null)
            {
                resolvedStu = stu;
                string tag = ResolveTaskTagForFile(origName, Core.IsImage(origName));
                string targetDir = Core.StudentSaveDir(dir, stu, _groupByStudentFolder);
                Directory.CreateDirectory(targetDir);
                string dest = Core.NextAvailablePath(targetDir, _template, stu, tag, Path.GetExtension(origName), _activeGroup.name);
                File.Copy(srcPath, dest, true); _lastSavedPath = dest; return 1;
            }
            string pDir = Path.Combine(dir, "_待确认"); Directory.CreateDirectory(pDir);
            string pDest = Path.Combine(pDir, "待确认_" + DateTime.Now.ToString("HHmmss") + "_" + Core.Sanitize(origName));
            File.Copy(srcPath, pDest, true); _lastSavedPath = pDest; return 2;
        }

        private void SaveClipboardImage(System.Drawing.Image img, Student forced)
        {
            string dir = GetTaskDir(true);
            Student stu = forced ?? Core.DetectActiveStudent(_roster, _lastChatHwnd);
            if (stu != null)
            {
                string tag = ResolveTaskTagForFile("截图.png", true);
                string targetDir = Core.StudentSaveDir(dir, stu, _groupByStudentFolder);
                Directory.CreateDirectory(targetDir);
                string dest = Core.NextAvailablePath(targetDir, _template, stu, tag, ".png", _activeGroup.name);
                img.Save(dest, ImageFormat.Png); _lastSavedPath = dest; SetThumbImage(_heroThumb, dest, true); RefreshAll("已自动保存：" + Path.GetFileName(dest));
            }
            else
            {
                string pDir = Path.Combine(dir, "_待确认"); Directory.CreateDirectory(pDir);
                string dest = Path.Combine(pDir, "未识别_" + DateTime.Now.ToString("HHmmss") + ".png");
                img.Save(dest, ImageFormat.Png); _lastSavedPath = dest; SetThumbImage(_heroThumb, dest, true); RefreshAll("未认出聊天对象，已放入「待确认」");
            }
        }

        private void AssignPendingTo(Student stu)
        {
            if (string.IsNullOrEmpty(_pendingFilePath) || !File.Exists(_pendingFilePath)) return;
            string pName = Path.GetFileName(_pendingFilePath);
            string tag = (_cmbPendingSub.Visible && _cmbPendingSub.SelectedIndex > 0)
                ? _cmbPendingSub.SelectedItem.ToString()
                : ResolveTaskTagForFile(pName, Core.IsImage(pName));
            string targetDir = Core.StudentSaveDir(GetTaskDir(true), stu, _groupByStudentFolder);
            Directory.CreateDirectory(targetDir);
            string dest = Core.NextAvailablePath(targetDir, _template, stu, tag, Path.GetExtension(_pendingFilePath), _activeGroup.name);
            File.Move(_pendingFilePath, dest); _lastSavedPath = dest; SetThumbImage(_heroThumb, dest, true); RefreshAll("已归属：" + Path.GetFileName(dest));
        }

        private void DeletePending()
        {
            if (string.IsNullOrEmpty(_pendingFilePath) || !File.Exists(_pendingFilePath)) return;
            try { File.Delete(_pendingFilePath); if (_lastSavedPath == _pendingFilePath) _lastSavedPath = ""; RefreshAll("已删除待确认文件"); }
            catch (Exception ex) { RefreshAll("删除失败：" + ex.Message); }
        }

        private void UndoLastSaved()
        {
            if (string.IsNullOrEmpty(_lastSavedPath) || !File.Exists(_lastSavedPath)) return;
            try { string name = Path.GetFileName(_lastSavedPath); File.Delete(_lastSavedPath); if (_latestImagePath == _lastSavedPath) _latestImagePath = ""; _lastSavedPath = ""; SetThumbImage(_heroThumb, "", false); RefreshAll("已撤回：" + name); }
            catch (Exception ex) { RefreshAll("撤回失败：" + ex.Message); }
        }

        private void PickFilesAndImport() { using (OpenFileDialog ofd = new OpenFileDialog { Multiselect = true, Title = "选择文件或 ZIP 压缩包" }) if (ofd.ShowDialog(this) == DialogResult.OK) HandleDroppedPaths(ofd.FileNames, null, false); }
        private void PickFolderAndImport() { using (FolderBrowserDialog fbd = new FolderBrowserDialog { Description = "选择要导入的文件夹" }) if (fbd.ShowDialog(this) == DialogResult.OK) HandleDroppedPaths(new string[] { fbd.SelectedPath }, null, false); }
        private void PickFileForSelectedStudent()
        {
            Student stu = _roster.Find(delegate(Student s) { return Core.StudentKey(s) == _selectedStudentId; }); if (stu == null) return;
            using (OpenFileDialog ofd = new OpenFileDialog { Multiselect = true, Title = "选择文件归属给 " + stu.name })
                if (ofd.ShowDialog(this) == DialogResult.OK) { HandleDroppedPaths(ofd.FileNames, stu, false); _selectedStudentId = ""; RefreshAll(""); }
        }
        private void OpenStudentFile(string studentId)
        {
            Student stu = _roster.Find(delegate(Student s) { return Core.StudentKey(s) == studentId; });
            if (_groupByStudentFolder && stu != null)
            {
                string sDir = Core.StudentSaveDir(GetTaskDir(false), stu, true);
                if (Directory.Exists(sDir)) { Process.Start("explorer.exe", "\"" + sDir + "\""); return; }
            }
            FolderStatus st = Core.ScanFolder(_roster, GetTaskDir(false));
            if (st.FilesByStudent.ContainsKey(studentId) && st.FilesByStudent[studentId].Count > 0)
                Process.Start("explorer.exe", "/select,\"" + st.FilesByStudent[studentId][0] + "\"");
        }
        private void OpenSelectedStudentFile() { OpenStudentFile(_selectedStudentId); }
        private void ExportCsvAction()
        {
            string tName = Core.Sanitize(_inTask.Value); if (string.IsNullOrEmpty(tName)) tName = "资料汇总";
            string suffix = _subItems.Count > 0 ? "-打分核对表.csv" : "-核对表.csv";
            string csvPath = Path.Combine(_saveRoot, Core.Sanitize(_activeGroup.name) + "-" + tName + suffix);
            Core.ExportCsv(_roster, GetTaskDir(false), csvPath, _subItems); RefreshAll("已导出 CSV：" + Path.GetFileName(csvPath));
            Process.Start("explorer.exe", "/select,\"" + csvPath + "\"");
        }

        private void ExportZip()
        {
            string dir = GetTaskDir(false); FolderStatus st = Core.ScanFolder(_roster, dir, _subItems);
            if (st.Files.Count == 0 && st.PendingFiles.Count == 0) { RefreshAll("当前文件夹还没有文件"); return; }
            if (st.Files.Count == 0)
            {
                RefreshAll("仅有待确认文件，请先在「待确认」中归属同学后再打包");
                SwitchView("pending");
                return;
            }
            if (st.PendingFiles.Count > 0)
            {
                string warn = string.Format("还有 {0} 个「待确认」文件未归属，打包会自动跳过它们，是否继续打包已确认的 {1} 个文件？", st.PendingFiles.Count, st.Files.Count);
                if (System.Windows.Forms.MessageBox.Show(this, warn, "打包确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            }
            string tName = Core.Sanitize(_inTask.Value); if (string.IsNullOrEmpty(tName)) tName = "资料汇总";
            string zipStem = string.IsNullOrWhiteSpace(_customZipName) ? Core.Sanitize(_activeGroup.name) + "-" + tName : Core.Sanitize(_customZipName);
            string zipPath = Path.Combine(_saveRoot, zipStem + ".zip");
            try
            {
                Core.BuildZip(dir, zipPath, _roster, _groupByStudentFolder);
                string cover = (!string.IsNullOrEmpty(_latestImagePath) && File.Exists(_latestImagePath)) ? _latestImagePath : "";
                if (cover == "") foreach (string f in st.Files) if (Core.IsImage(f)) { cover = f; break; }
                string thumbPath = cover != "" ? Core.MakeThumb(cover, Path.Combine(_thumbsDir, "export_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".jpg"), 140) : "";
                List<string> missNames = new List<string>();
                foreach (Student s in st.Missing) missNames.Add(s.name);
                foreach (Student s in st.Partial) missNames.Add(s.name + "(缺项)");
                Core.AddHistory(_historyPath, new HistoryEntry { time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), taskName = tName, summary = _inSummary.Value.Trim(), submittedCount = st.Submitted.Count, totalCount = _roster.Count, missingNames = missNames.ToArray(), zipPath = zipPath, thumbPath = thumbPath });
                RefreshAll("已打包并记录：" + Path.GetFileName(zipPath));
                Process.Start("explorer.exe", "/select,\"" + zipPath + "\"");
                if (!string.IsNullOrEmpty(_targetEmail)) ShowEmailHelperDialog(zipPath, st);
            }
            catch (Exception ex) { RefreshAll("打包失败：" + ex.Message); }
        }

        private void ShowEmailHelperDialog(string zipPath, FolderStatus st)
        {
            string tLabel = string.IsNullOrWhiteSpace(_inTask.Value) ? "本次资料" : _inTask.Value.Trim();
            string subject = string.IsNullOrWhiteSpace(_emailSubject) ? (Core.Sanitize(_activeGroup.name) + "-" + tLabel) : _emailSubject.Trim();
            List<string> fileLines = new List<string>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string zipName = Path.GetFileName(zipPath);
            fileLines.Add(zipName);
            seen.Add(zipName);
            foreach (string att in _extraAttachments)
            {
                string trimmed = (att ?? "").Trim();
                if (trimmed.Length == 0 || seen.Contains(trimmed)) continue;
                seen.Add(trimmed);
                fileLines.Add(trimmed);
            }
            StringBuilder listSb = new StringBuilder();
            for (int i = 0; i < fileLines.Count; i++) listSb.AppendLine((i + 1) + ". " + fileLines[i]);
            string body = string.Format("老师您好！\r\n这是{0}「{1}」的汇总材料，共包含以下 {2} 项文件：\r\n{3}\r\n当前全齐：{4} / {5} 人。\r\n辛苦老师查收！", _activeGroup.name, tLabel, fileLines.Count, listSb.ToString().TrimEnd(), st.Submitted.Count, _roster.Count);

            Form dlg = new Form { Text = "发邮箱助手", ClientSize = new System.Drawing.Size(500, 326), MinimumSize = new System.Drawing.Size(500, 326), FormBorderStyle = FormBorderStyle.Sizable, MaximizeBox = true, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = _bg, Font = Font, KeyPreview = true };
            dlg.KeyDown += delegate(object s, KeyEventArgs ke) { if (ke.KeyCode == Keys.Escape) dlg.Close(); };
            dlg.HandleCreated += delegate { Native.BlendTitleBar(dlg.Handle, _bg); };
            dlg.Controls.Add(new Label { Text = "收件邮箱：" + _targetEmail, Font = new Font("Microsoft YaHei UI", 10f, System.Drawing.FontStyle.Bold), ForeColor = _text, Location = new System.Drawing.Point(20, 18), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "邮件主题：" + subject, ForeColor = _muted, Location = new System.Drawing.Point(20, 48), AutoSize = true });
            TextBox tb = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Text = body, Location = new System.Drawing.Point(20, 74), Size = new System.Drawing.Size(460, 186), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            dlg.Controls.Add(tb);

            AppleButton bMail = new AppleButton { Text = "复制邮箱", Primary = true, Pill = true, Location = new System.Drawing.Point(20, 272), Size = new System.Drawing.Size(118, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            bMail.Click += delegate { _ignoreClipUntil = Environment.TickCount + 800; System.Windows.Forms.Clipboard.SetText(_targetEmail); _lblFeedback.Text = "已复制邮箱：" + _targetEmail; };
            AppleButton bBody = new AppleButton { Text = "复制主题与正文", CornerRadius = 10, Location = new System.Drawing.Point(148, 272), Size = new System.Drawing.Size(138, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            bBody.Click += delegate { _ignoreClipUntil = Environment.TickCount + 800; System.Windows.Forms.Clipboard.SetText("主题：" + subject + "\r\n\r\n" + body); _lblFeedback.Text = "已复制邮件主题与正文"; };
            AppleButton bLoc = new AppleButton { Text = "定位压缩包", CornerRadius = 10, Location = new System.Drawing.Point(296, 272), Size = new System.Drawing.Size(108, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            bLoc.Click += delegate { Process.Start("explorer.exe", "/select,\"" + zipPath + "\""); };
            AppleButton bClose = new AppleButton { Text = "完成", CornerRadius = 10, Location = new System.Drawing.Point(414, 272), Size = new System.Drawing.Size(66, 36), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            bClose.Click += delegate { dlg.Close(); };
            dlg.Controls.Add(bMail); dlg.Controls.Add(bBody); dlg.Controls.Add(bLoc); dlg.Controls.Add(bClose);
            dlg.ShowDialog(this);
        }

        private string GetTaskPlanPath() { return Path.Combine(GetTaskDir(false), "_task_plan.json"); }

        private void SaveTaskPlan()
        {
            try
            {
                string dir = GetTaskDir(true);
                TaskPlan tp = new TaskPlan
                {
                    deadline = _deadline,
                    subItemsText = string.Join("、", _subItems.ToArray()),
                    zipName = _customZipName,
                    email = _targetEmail,
                    emailSubject = _emailSubject,
                    attachmentsText = string.Join("\n", _extraAttachments.ToArray()),
                    requiredFormat = _requiredFormat,
                    groupByStudentFolder = _groupByStudentFolder,
                    checklistText = string.Join("\n", _checklistItems.ToArray()),
                    checkedItems = new List<string>(_checkedItems).ToArray(),
                    specialNotes = _specialNotes,
                    summary = _inSummary.Value ?? ""
                };
                Core.SaveJson(Path.Combine(dir, "_task_plan.json"), tp);
            }
            catch { }
        }

        private void LoadTaskPlan()
        {
            _deadline = ""; _customZipName = ""; _targetEmail = ""; _emailSubject = ""; _requiredFormat = ""; _specialNotes = "";
            _groupByStudentFolder = false; _activeSubItem = "";
            _subItems.Clear(); _extraAttachments.Clear(); _checklistItems.Clear(); _checkedItems.Clear();
            string path = GetTaskPlanPath();
            if (!File.Exists(path)) return;
            TaskPlan tp = Core.LoadJson<TaskPlan>(path, null);
            if (tp == null) return;
            _deadline = tp.deadline ?? "";
            _subItems = Core.ParseSubItems(tp.subItemsText);
            _customZipName = tp.zipName ?? "";
            _targetEmail = tp.email ?? "";
            _emailSubject = tp.emailSubject ?? "";
            _requiredFormat = Core.NormalizeTargetFormat(tp.requiredFormat);
            _groupByStudentFolder = tp.groupByStudentFolder;
            _specialNotes = tp.specialNotes ?? "";
            if (!string.IsNullOrEmpty(tp.attachmentsText))
                foreach (string ln in tp.attachmentsText.Split('\n')) if (!string.IsNullOrWhiteSpace(ln)) _extraAttachments.Add(ln.Trim());
            if (!string.IsNullOrEmpty(tp.checklistText))
                foreach (string ln in tp.checklistText.Split('\n')) if (!string.IsNullOrWhiteSpace(ln)) _checklistItems.Add(ln.Trim());
            if (tp.checkedItems != null)
                foreach (string ci in tp.checkedItems) if (!string.IsNullOrWhiteSpace(ci)) _checkedItems.Add(ci.Trim());
            if (!string.IsNullOrWhiteSpace(tp.summary)) _inSummary.Value = tp.summary;
        }

        private void UpdatePlanCardAndHint()
        {
            if (_lblTopHint != null)
            {
                if (!string.IsNullOrWhiteSpace(_deadline)) _lblTopHint.Text = "截止：" + _deadline;
                else if (_subItems.Count > 0) _lblTopHint.Text = "多材料：" + _subItems.Count + " 项";
                else _lblTopHint.Text = "先点左侧识别老师要求，或直接拖入文件";
            }
            if (_planCard == null) return;
            List<string> tags = new List<string>();
            if (!string.IsNullOrEmpty(_requiredFormat)) tags.Add("格式要求：" + _requiredFormat);
            if (_groupByStudentFolder) tags.Add("每人独立子文件夹打包");
            if (_checklistItems.Count > 0)
            {
                int done = 0;
                foreach (string it in _checklistItems) if (_checkedItems.Contains(it)) done++;
                tags.Add("班委待办 " + done + "/" + _checklistItems.Count);
            }
            if (!string.IsNullOrWhiteSpace(_specialNotes)) tags.Add(_specialNotes.Trim());
            _planCard.Visible = tags.Count > 0;
            if (_planCard.Visible)
            {
                _planSummaryLbl.Text = string.Join("  ·  ", tags.ToArray());
                LayoutPlanCard();
            }
        }

        private void ShowChecklistDialog()
        {
            Form dlg = new Form { Text = "本次老师要求与班委待办", ClientSize = new System.Drawing.Size(520, 420), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = _bg, Font = Font, KeyPreview = true };
            dlg.KeyDown += delegate(object s, KeyEventArgs ke) { if (ke.KeyCode == Keys.Escape) dlg.Close(); };
            dlg.HandleCreated += delegate { Native.BlendTitleBar(dlg.Handle, _bg); };
            int y = 16;
            if (!string.IsNullOrWhiteSpace(_specialNotes))
            {
                Label note = new Label { Text = "特别提醒：" + _specialNotes, ForeColor = Color.FromArgb(178, 80, 0), Location = new System.Drawing.Point(20, y), Size = new System.Drawing.Size(480, 34), AutoEllipsis = true };
                dlg.Controls.Add(note); y += 36;
            }
            CheckBox chkSub = new CheckBox { Text = "打包时按每人建独立子文件夹（学号-姓名/）", Checked = _groupByStudentFolder, Location = new System.Drawing.Point(20, y), Size = new System.Drawing.Size(480, 26) };
            dlg.Controls.Add(chkSub); y += 34;

            CheckedListBox clb = new CheckedListBox { CheckOnClick = true, Location = new System.Drawing.Point(20, y), Size = new System.Drawing.Size(480, 270 - y + 66), Font = new Font("Microsoft YaHei UI", 9.5f) };
            foreach (string it in _checklistItems)
                clb.Items.Add(it, _checkedItems.Contains(it));
            dlg.Controls.Add(clb);

            AppleButton bEdit = new AppleButton { Text = "让 AI 继续补充/修改", CornerRadius = 10, Location = new System.Drawing.Point(20, 362), Size = new System.Drawing.Size(172, 36) };
            AppleButton bSave = new AppleButton { Text = "保存并关闭", Primary = true, Pill = true, Location = new System.Drawing.Point(368, 362), Size = new System.Drawing.Size(132, 36) };
            Action saveState = delegate
            {
                _groupByStudentFolder = chkSub.Checked;
                _checkedItems.Clear();
                foreach (object obj in clb.CheckedItems) _checkedItems.Add(obj.ToString());
                SaveTaskPlan();
                UpdatePlanCardAndHint();
            };
            bEdit.Click += delegate { saveState(); dlg.Close(); ShowNoticeDialog(); };
            bSave.Click += delegate { saveState(); dlg.Close(); };
            dlg.Controls.Add(bEdit); dlg.Controls.Add(bSave);
            dlg.ShowDialog(this);
        }

        private void ShowNoticeDialog()
        {
            Action<string, string, string> saveAi = delegate(string u, string k, string m)
            {
                _aiApiUrl = u; _aiApiKey = k; _aiModel = m;
                SaveConfig();
            };
            NoticeInfo cur = new NoticeInfo
            {
                taskName = _inTask.Value,
                deadline = _deadline,
                subItemsText = string.Join("、", _subItems.ToArray()),
                template = _template,
                zipName = _customZipName,
                email = _targetEmail,
                emailSubject = _emailSubject,
                attachmentsText = string.Join("\n", _extraAttachments.ToArray()),
                requiredFormat = _requiredFormat,
                groupByStudentFolder = _groupByStudentFolder,
                checklistText = string.Join("\n", _checklistItems.ToArray()),
                specialNotes = _specialNotes,
                summary = _inSummary.Value
            };
            using (NoticeDialog dlg = new NoticeDialog(_bg, _text, _muted, Font, _activeGroup.name, cur, _aiApiUrl, _aiApiKey, _aiModel, saveAi))
            {
                bool wasPaused = _paused;
                _paused = true;
                try
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                }
                finally { _paused = wasPaused; }

                string oldTpl = _template;
                _loadingTaskPlan = true;
                try { if (!string.IsNullOrWhiteSpace(dlg.TaskName)) _inTask.Value = dlg.TaskName; }
                finally { _loadingTaskPlan = false; }
                _deadline = dlg.Deadline;
                _subItems = Core.ParseSubItems(dlg.SubItemsText);
                _activeSubItem = "";
                _targetEmail = dlg.Email;
                _emailSubject = dlg.EmailSubject;
                _extraAttachments = new List<string>(dlg.Attachments);
                _requiredFormat = Core.NormalizeTargetFormat(dlg.RequiredFormat);
                _groupByStudentFolder = dlg.GroupByStudentFolder;
                _checklistItems = new List<string>(dlg.ChecklistItems);
                _specialNotes = dlg.SpecialNotes;
                if (!string.IsNullOrWhiteSpace(dlg.Template)) { _template = dlg.Template; _setTpl.Value = _template; SaveGroups(); SaveConfig(); }
                _customZipName = dlg.ZipName;
                if (!string.IsNullOrWhiteSpace(dlg.RawText))
                {
                    string flat = Regex.Replace(dlg.RawText.Trim(), @"\s+", " ");
                    _inSummary.Value = flat.Length > 60 ? flat.Substring(0, 60) : flat;
                }
                SaveTaskPlan();
                RebuildSubItemBar();
                RefreshAll(_subItems.Count > 0 ? "已启用多材料核对（" + _subItems.Count + " 项）" : "已套用本次任务要求");
                MaybeOfferBatchRename(oldTpl, _template);
            }
        }

        private void ShowMissingDialog()
        {
            FolderStatus st = Core.ScanFolder(_roster, GetTaskDir(false), _subItems);
            bool itemView = _subItems.Count > 0 && !string.IsNullOrEmpty(_activeSubItem);
            List<string> nameList = new List<string>(); List<string> atList = new List<string>(); List<string> partLines = new List<string>();
            int missCnt = 0;
            if (itemView)
            {
                foreach (Student s in _roster)
                {
                    string k = Core.StudentKey(s);
                    bool done = st.FilesByStudent.ContainsKey(k) && (!st.MissingSubItemsByStudent.ContainsKey(k) || !st.MissingSubItemsByStudent[k].Contains(_activeSubItem));
                    if (!done) { nameList.Add(s.name); atList.Add("@" + s.name); missCnt++; }
                }
            }
            else
            {
                foreach (Student s in st.Missing) { nameList.Add(s.name); atList.Add("@" + s.name); }
                foreach (Student s in st.Partial)
                {
                    nameList.Add(s.name); atList.Add("@" + s.name);
                    List<string> miss = st.MissingSubItemsByStudent.ContainsKey(Core.StudentKey(s)) ? st.MissingSubItemsByStudent[Core.StudentKey(s)] : new List<string>();
                    partLines.Add(s.name + "（缺：" + string.Join("、", miss.ToArray()) + "）");
                }
                missCnt = st.Missing.Count + st.Partial.Count;
            }
            string names = string.Join("、", nameList.ToArray()); string ats = string.Join(" ", atList.ToArray());
            string label = string.IsNullOrWhiteSpace(_inTask.Value) ? "本次资料" : "「" + _inTask.Value.Trim() + "」";
            string ddlPart = string.IsNullOrWhiteSpace(_deadline) ? "麻烦抽空发我一下" : "麻烦在" + _deadline + "发我一下";
            string reminder;
            if (itemView)
            {
                reminder = missCnt == 0
                    ? ("「" + _activeSubItem + "」全班已交齐！")
                    : string.Format("大家辛苦啦！目前还有以下 {0} 位同学的「{1}」暂未收到：\r\n{2}\r\n看到后{3}，谢谢配合！", missCnt, _activeSubItem, names, ddlPart);
            }
            else if (st.Missing.Count == 0 && st.Partial.Count == 0) reminder = "全班已交齐！";
            else if (_subItems.Count == 0) reminder = string.Format("大家辛苦啦！目前还有以下 {0} 位同学的{1}暂未收到：\r\n{2}\r\n看到后{3}，谢谢配合！", st.Missing.Count, label, names, ddlPart);
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Format("大家辛苦啦！{0}需交：{1}", label, string.Join("、", _subItems.ToArray())));
                if (st.Missing.Count > 0)
                {
                    List<string> mNames = new List<string>(); foreach (Student s in st.Missing) mNames.Add(s.name);
                    sb.AppendLine("完全未交（" + st.Missing.Count + " 人）：" + string.Join("、", mNames.ToArray()));
                }
                if (partLines.Count > 0) sb.AppendLine("缺部分材料（" + partLines.Count + " 人）：\r\n" + string.Join("\r\n", partLines.ToArray()));
                sb.Append("看到后" + ddlPart + "，谢谢配合！");
                reminder = sb.ToString();
            }

            string dlgTitle = itemView ? ("「" + _activeSubItem + "」未交名单（" + missCnt + " 人）") : ("未齐名单（" + missCnt + " 人）");
            Form dlg = new Form { Text = dlgTitle, ClientSize = new System.Drawing.Size(496, 336), MinimumSize = new System.Drawing.Size(496, 336), FormBorderStyle = FormBorderStyle.Sizable, MaximizeBox = true, StartPosition = FormStartPosition.CenterParent, BackColor = _bg, Font = Font, KeyPreview = true };
            dlg.KeyDown += delegate(object s, KeyEventArgs ke) { if (ke.KeyCode == Keys.Escape) dlg.Close(); };
            dlg.HandleCreated += delegate { Native.BlendTitleBar(dlg.Handle, _bg); };
            TextBox tb = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Text = reminder, Location = new System.Drawing.Point(20, 18), Size = new System.Drawing.Size(456, 236), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            AppleButton b1 = new AppleButton { Text = "复制催交", Primary = true, Pill = true, Location = new System.Drawing.Point(20, 274), Size = new System.Drawing.Size(120, 38), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            b1.Click += delegate { _ignoreClipUntil = Environment.TickCount + 800; System.Windows.Forms.Clipboard.SetText(reminder); _lblFeedback.Text = "已复制催交文案"; dlg.Close(); };
            AppleButton b2 = new AppleButton { Text = "纯姓名", CornerRadius = 10, Location = new System.Drawing.Point(150, 274), Size = new System.Drawing.Size(96, 38), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            b2.Click += delegate { if (names != "") { _ignoreClipUntil = Environment.TickCount + 800; System.Windows.Forms.Clipboard.SetText(names); _lblFeedback.Text = "已复制纯姓名"; } dlg.Close(); };
            AppleButton b3 = new AppleButton { Text = "@名单", CornerRadius = 10, Location = new System.Drawing.Point(256, 274), Size = new System.Drawing.Size(96, 38), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            b3.Click += delegate { if (ats != "") { _ignoreClipUntil = Environment.TickCount + 800; System.Windows.Forms.Clipboard.SetText(ats); _lblFeedback.Text = "已复制 @名单"; } dlg.Close(); };
            AppleButton b4 = new AppleButton { Text = "导出核对表", CornerRadius = 10, Location = new System.Drawing.Point(362, 274), Size = new System.Drawing.Size(114, 38), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            b4.Click += delegate { ExportCsvAction(); dlg.Close(); };
            dlg.Controls.Add(tb); dlg.Controls.Add(b1); dlg.Controls.Add(b2); dlg.Controls.Add(b3); dlg.Controls.Add(b4);
            dlg.ShowDialog(this);
        }

        private void PromptApplyUpdate(UpdateResult upd)
        {
            if (System.Windows.Forms.MessageBox.Show(this, upd.Message + "\r\n是否立即重启更新？", "发现新版本", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            string cmd = string.Format("/c ping -n 2 127.0.0.1 >nul & move /y \"{0}\" \"{1}\" & start \"\" \"{1}\"", upd.NewExePath, _exePath);
            Process.Start(new ProcessStartInfo("cmd.exe", cmd) { CreateNoWindow = true, UseShellExecute = false });
            Application.Exit();
        }
    }

    class NoticeDialog : Form
    {
        private sealed class OcrCanvas : Panel
        {
            public OcrCanvas() { DoubleBuffered = true; ResizeRedraw = true; }
        }

        private static readonly HashSet<string> ImgExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".bmp", ".webp" };
        private readonly Color _bg, _text, _muted;
        private readonly string _groupName;
        private readonly OcrCanvas _imgCanvas;
        private readonly Label _lblLeftTitle, _lblZoom, _lblOcr;
        private readonly Label[] _fieldLabels;
        private readonly AppleButton _btnZoomOut, _btnZoomIn, _btnFit, _btnPick, _btnPaste, _btnAi, _btnAiCfg, _btnClear, _btnRefine, _btnApply;
        private readonly TextBox _tbRaw;
        private readonly AppleInput _inT, _inD, _inSub, _inTpl, _inZ, _inEmail, _inAtt, _inRefine;
        private readonly CheckBox _chkSubFolder;
        private readonly ComboBox _cmbReqFmt;
        private readonly Label _lblRuleHint, _lblRefineTag;
        private readonly Action<string, string, string> _onSaveAiConfig;
        private string _aiUrl, _aiKey, _aiModel, _currentImagePath = "", _emailSubject = "", _specialNotes = "";
        private bool _currentImageTemp = false, _suppressParse = false;
        private Bitmap _previewImg;
        private float _zoom = 1.0f, _panX = 0f, _panY = 0f;
        private bool _dragging = false, _hasFit = false;
        private System.Drawing.Point _dragStart;
        private float _panStartX, _panStartY;

        public string TaskName { get { return (_inT.Value ?? "").Trim(); } }
        public string Deadline { get { return (_inD.Value ?? "").Trim(); } }
        public string SubItemsText { get { return (_inSub.Value ?? "").Trim(); } }
        public string Template { get { return (_inTpl.Value ?? "").Trim(); } }
        public string ZipName { get { return (_inZ.Value ?? "").Trim(); } }
        public string Email { get { return (_inEmail.Value ?? "").Trim(); } }
        public string EmailSubject { get { return _emailSubject; } }
        public string SpecialNotes { get { return _specialNotes; } }
        public string RequiredFormat { get { return _cmbReqFmt.SelectedItem != null ? Core.NormalizeTargetFormat(_cmbReqFmt.SelectedItem.ToString()) : ""; } }
        public bool GroupByStudentFolder { get { return _chkSubFolder.Checked; } }
        public string RawText { get { return _tbRaw.Text ?? ""; } }
        public List<string> Attachments { get; private set; }
        public List<string> ChecklistItems { get; private set; }

        public NoticeDialog(Color bg, Color text, Color muted, Font font, string groupName, NoticeInfo initial, string aiUrl, string aiKey, string aiModel, Action<string, string, string> onSaveAiConfig)
        {
            _bg = bg; _text = text; _muted = muted; _groupName = groupName;
            _aiUrl = aiUrl ?? ""; _aiKey = aiKey ?? ""; _aiModel = aiModel ?? "";
            _onSaveAiConfig = onSaveAiConfig;
            _emailSubject = initial != null ? (initial.emailSubject ?? "") : "";
            _specialNotes = initial != null ? (initial.specialNotes ?? "") : "";
            Attachments = new List<string>();
            if (initial != null && !string.IsNullOrEmpty(initial.attachmentsText))
                foreach (string ln in initial.attachmentsText.Split('\n')) if (!string.IsNullOrWhiteSpace(ln)) Attachments.Add(ln.Trim());
            ChecklistItems = new List<string>();
            if (initial != null && !string.IsNullOrEmpty(initial.checklistText))
                foreach (string ln in initial.checklistText.Split('\n')) if (!string.IsNullOrWhiteSpace(ln)) ChecklistItems.Add(ln.Trim());
            string initialSummary = initial != null ? (initial.summary ?? "") : "";

            Text = "识别通知要求（可拉伸/最大化 · 可持续让 AI 修改）";
            ClientSize = new System.Drawing.Size(1060, 740);
            MinimumSize = new System.Drawing.Size(900, 620);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true; MinimizeBox = true;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = _bg; Font = font; AllowDrop = true;
            HandleCreated += delegate { Native.BlendTitleBar(Handle, _bg); };

            _lblLeftTitle = new Label { Text = "原图对照（滚轮缩放 / 拖动）", ForeColor = _muted, Font = new Font("Microsoft YaHei UI", 9f, System.Drawing.FontStyle.Bold), AutoSize = true };
            _btnZoomOut = new AppleButton { Text = "−", Subtle = true, CornerRadius = 6, Size = new System.Drawing.Size(34, 28), Font = new Font("Microsoft YaHei UI", 10f, System.Drawing.FontStyle.Bold) };
            _lblZoom = new Label { Text = "100%", ForeColor = _muted, Font = new Font("Microsoft YaHei UI", 8.5f), TextAlign = ContentAlignment.MiddleCenter, Size = new System.Drawing.Size(48, 28) };
            _btnZoomIn = new AppleButton { Text = "+", Subtle = true, CornerRadius = 6, Size = new System.Drawing.Size(34, 28), Font = new Font("Microsoft YaHei UI", 10f, System.Drawing.FontStyle.Bold) };
            _btnFit = new AppleButton { Text = "适配", Subtle = true, CornerRadius = 6, Size = new System.Drawing.Size(54, 28), Font = new Font("Microsoft YaHei UI", 8.5f) };
            _btnZoomOut.Click += delegate { ZoomBy(0.8f, new System.Drawing.Point(_imgCanvas.Width / 2, _imgCanvas.Height / 2)); };
            _btnZoomIn.Click += delegate { ZoomBy(1.25f, new System.Drawing.Point(_imgCanvas.Width / 2, _imgCanvas.Height / 2)); };
            _btnFit.Click += delegate { FitImage(); };

            _imgCanvas = new OcrCanvas { BackColor = Color.FromArgb(245, 246, 249), AllowDrop = true, Cursor = Cursors.Hand };
            _imgCanvas.Paint += PaintCanvas;
            _imgCanvas.MouseWheel += delegate(object s, MouseEventArgs e)
            {
                if (_previewImg == null) return;
                ZoomBy(e.Delta > 0 ? 1.15f : 0.87f, e.Location);
            };
            _imgCanvas.MouseDown += delegate(object s, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left) return;
                if (_previewImg == null) { PickImageAndOcr(); return; }
                _dragging = true; _dragStart = e.Location; _panStartX = _panX; _panStartY = _panY;
                _imgCanvas.Cursor = Cursors.SizeAll;
            };
            _imgCanvas.MouseMove += delegate(object s, MouseEventArgs e)
            {
                if (!_dragging || _previewImg == null) return;
                _panX = _panStartX + (e.X - _dragStart.X);
                _panY = _panStartY + (e.Y - _dragStart.Y);
                _imgCanvas.Invalidate();
            };
            _imgCanvas.MouseUp += delegate
            {
                _dragging = false;
                _imgCanvas.Cursor = _previewImg == null ? Cursors.Hand : Cursors.Default;
            };
            _imgCanvas.DoubleClick += delegate
            {
                if (_previewImg == null) return;
                float fit = ComputeFitZoom();
                if (Math.Abs(_zoom - fit) < 0.05f) { float z = fit < 0.9f ? 1.0f : 1.5f; SetZoomAt(z, new System.Drawing.Point(_imgCanvas.Width / 2, _imgCanvas.Height / 2)); }
                else FitImage();
            };

            _btnPick = new AppleButton { Text = "选图片识别", Primary = true, CornerRadius = 8, Size = new System.Drawing.Size(104, 32), Font = new Font("Microsoft YaHei UI", 8.8f, System.Drawing.FontStyle.Bold) };
            _btnPaste = new AppleButton { Text = "粘贴截图", Subtle = true, CornerRadius = 8, Size = new System.Drawing.Size(86, 32), Font = new Font("Microsoft YaHei UI", 8.8f, System.Drawing.FontStyle.Bold) };
            _btnAi = new AppleButton { Text = "AI 理解", Subtle = true, CornerRadius = 8, Size = new System.Drawing.Size(80, 32), Font = new Font("Microsoft YaHei UI", 8.8f, System.Drawing.FontStyle.Bold) };
            _btnAiCfg = new AppleButton { Text = "AI 接口", Subtle = true, CornerRadius = 8, Size = new System.Drawing.Size(76, 32), Font = new Font("Microsoft YaHei UI", 8.8f) };
            _btnClear = new AppleButton { Text = "清空", Subtle = true, CornerRadius = 8, Size = new System.Drawing.Size(56, 32), Font = new Font("Microsoft YaHei UI", 8.8f) };
            _btnPick.Click += delegate { PickImageAndOcr(); };
            _btnPaste.Click += delegate { if (!TryPasteImageFromClipboard()) { _lblOcr.ForeColor = Color.FromArgb(196, 62, 52); _lblOcr.Text = "剪贴板里没有图片（请先截图或复制图片）"; } };
            _btnAi.Click += delegate { RunManualAi(); };
            _btnAiCfg.Click += delegate { ShowAiConfigDialog(); };
            _btnClear.Click += delegate { ClearAll(); };

            _lblOcr = new Label { Text = HasAiConfig() ? "已启用 AI 接口（" + _aiModel + "），拖入/粘贴截图自动解析" : "支持拖入截图、选图或 Ctrl+V 粘贴截图（点「AI 接口」接入大模型）", ForeColor = _muted, Font = new Font("Microsoft YaHei UI", 8.5f), AutoEllipsis = true };
            _tbRaw = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical, WordWrap = true, AllowDrop = true, Font = new Font("Microsoft YaHei UI", 9.5f) };

            string[] names = new string[] { "任务名称", "截止时间", "多材料子项", "命名格式", "压缩包名", "发给邮箱", "附件清单" };
            _fieldLabels = new Label[names.Length];
            for (int i = 0; i < names.Length; i++)
                _fieldLabels[i] = new Label { Text = names[i], ForeColor = _muted, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };

            _inT = new AppleInput { Value = initial != null ? (initial.taskName ?? "") : "" };
            _inD = new AppleInput { Value = initial != null ? (initial.deadline ?? "") : "" };
            _inSub = new AppleInput { Value = initial != null ? (initial.subItemsText ?? "") : "" };
            _inTpl = new AppleInput { Value = initial != null ? (initial.template ?? "") : "" };
            _inZ = new AppleInput { Value = initial != null ? (initial.zipName ?? "") : "" };
            _inEmail = new AppleInput { Value = initial != null ? (initial.email ?? "") : "" };
            _inAtt = new AppleInput { Value = string.Join("、", Attachments.ToArray()) };

            _chkSubFolder = new CheckBox { Text = "每人独立子文件夹打包", Checked = initial != null && initial.groupByStudentFolder, ForeColor = _text, AutoSize = true };
            _cmbReqFmt = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Size = new System.Drawing.Size(82, 26), Font = new Font("Microsoft YaHei UI", 8.8f) };
            _cmbReqFmt.Items.AddRange(new object[] { "格式不限", ".pdf", ".docx", ".jpg", ".png" });
            int fmtIdx = initial != null ? _cmbReqFmt.Items.IndexOf(Core.NormalizeTargetFormat(initial.requiredFormat)) : -1;
            _cmbReqFmt.SelectedIndex = fmtIdx >= 0 ? fmtIdx : 0;
            _lblRuleHint = new Label { Text = ChecklistItems.Count > 0 ? ("待办 " + ChecklistItems.Count + " 项") : "", ForeColor = Color.FromArgb(0, 113, 227), Font = new Font("Microsoft YaHei UI", 8.5f, System.Drawing.FontStyle.Bold), AutoSize = true };

            _lblRefineTag = new Label { Text = "补充要求", ForeColor = _muted, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
            _inRefine = new AppleInput { Height = 34 };
            _btnRefine = new AppleButton { Text = "让 AI 修改", CornerRadius = 9, Size = new System.Drawing.Size(102, 34), Font = new Font("Microsoft YaHei UI", 8.8f, System.Drawing.FontStyle.Bold) };
            _btnRefine.Click += delegate { RunRefineAi(); };

            _tbRaw.TextChanged += delegate
            {
                if (_suppressParse) return;
                NoticeInfo info = Core.ParseNotice(_tbRaw.Text, _groupName);
                if (!string.IsNullOrEmpty(info.taskName)) _inT.Value = info.taskName;
                if (!string.IsNullOrEmpty(info.deadline)) _inD.Value = info.deadline;
                if (!string.IsNullOrEmpty(info.subItemsText)) _inSub.Value = info.subItemsText;
                if (!string.IsNullOrEmpty(info.template)) _inTpl.Value = info.template;
                if (!string.IsNullOrEmpty(info.zipName)) _inZ.Value = info.zipName;
                if (!string.IsNullOrEmpty(info.email)) _inEmail.Value = info.email;
                if (!string.IsNullOrEmpty(info.attachmentsText))
                {
                    List<string> parsed = new List<string>();
                    foreach (string ln in info.attachmentsText.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(ln)) parsed.Add(ln.Trim());
                    if (parsed.Count > 0) _inAtt.Value = string.Join("、", parsed.ToArray());
                }
            };

            _btnApply = new AppleButton { Text = "确认套用", Primary = true, Pill = true, Size = new System.Drawing.Size(142, 38), Font = new Font("Microsoft YaHei UI", 9.5f, System.Drawing.FontStyle.Bold) };
            _btnApply.Click += delegate
            {
                Attachments.Clear();
                foreach (string part in Regex.Split(_inAtt.Value ?? "", @"[、，,\r\n]+"))
                {
                    string t = part.Trim();
                    if (t.Length > 0) Attachments.Add(t);
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.AddRange(new Control[]
            {
                _lblLeftTitle, _btnZoomOut, _lblZoom, _btnZoomIn, _btnFit, _imgCanvas,
                _btnPick, _btnPaste, _btnAi, _btnAiCfg, _btnClear, _lblOcr, _tbRaw,
                _inT, _inD, _inSub, _inTpl, _inZ, _inEmail, _inAtt,
                _chkSubFolder, _cmbReqFmt, _lblRuleHint, _lblRefineTag, _inRefine, _btnRefine, _btnApply
            });
            foreach (Label lb in _fieldLabels) Controls.Add(lb);

            DragEventHandler onDragEnter = delegate(object s, System.Windows.Forms.DragEventArgs e)
            {
                if (e.Data.GetDataPresent(System.Windows.Forms.DataFormats.FileDrop))
                    e.Effect = System.Windows.Forms.DragDropEffects.Copy;
            };
            DragEventHandler onDragDrop = delegate(object s, System.Windows.Forms.DragEventArgs e)
            {
                string[] files = e.Data.GetData(System.Windows.Forms.DataFormats.FileDrop) as string[];
                if (files == null || files.Length == 0) return;
                HandleDroppedFile(files[0]);
            };
            DragEnter += onDragEnter; DragDrop += onDragDrop;
            _imgCanvas.DragEnter += onDragEnter; _imgCanvas.DragDrop += onDragDrop;
            _tbRaw.DragEnter += onDragEnter; _tbRaw.DragDrop += onDragDrop;

            Load += delegate { LayoutAll(); };
            Shown += delegate { LayoutAll(); if (!string.IsNullOrWhiteSpace(initialSummary)) _tbRaw.Text = NormalizeWinLines(initialSummary); };
            Resize += delegate { if (WindowState != FormWindowState.Minimized) LayoutAll(); };
        }

        private static string NormalizeWinLines(string text)
        {
            return (text ?? "").Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n");
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape) { Close(); return true; }
            if (keyData == Keys.Enter && _inRefine != null && _inRefine.ContainsFocus) { RunRefineAi(); return true; }
            if (keyData == (Keys.Control | Keys.V))
            {
                if (TryPasteImageFromClipboard()) return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_previewImg != null) { _previewImg.Dispose(); _previewImg = null; }
            CleanupCurrentImage();
            base.OnFormClosed(e);
        }

        private bool HasAiConfig()
        {
            return !string.IsNullOrWhiteSpace(_aiUrl) && !string.IsNullOrWhiteSpace(_aiKey) && !string.IsNullOrWhiteSpace(_aiModel);
        }

        private void CleanupCurrentImage()
        {
            if (_currentImageTemp && !string.IsNullOrEmpty(_currentImagePath))
            {
                try { File.Delete(_currentImagePath); } catch { }
            }
            _currentImagePath = "";
            _currentImageTemp = false;
        }

        private void SetCurrentImage(string path, bool isTemp)
        {
            CleanupCurrentImage();
            _currentImagePath = path ?? "";
            _currentImageTemp = isTemp;
        }

        private bool TryPasteImageFromClipboard()
        {
            try
            {
                if (System.Windows.Forms.Clipboard.ContainsImage())
                {
                    using (System.Drawing.Image img = System.Windows.Forms.Clipboard.GetImage())
                    {
                        if (img == null) return false;
                        string tmpPng = Path.Combine(Path.GetTempPath(), "pharm02_ocr_" + Guid.NewGuid().ToString("N") + ".png");
                        img.Save(tmpPng, ImageFormat.Png);
                        LoadPreviewFromImage(img);
                        SetCurrentImage(tmpPng, true);
                        RunAnalyze(tmpPng, "");
                        return true;
                    }
                }
                if (System.Windows.Forms.Clipboard.ContainsFileDropList())
                {
                    var files = System.Windows.Forms.Clipboard.GetFileDropList();
                    if (files.Count > 0 && ImgExts.Contains(Path.GetExtension(files[0])))
                    {
                        HandleDroppedFile(files[0]);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _lblOcr.ForeColor = Color.FromArgb(196, 62, 52);
                _lblOcr.Text = "读取剪贴板失败：" + ex.Message;
                return true;
            }
            return false;
        }

        private void HandleDroppedFile(string path)
        {
            string ext = Path.GetExtension(path);
            if (ImgExts.Contains(ext))
            {
                LoadPreviewFromFile(path);
                SetCurrentImage(path, false);
                RunAnalyze(path, "");
            }
            else if (string.Equals(ext, ".txt", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    _tbRaw.Text = NormalizeWinLines(File.ReadAllText(path, Encoding.UTF8));
                    _lblOcr.ForeColor = Color.FromArgb(30, 126, 52);
                    _lblOcr.Text = "已载入文本文件，请确认下方字段";
                }
                catch (Exception ex)
                {
                    _lblOcr.ForeColor = Color.FromArgb(196, 62, 52);
                    _lblOcr.Text = "读取失败：" + ex.Message;
                }
            }
            else
            {
                _lblOcr.ForeColor = Color.FromArgb(196, 62, 52);
                _lblOcr.Text = "请拖入图片（png/jpg/bmp/webp）或 .txt 文本文件";
            }
        }

        private void PickImageAndOcr()
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Title = "选择通知截图", Filter = "图片文件|*.png;*.jpg;*.jpeg;*.bmp;*.webp" })
            {
                if (ofd.ShowDialog(this) == DialogResult.OK) HandleDroppedFile(ofd.FileName);
            }
        }

        private void LoadPreviewFromFile(string path)
        {
            try
            {
                using (System.Drawing.Image src = System.Drawing.Image.FromFile(path))
                    LoadPreviewFromImage(src);
            }
            catch { }
        }

        private void LoadPreviewFromImage(System.Drawing.Image src)
        {
            Bitmap detached = new Bitmap(src);
            if (_previewImg != null) _previewImg.Dispose();
            _previewImg = detached;
            _hasFit = false;
            FitImage();
            _imgCanvas.Cursor = Cursors.Default;
        }

        private void ClearAll()
        {
            if (_previewImg != null) { _previewImg.Dispose(); _previewImg = null; }
            CleanupCurrentImage();
            _imgCanvas.Cursor = Cursors.Hand;
            _imgCanvas.Invalidate();
            _lblZoom.Text = "100%";
            _suppressParse = true;
            try { _tbRaw.Text = ""; } finally { _suppressParse = false; }
            _inT.Value = ""; _inD.Value = ""; _inSub.Value = ""; _inTpl.Value = ""; _inZ.Value = ""; _inEmail.Value = ""; _inAtt.Value = "";
            _lblOcr.ForeColor = _muted;
            _lblOcr.Text = "已清空，可直接拖入截图、选图或按 Ctrl+V 粘贴截图";
        }

        private void SetBusy(bool busy)
        {
            _btnPick.Enabled = !busy; _btnPaste.Enabled = !busy; _btnAi.Enabled = !busy; _btnAiCfg.Enabled = !busy; _btnRefine.Enabled = !busy;
        }

        private void ApplyParsedFields(NoticeInfo info, string rawDisplay)
        {
            _suppressParse = true;
            try
            {
                _inT.Value = info != null ? (info.taskName ?? "") : "";
                _inD.Value = info != null ? (info.deadline ?? "") : "";
                _inSub.Value = info != null ? (info.subItemsText ?? "") : "";
                _inTpl.Value = info != null ? (info.template ?? "") : "";
                _inZ.Value = info != null ? (info.zipName ?? "") : "";
                _inEmail.Value = info != null ? (info.email ?? "") : "";
                _emailSubject = info != null ? (info.emailSubject ?? "") : "";
                _specialNotes = info != null ? (info.specialNotes ?? "") : "";
                _chkSubFolder.Checked = info != null && info.groupByStudentFolder;
                int fi = info != null ? _cmbReqFmt.Items.IndexOf(Core.NormalizeTargetFormat(info.requiredFormat)) : -1;
                _cmbReqFmt.SelectedIndex = fi >= 0 ? fi : 0;
                ChecklistItems.Clear();
                if (info != null && !string.IsNullOrEmpty(info.checklistText))
                    foreach (string ln in info.checklistText.Split('\n')) if (!string.IsNullOrWhiteSpace(ln)) ChecklistItems.Add(ln.Trim());
                _lblRuleHint.Text = ChecklistItems.Count > 0 ? ("待办 " + ChecklistItems.Count + " 项") : "";
                List<string> atts = new List<string>();
                if (info != null && !string.IsNullOrEmpty(info.attachmentsText))
                {
                    foreach (string ln in info.attachmentsText.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(ln)) atts.Add(ln.Trim());
                }
                _inAtt.Value = string.Join("、", atts.ToArray());
                _tbRaw.Text = NormalizeWinLines(rawDisplay);
            }
            finally { _suppressParse = false; }
        }

        private void RunRefineAi()
        {
            string extra = (_inRefine.Value ?? "").Trim();
            if (extra.Length == 0) { _lblOcr.ForeColor = Color.FromArgb(196, 62, 52); _lblOcr.Text = "请先在「补充要求」里写上要怎么改（如：改成每人建一个文件夹、统一转PDF）"; return; }
            if (!HasAiConfig()) { if (!ShowAiConfigDialog() || !HasAiConfig()) return; }
            NoticeInfo cur = new NoticeInfo
            {
                taskName = _inT.Value, deadline = _inD.Value, subItemsText = _inSub.Value,
                template = _inTpl.Value, zipName = _inZ.Value, email = _inEmail.Value,
                emailSubject = _emailSubject,
                attachmentsText = string.Join("\n", Regex.Split(_inAtt.Value ?? "", @"[、，,\r\n]+")),
                requiredFormat = RequiredFormat, groupByStudentFolder = _chkSubFolder.Checked,
                checklistText = string.Join("\n", ChecklistItems.ToArray()), specialNotes = _specialNotes
            };
            string curText = _tbRaw.Text, url = _aiUrl, key = _aiKey, model = _aiModel, grp = _groupName;
            SetBusy(true);
            _lblOcr.ForeColor = _muted;
            _lblOcr.Text = "正在让 AI 按补充要求调整方案…";
            ThreadPool.QueueUserWorkItem(delegate
            {
                string cleaned, err;
                NoticeInfo updated = Core.RefineNoticeWithAi(url, key, model, grp, cur, curText, extra, out cleaned, out err);
                if (IsDisposed || !IsHandleCreated) return;
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (IsDisposed) return;
                        SetBusy(false);
                        if (updated == null)
                        {
                            _lblOcr.ForeColor = Color.FromArgb(196, 62, 52);
                            _lblOcr.Text = "AI 修改失败：" + err;
                            return;
                        }
                        ApplyParsedFields(updated, cleaned);
                        _inRefine.Value = "";
                        _lblOcr.ForeColor = Color.FromArgb(30, 126, 52);
                        _lblOcr.Text = "已按补充要求更新方案，请确认后点「确认套用」";
                    });
                }
                catch { }
            });
        }

        private void RunManualAi()
        {
            if (!HasAiConfig())
            {
                if (!ShowAiConfigDialog() || !HasAiConfig()) return;
            }
            if (!string.IsNullOrEmpty(_currentImagePath) && File.Exists(_currentImagePath))
                RunAnalyze(_currentImagePath, _tbRaw.Text);
            else if (!string.IsNullOrWhiteSpace(_tbRaw.Text))
                RunAnalyze("", _tbRaw.Text);
            else
            {
                _lblOcr.ForeColor = Color.FromArgb(196, 62, 52);
                _lblOcr.Text = "请先选图、粘贴截图或输入通知文字";
            }
        }

        private void RunAnalyze(string imgPath, string rawText)
        {
            bool useAi = HasAiConfig();
            bool hasImg = !string.IsNullOrWhiteSpace(imgPath) && File.Exists(imgPath);
            string url = _aiUrl, key = _aiKey, model = _aiModel, grp = _groupName;
            SetBusy(true);
            _lblOcr.ForeColor = _muted;
            _lblOcr.Text = useAi
                ? ("正在调用 AI 深度理解" + (hasImg ? "截图" : "文字") + "（" + model + "）…")
                : "正在 2 倍高清放大并离线识别文字…";
            ThreadPool.QueueUserWorkItem(delegate
            {
                NoticeInfo aiInfo = null;
                string aiClean = "", aiMode = "", aiErr = "";
                if (useAi)
                    aiInfo = Core.AnalyzeNoticeWithAi(url, key, model, grp, hasImg ? imgPath : "", rawText, out aiClean, out aiMode, out aiErr);

                string fallbackTxt = "", ocrErr = "";
                if (aiInfo == null)
                {
                    if (hasImg) fallbackTxt = Core.OcrImageFile(imgPath, out ocrErr);
                    else fallbackTxt = (rawText ?? "").Trim();
                }

                if (IsDisposed || !IsHandleCreated) return;
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        if (IsDisposed) return;
                        SetBusy(false);
                        if (aiInfo != null)
                        {
                            ApplyParsedFields(aiInfo, aiClean.Length > 0 ? aiClean : rawText);
                            int attCnt = string.IsNullOrWhiteSpace(_inAtt.Value) ? 0 : _inAtt.Value.Split('、').Length;
                            _lblOcr.ForeColor = Color.FromArgb(30, 126, 52);
                            _lblOcr.Text = "AI 识别完成（" + aiMode + " · " + model + "）" + (attCnt > 0 ? " · " + attCnt + " 个附件" : "");
                            return;
                        }
                        if (!string.IsNullOrEmpty(ocrErr))
                        {
                            _lblOcr.ForeColor = Color.FromArgb(196, 62, 52);
                            _lblOcr.Text = useAi ? ("AI 失败（" + aiErr + "），离线识别也失败：" + ocrErr) : ocrErr;
                            return;
                        }
                        ApplyParsedFields(Core.ParseNotice(fallbackTxt, _groupName), fallbackTxt);
                        int fAttCnt = string.IsNullOrWhiteSpace(_inAtt.Value) ? 0 : _inAtt.Value.Split('、').Length;
                        if (useAi)
                        {
                            _lblOcr.ForeColor = Color.FromArgb(186, 118, 0);
                            _lblOcr.Text = "AI 失败（" + aiErr + "），已自动降级为本地离线识别";
                        }
                        else
                        {
                            _lblOcr.ForeColor = Color.FromArgb(30, 126, 52);
                            _lblOcr.Text = "离线识别完成" + (fAttCnt > 0 ? " · " + fAttCnt + " 个附件" : "") + "（点「AI 接口」可接入大模型深度理解）";
                        }
                    });
                }
                catch { }
            });
        }

        private bool ShowAiConfigDialog()
        {
            Form cfg = new Form { Text = "配置 AI 接口（OpenAI 兼容 · 仅存本机）", ClientSize = new System.Drawing.Size(520, 260), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, StartPosition = FormStartPosition.CenterParent, BackColor = _bg, Font = Font };
            cfg.HandleCreated += delegate { Native.BlendTitleBar(cfg.Handle, _bg); };
            int lblW = 112, xIn = 136, inW = 364;
            cfg.Controls.Add(new Label { Text = "接口地址", ForeColor = _muted, Location = new System.Drawing.Point(20, 22), Size = new System.Drawing.Size(lblW, 28), TextAlign = ContentAlignment.MiddleLeft });
            TextBox tbUrl = new TextBox { Text = string.IsNullOrWhiteSpace(_aiUrl) ? Core.DEFAULT_AI_URL : _aiUrl, Location = new System.Drawing.Point(xIn, 24), Size = new System.Drawing.Size(inW, 26) };
            cfg.Controls.Add(new Label { Text = "API Key", ForeColor = _muted, Location = new System.Drawing.Point(20, 62), Size = new System.Drawing.Size(lblW, 28), TextAlign = ContentAlignment.MiddleLeft });
            TextBox tbKey = new TextBox { Text = _aiKey, UseSystemPasswordChar = true, Location = new System.Drawing.Point(xIn, 64), Size = new System.Drawing.Size(inW, 26) };
            cfg.Controls.Add(new Label { Text = "模型名称", ForeColor = _muted, Location = new System.Drawing.Point(20, 102), Size = new System.Drawing.Size(lblW, 28), TextAlign = ContentAlignment.MiddleLeft });
            TextBox tbModel = new TextBox { Text = string.IsNullOrWhiteSpace(_aiModel) ? Core.DEFAULT_AI_MODEL : _aiModel, Location = new System.Drawing.Point(xIn, 104), Size = new System.Drawing.Size(inW, 26) };
            Label hint = new Label { Text = "已预填阿里云百炼（deepseek-v4.1-flash-1214），只需粘贴 sk-... 密钥；密钥仅存本机 config.json，绝不上传 GitHub（也支持环境变量 DASHSCOPE_API_KEY）", ForeColor = _muted, Font = new Font("Microsoft YaHei UI", 8.0f), Location = new System.Drawing.Point(20, 136), Size = new System.Drawing.Size(480, 36) };
            Label stLbl = new Label { Text = "", ForeColor = _muted, Font = new Font("Microsoft YaHei UI", 8.5f), Location = new System.Drawing.Point(20, 174), Size = new System.Drawing.Size(480, 22), AutoEllipsis = true };
            AppleButton bTest = new AppleButton { Text = "测试连接", Subtle = true, CornerRadius = 8, Location = new System.Drawing.Point(20, 206), Size = new System.Drawing.Size(110, 34) };
            AppleButton bClear = new AppleButton { Text = "清空配置", Subtle = true, CornerRadius = 8, Location = new System.Drawing.Point(140, 206), Size = new System.Drawing.Size(102, 34) };
            AppleButton bSave = new AppleButton { Text = "保存", Primary = true, Pill = true, Location = new System.Drawing.Point(392, 206), Size = new System.Drawing.Size(108, 34) };
            cfg.Controls.AddRange(new Control[] { tbUrl, tbKey, tbModel, hint, stLbl, bTest, bClear, bSave });

            bTest.Click += delegate
            {
                string u = tbUrl.Text.Trim(), k = tbKey.Text.Trim(), m = tbModel.Text.Trim();
                bTest.Enabled = false;
                stLbl.ForeColor = _muted; stLbl.Text = "正在测试连接…";
                ThreadPool.QueueUserWorkItem(delegate
                {
                    string msg;
                    bool ok = Core.TestAiConnection(u, k, m, out msg);
                    if (cfg.IsDisposed || !cfg.IsHandleCreated) return;
                    try
                    {
                        cfg.BeginInvoke((MethodInvoker)delegate
                        {
                            if (cfg.IsDisposed) return;
                            bTest.Enabled = true;
                            stLbl.ForeColor = ok ? Color.FromArgb(30, 126, 52) : Color.FromArgb(196, 62, 52);
                            stLbl.Text = msg;
                        });
                    }
                    catch { }
                });
            };
            bClear.Click += delegate { tbUrl.Text = ""; tbKey.Text = ""; tbModel.Text = ""; stLbl.Text = "已清空（点「保存」生效）"; };
            bSave.Click += delegate
            {
                _aiUrl = tbUrl.Text.Trim(); _aiKey = tbKey.Text.Trim(); _aiModel = tbModel.Text.Trim();
                if (_onSaveAiConfig != null) _onSaveAiConfig(_aiUrl, _aiKey, _aiModel);
                _lblOcr.ForeColor = _muted;
                _lblOcr.Text = HasAiConfig() ? ("已启用 AI 接口（" + _aiModel + "），拖入/粘贴截图或点「AI 理解」") : "已清空 AI 接口，当前使用本地离线识别";
                cfg.DialogResult = DialogResult.OK;
                cfg.Close();
            };
            return cfg.ShowDialog(this) == DialogResult.OK;
        }

        private float ComputeFitZoom()
        {
            if (_previewImg == null || _imgCanvas.Width < 20 || _imgCanvas.Height < 20) return 1.0f;
            float sx = (_imgCanvas.Width - 16f) / _previewImg.Width;
            float sy = (_imgCanvas.Height - 16f) / _previewImg.Height;
            float z = Math.Min(sx, sy);
            return Math.Max(0.15f, Math.Min(4.0f, z));
        }

        private void FitImage()
        {
            if (_previewImg == null) { _lblZoom.Text = "100%"; _imgCanvas.Invalidate(); return; }
            _zoom = ComputeFitZoom();
            _panX = (_imgCanvas.Width - _previewImg.Width * _zoom) / 2f;
            _panY = (_imgCanvas.Height - _previewImg.Height * _zoom) / 2f;
            _hasFit = true;
            _lblZoom.Text = ((int)Math.Round(_zoom * 100)) + "%";
            _imgCanvas.Invalidate();
        }

        private void ZoomBy(float factor, System.Drawing.Point anchor)
        {
            if (_previewImg == null) return;
            SetZoomAt(_zoom * factor, anchor);
        }

        private void SetZoomAt(float newZoom, System.Drawing.Point anchor)
        {
            if (_previewImg == null) return;
            float z = Math.Max(0.25f, Math.Min(4.0f, newZoom));
            float ix = (anchor.X - _panX) / _zoom;
            float iy = (anchor.Y - _panY) / _zoom;
            _zoom = z;
            _panX = anchor.X - ix * _zoom;
            _panY = anchor.Y - iy * _zoom;
            _lblZoom.Text = ((int)Math.Round(_zoom * 100)) + "%";
            _imgCanvas.Invalidate();
        }

        private void PaintCanvas(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            Rectangle r = new Rectangle(0, 0, _imgCanvas.Width - 1, _imgCanvas.Height - 1);
            if (_previewImg == null)
            {
                using (Pen p = new Pen(Color.FromArgb(196, 200, 210), 1.5f) { DashStyle = DashStyle.Dash })
                    g.DrawRectangle(p, 10, 10, Math.Max(1, _imgCanvas.Width - 21), Math.Max(1, _imgCanvas.Height - 21));
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (SolidBrush br = new SolidBrush(_muted))
                    g.DrawString("拖入通知截图到这里\n点击选择图片，或按 Ctrl+V 粘贴", Font, br, new RectangleF(18, 18, Math.Max(1, _imgCanvas.Width - 36), Math.Max(1, _imgCanvas.Height - 36)), sf);
                return;
            }
            g.DrawImage(_previewImg, _panX, _panY, _previewImg.Width * _zoom, _previewImg.Height * _zoom);
            using (Pen bp = new Pen(Color.FromArgb(215, 218, 226), 1f))
                g.DrawRectangle(bp, r);
        }

        private void LayoutAll()
        {
            int pad = 18, gap = 18;
            int cw = ClientSize.Width, ch = ClientSize.Height;
            int leftW = Math.Max(310, (int)((cw - pad * 2 - gap) * 0.45));
            int rightX = pad + leftW + gap;
            int rightW = Math.Max(360, cw - rightX - pad);

            _lblLeftTitle.Location = new System.Drawing.Point(pad, pad + 6);
            int zRight = pad + leftW;
            _btnFit.Location = new System.Drawing.Point(zRight - _btnFit.Width, pad);
            _btnZoomIn.Location = new System.Drawing.Point(_btnFit.Left - 4 - _btnZoomIn.Width, pad);
            _lblZoom.Location = new System.Drawing.Point(_btnZoomIn.Left - 2 - _lblZoom.Width, pad);
            _btnZoomOut.Location = new System.Drawing.Point(_lblZoom.Left - 2 - _btnZoomOut.Width, pad);
            _imgCanvas.SetBounds(pad, pad + 38, leftW, Math.Max(200, ch - pad * 2 - 38));
            if (_previewImg != null && !_hasFit) FitImage();

            _btnPick.Location = new System.Drawing.Point(rightX, pad);
            _btnPaste.Location = new System.Drawing.Point(_btnPick.Right + 8, pad);
            _btnAi.Location = new System.Drawing.Point(_btnPaste.Right + 8, pad);
            _btnAiCfg.Location = new System.Drawing.Point(_btnAi.Right + 8, pad);
            _btnClear.Location = new System.Drawing.Point(_btnAiCfg.Right + 8, pad);
            _lblOcr.SetBounds(rightX, pad + 40, rightW, 22);

            int rowH = 34, rowGap = 8;
            int fieldsCount = 7;
            int fieldsTotalH = fieldsCount * rowH + (fieldsCount - 1) * rowGap;
            int applyTop = ch - pad - _btnApply.Height;
            int refineTop = applyTop - 10 - 34;
            int ruleTop = refineTop - 32;
            int fieldsTop = ruleTop - 10 - fieldsTotalH;
            int tbTop = pad + 66;
            int tbH = Math.Max(90, fieldsTop - 12 - tbTop);
            _tbRaw.SetBounds(rightX, tbTop, rightW, tbH);

            int lblW = 118;
            AppleInput[] inputs = new AppleInput[] { _inT, _inD, _inSub, _inTpl, _inZ, _inEmail, _inAtt };
            for (int i = 0; i < inputs.Length; i++)
            {
                int y = fieldsTop + i * (rowH + rowGap);
                _fieldLabels[i].SetBounds(rightX, y, lblW, rowH);
                inputs[i].SetBounds(rightX + lblW + 6, y, Math.Max(120, rightW - lblW - 6), rowH);
            }
            _chkSubFolder.Location = new System.Drawing.Point(rightX, ruleTop + 3);
            _cmbReqFmt.Location = new System.Drawing.Point(rightX + _chkSubFolder.PreferredSize.Width + 16, ruleTop);
            _lblRuleHint.Location = new System.Drawing.Point(_cmbReqFmt.Right + 12, ruleTop + 5);

            _lblRefineTag.SetBounds(rightX, refineTop, lblW, 34);
            _btnRefine.Location = new System.Drawing.Point(rightX + rightW - _btnRefine.Width, refineTop);
            _inRefine.SetBounds(rightX + lblW + 6, refineTop, Math.Max(100, _btnRefine.Left - 8 - (rightX + lblW + 6)), 34);

            _btnApply.Location = new System.Drawing.Point(rightX + rightW - _btnApply.Width, applyTop);
        }
    }

    static class Program
    {
        private static int RunSelfTest(string reportPath)
        {
            try
            {
                string appDir = Path.GetDirectoryName(Application.ExecutablePath);
                string scratch = Path.Combine(Path.GetTempPath(), "pharm02_selftest_" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(scratch);
                try
                {
                    List<Student> roster = Core.LoadRoster(Path.Combine(appDir, "roster.json"));
                    if (roster.Count != 32) throw new Exception("roster count != 32: " + roster.Count);
                    if (roster[0].name != "张少博" || roster[31].name != "杨君泽") throw new Exception("roster boundary mismatch");

                    Student m1 = Core.MatchStudent(roster, "药学02 张少博");
                    if (m1 == null || m1.id != "20264830202") throw new Exception("match remarked failed");
                    Student m2 = Core.MatchStudent(roster, "4830222.png");
                    if (m2 == null || m2.name != "黄沛玲") throw new Exception("match suffix failed");
                    if (Core.MatchStudent(roster, "momo") != null) throw new Exception("unexpected match for momo");

                    NoticeInfo ni = Core.ParseNotice("【通知】请于本周五22:00前收集本班《冬季心理健康讲座心得》Word文档，个人文件命名为“学号-姓名-心理心得”，压缩包命名为“班级-冬季心理健康讲座心得”。");
                    if (ni.taskName != "冬季心理健康讲座心得" || ni.deadline != "本周五22:00前" || ni.template != "{学号}-{姓名}-心理心得" || ni.zipName != "药学02班-冬季心理健康讲座心得")
                        throw new Exception("notice parse failed");

                    string taskDir = Path.Combine(scratch, "心理测评");
                    Student hpl = roster[20];
                    string p1 = Core.NextAvailablePath(taskDir, "{学号}-{姓名}-{任务名}", hpl, "心理测评", ".png");
                    if (Path.GetFileName(p1) != "20264830222-黄沛玲-心理测评.png") throw new Exception("bad filename: " + p1);
                    using (Bitmap bmp = new Bitmap(200, 120)) using (Graphics g = Graphics.FromImage(bmp)) { g.Clear(Color.CornflowerBlue); bmp.Save(p1, ImageFormat.Png); }
                    if (Path.GetFileName(Core.NextAvailablePath(taskDir, "{学号}-{姓名}-{任务名}", hpl, "心理测评", ".png")) != "20264830222-黄沛玲-心理测评_2.png")
                        throw new Exception("dup suffix failed");

                    FormatAnalysis faDoc = Core.AnalyzeFormats(new List<string> { "a.docx", "b.docx", "c.wps" });
                    if (!faDoc.IsMixed || faDoc.Category != "doc" || faDoc.RecommendedExt != ".docx") throw new Exception("AnalyzeFormats doc failed");
                    FormatAnalysis faImg = Core.AnalyzeFormats(new List<string> { "a.png", "b.png", "c.jpg" });
                    if (!faImg.IsMixed || faImg.Category != "image" || faImg.RecommendedExt != ".png") throw new Exception("AnalyzeFormats img failed");

                    string bmpPath = Path.Combine(scratch, "imgtest", "sample.bmp");
                    Directory.CreateDirectory(Path.GetDirectoryName(bmpPath));
                    using (Bitmap bmp = new Bitmap(60, 40)) using (Graphics g = Graphics.FromImage(bmp)) { g.Clear(Color.SeaGreen); bmp.Save(bmpPath, ImageFormat.Bmp); }
                    UnifyResult ur = Core.UnifyFormats(new List<string> { bmpPath }, ".png", null);
                    if (ur.Converted != 1 || File.Exists(bmpPath) || !File.Exists(Path.Combine(scratch, "imgtest", "sample.png")))
                        throw new Exception("UnifyFormats bmp->png failed: " + ur.Message);

                    FolderStatus st = Core.ScanFolder(roster, taskDir);
                    if (st.Submitted.Count != 1 || st.Missing.Count != 31) throw new Exception("scan count mismatch");

                    string csvPath = Path.Combine(scratch, "check.csv");
                    Core.ExportCsv(roster, taskDir, csvPath);
                    string csvText = File.ReadAllText(csvPath, Encoding.UTF8);
                    if (!csvText.Contains("黄沛玲") || !csvText.Contains("已交") || !csvText.Contains("未交")) throw new Exception("csv mismatch");

                    // Confirm _待确认 files are excluded from exported ZIPs
                    string pendingDummyDir = Path.Combine(taskDir, "_待确认");
                    Directory.CreateDirectory(pendingDummyDir);
                    File.WriteAllText(Path.Combine(pendingDummyDir, "待确认_should_skip.txt"), "skip");

                    string zipPath = Path.Combine(scratch, "药学02班-心理测评.zip");
                    Core.BuildZip(taskDir, zipPath);
                    using (ZipArchive z = ZipFile.OpenRead(zipPath))
                        if (z.Entries.Count != 1 || z.Entries[0].FullName != "药学02班-心理测评/20264830222-黄沛玲-心理测评.png") throw new Exception("zip mismatch");

                    // Verify BatchRenameTaskFiles two-pass rename
                    int rn = Core.BatchRenameTaskFiles(roster, taskDir, "{班级}-{学号}-{姓名}", "心理测评");
                    if (rn != 1 || !File.Exists(Path.Combine(taskDir, "药学02班-20264830222-黄沛玲.png")))
                        throw new Exception("batch rename failed: count=" + rn);
                    p1 = Path.Combine(taskDir, "药学02班-20264830222-黄沛玲.png");

                    string lastSaved;
                    if (Core.UnpackZipIntoTask(zipPath, Path.Combine(scratch, "unpack"), roster, "{学号}-{姓名}", "测试", out lastSaved) != 1 || !File.Exists(lastSaved))
                        throw new Exception("unpack failed");

                    string thumbPath = Path.Combine(scratch, "thumbs", "cover.jpg");
                    if (Core.MakeThumb(p1, thumbPath, 140) != thumbPath || !File.Exists(thumbPath)) throw new Exception("thumb failed");

                    string histPath = Path.Combine(scratch, "history.json");
                    Core.AddHistory(histPath, new HistoryEntry { time = "2026-12-20 09:20:00", taskName = "心理测评", summary = "测试", submittedCount = 1, totalCount = 32, missingNames = new[] { "张少博" }, zipPath = zipPath, thumbPath = thumbPath });
                    if (Core.LoadHistory(histPath).Count != 1) throw new Exception("history failed");

                    string fakeRemote = Path.Combine(scratch, "remote.exe");
                    byte[] fakePe = new byte[2048]; fakePe[0] = (byte)'M'; fakePe[1] = (byte)'Z';
                    File.WriteAllBytes(fakeRemote, fakePe);
                    string manifestPath = Path.Combine(scratch, "version.json");
                    Core.SaveJson(manifestPath, new UpdateManifest { version = "9.9.9", exeUrl = Path.Combine(scratch, "missing.exe") + "|" + fakeRemote, notes = "mock" });
                    UpdateResult upd = Core.CheckUpdate(Path.Combine(scratch, "missing.json") + "|" + manifestPath, Core.APP_VERSION, Path.Combine(scratch, "local.exe"));
                    if (!upd.Updated || upd.NewVersion != "9.9.9") throw new Exception("update mirror failover failed: " + upd.Message);

                    // Multi-group & ID-less name extraction checks
                    List<Student> office = Core.ParseRosterLines("王老师\n李主任、张秘书");
                    if (office.Count != 3 || office[0].id != "" || office[2].name != "张秘书") throw new Exception("ParseRosterLines office failed");
                    if (Core.MatchStudent(office, "王老师-值班表.docx") == null || Core.MatchStudent(office, "无关文件.docx") != null)
                        throw new Exception("MatchStudent empty-id guard failed");

                    string exDir = Path.Combine(scratch, "年级办公室-值班表");
                    Directory.CreateDirectory(exDir);
                    File.WriteAllText(Path.Combine(exDir, "20264830101-张三-心得.docx"), "x");
                    File.WriteAllText(Path.Combine(exDir, "李四_统计表.xlsx"), "x");
                    File.WriteAllText(Path.Combine(exDir, "王老师-值班表.docx"), "x");
                    string sugGroup;
                    List<Student> extracted = Core.ExtractPeopleFromPaths(new string[] { exDir }, out sugGroup);
                    if (extracted.Count != 3 || sugGroup != "年级办公室") throw new Exception("ExtractPeopleFromPaths failed: count=" + extracted.Count + " grp=" + sugGroup);

                    string gPath = Path.Combine(scratch, "groups.json");
                    List<GroupProfile> loadedGroups = Core.LoadGroups(gPath, Path.Combine(appDir, "roster.json"), "{学号}-{姓名}-{任务名}");
                    if (loadedGroups.Count != 1 || loadedGroups[0].roster.Count != 32 || !File.Exists(gPath)) throw new Exception("LoadGroups migration failed");

                    // Automated layout bounds verification across 4 window sizes
                    using (MainForm mf = new MainForm())
                    {
                        IntPtr unused = mf.Handle;
                        int[][] sizes = new int[][] { new int[] { 1040, 620 }, new int[] { 1120, 720 }, new int[] { 1920, 1080 }, new int[] { 2560, 1400 } };
                        foreach (int[] sz in sizes)
                        {
                            mf.ClientSize = new System.Drawing.Size(sz[0], sz[1]);
                            List<string> issues = mf.VerifyAllLayoutBounds();
                            if (issues.Count > 0) throw new Exception("Layout overflow at " + sz[0] + "x" + sz[1] + ": " + string.Join("; ", issues.ToArray()));
                        }
                    }

                    // Tiered fuzzy matching & alias remark checks
                    string origAlias = hpl.aliases;
                    hpl.aliases = "沛沛,peipei";
                    if (Core.MatchStudent(roster, "沛沛截图.png") != hpl || Core.MatchStudent(roster, "PeiPei.jpg") != hpl) throw new Exception("fuzzy alias match failed");
                    hpl.aliases = origAlias;
                    if (Core.MatchStudent(roster, "0222-心理.docx") != hpl) throw new Exception("fuzzy 4-digit id suffix failed");
                    if (Core.MatchStudent(roster, "沛玲同学.png") != hpl) throw new Exception("fuzzy given-name suffix failed");
                    if (Core.MatchStudent(roster, "黄佩玲-心得.docx") != hpl) throw new Exception("fuzzy 1-char typo failed");
                    if (Core.MatchStudent(roster, "心理测评汇总.docx") != null || Core.MatchStudent(roster, "momo") != null) throw new Exception("fuzzy false positive");
                    List<Student> aliasParsed = Core.ParseRosterLines("王老师(老王)\n20264830222 黄沛玲 沛沛");
                    if (aliasParsed.Count != 2 || aliasParsed[0].aliases != "老王" || aliasParsed[1].aliases != "沛沛") throw new Exception("ParseRosterLines aliases failed");

                    // Multi-item practice assignment checks (实践2感想 / 实践4感想 / 实践4证明 / 邮箱)
                    NoticeInfo pracNi = Core.ParseNotice("在 12 月 26 号前收集好本班同学实践作业：实践 2 感想和实践 4 感想和证明材料，发邮箱 1732483335@qq.com", "药学02班");
                    if (pracNi.email != "1732483335@qq.com" || pracNi.deadline != "12月26号前" || pracNi.subItemsText != "实践2感想、实践4感想、实践4证明")
                        throw new Exception("practice notice parse failed: " + pracNi.email + "|" + pracNi.deadline + "|" + pracNi.subItemsText);
                    List<string> pSubs = Core.ParseSubItems(pracNi.subItemsText);
                    if (Core.MatchSubItem(pSubs, "张少博-实践2感想.docx", false) != "实践2感想"
                        || Core.MatchSubItem(pSubs, "张少博-实践4感想.docx", false) != "实践4感想"
                        || Core.MatchSubItem(pSubs, "张少博-实践4证明.png", true) != "实践4证明")
                        throw new Exception("MatchSubItem failed");
                    string pDir = Path.Combine(scratch, "实践作业测试");
                    Directory.CreateDirectory(pDir);
                    File.WriteAllText(Path.Combine(pDir, "20264830202-张少博-实践2感想.docx"), "x");
                    File.WriteAllText(Path.Combine(pDir, "20264830222-黄沛玲-实践2感想.docx"), "x");
                    File.WriteAllText(Path.Combine(pDir, "20264830222-黄沛玲-实践4感想.docx"), "x");
                    File.WriteAllText(Path.Combine(pDir, "20264830222-黄沛玲-实践4证明.png"), "x");
                    FolderStatus pSt = Core.ScanFolder(roster, pDir, pSubs);
                    if (pSt.Submitted.Count != 1 || pSt.Partial.Count != 1 || pSt.Missing.Count != 30)
                        throw new Exception("multi-item ScanFolder failed: full=" + pSt.Submitted.Count + " part=" + pSt.Partial.Count + " miss=" + pSt.Missing.Count);
                    if (pSt.MissingSubItemsByStudent["20264830202"].Count != 2) throw new Exception("missing sub-items mismatch");
                    string pCsv = Path.Combine(scratch, "score.csv");
                    Core.ExportCsv(roster, pDir, pCsv, pSubs);
                    string pCsvTxt = File.ReadAllText(pCsv, Encoding.UTF8);
                    if (!pCsvTxt.Contains("实践2感想") || !pCsvTxt.Contains("实践4感想") || !pCsvTxt.Contains("实践4证明") || !pCsvTxt.Contains("完成数") || !pCsvTxt.Contains("1/3") || !pCsvTxt.Contains("全齐"))
                        throw new Exception("multi-item ExportCsv failed");

                    // Noisy OCR cleanup + generic multi-item + UI chrome filter checks
                    NoticeInfo ocrNi = Core.ParseNotice("4 ． 在 12 月 26 号 前 收 集 好 本 班 同 学 实 践 作 业 ： 实 践 2 感 想 和 实 践 4 感 想 和 证 明 材\n料\n6 ． 发 邮 箱 1732483335@qq ． com\n×班实践作业， zip\n实践1 · 4心理健康实践课程打分表又 sx\n实践2方案.wps\n实践2现场照片． d 。 c ×", "药学02班");
                    if (ocrNi.deadline != "12月26号前" || ocrNi.email != "1732483335@qq.com" || ocrNi.subItemsText != "实践2感想、实践4感想、实践4证明" || ocrNi.zipName != "药学02班实践作业" || ocrNi.attachmentsText == null || !ocrNi.attachmentsText.Contains("实践2方案.wps") || !ocrNi.attachmentsText.Contains("实践1-4心理健康实践课程打分表.xlsx") || !ocrNi.attachmentsText.Contains("实践2现场照片.docx"))
                        throw new Exception("ocr notice parse failed: " + ocrNi.deadline + "|" + ocrNi.email + "|" + ocrNi.subItemsText + "|" + ocrNi.zipName + "|" + ocrNi.attachmentsText);
                    string filteredNoise = Core.FilterNoticeNoise("22：03\n5G\n心理委员需要做的事情\n文档结束了\n编辑\n工具");
                    if (filteredNoise != "心理委员需要做的事情")
                        throw new Exception("FilterNoticeNoise failed: " + filteredNoise);

                    NoticeInfo genNi = Core.ParseNotice("通知：请在下周三前收齐本班《安全教育》资料：观看截图、学习心得和承诺书，发至 teacher@usc.edu.cn", "药学02班");
                    if (genNi.taskName != "安全教育" || genNi.deadline != "下周三前" || genNi.subItemsText != "观看截图、学习心得、承诺书" || genNi.email != "teacher@usc.edu.cn")
                        throw new Exception("generic notice parse failed: " + genNi.taskName + "|" + genNi.deadline + "|" + genNi.subItemsText + "|" + genNi.email);
                    List<string> gSubs = Core.ParseSubItems(genNi.subItemsText);
                    if (Core.MatchSubItem(gSubs, "张少博-承诺书.docx", false) != "承诺书" || Core.MatchSubItem(gSubs, "张少博-视频.png", true) != "观看截图")
                        throw new Exception("generic MatchSubItem failed");

                    // AI URL normalization & JSON parsing checks
                    if (Core.NormalizeChatUrl("https://api.deepseek.com") != "https://api.deepseek.com/v1/chat/completions"
                        || Core.NormalizeChatUrl("https://api.siliconflow.cn/v1/") != "https://api.siliconflow.cn/v1/chat/completions"
                        || Core.NormalizeChatUrl("https://x.com/v1/chat/completions") != "https://x.com/v1/chat/completions")
                        throw new Exception("NormalizeChatUrl failed");
                    string aiClean;
                    NoticeInfo aiNi = Core.ParseAiNoticeJson("```json\n{\"cleanText\":\"正文\",\"taskName\":\"实践作业\",\"deadline\":\"12月26号前\",\"subItems\":[\"实践2感想\",\"实践4感想\",\"实践4证明\"],\"template\":\"{学号}-{姓名}-{任务名}\",\"zipName\":\"XXX班实践作业\",\"email\":\"1732483335@qq.com\",\"emailSubject\":\"XXX班材料\",\"requiredFormat\":\"pdf\",\"groupByStudentFolder\":true,\"checklist\":[\"学习PPT\",\"填打分表\"],\"specialNotes\":\"照片露脸\",\"attachments\":[\"XXX班实践作业.zip\",\"实践2方案.wps\"]}\n```", "药学02班", out aiClean);
                    if (aiNi == null || aiClean != "正文" || aiNi.taskName != "实践作业" || aiNi.deadline != "12月26号前" || aiNi.subItemsText != "实践2感想、实践4感想、实践4证明" || aiNi.zipName != "药学02班实践作业" || aiNi.email != "1732483335@qq.com" || aiNi.emailSubject != "药学02班材料" || aiNi.requiredFormat != ".pdf" || !aiNi.groupByStudentFolder || aiNi.checklistText != "学习PPT\n填打分表" || aiNi.specialNotes != "照片露脸" || aiNi.attachmentsText == null || !aiNi.attachmentsText.Contains("药学02班实践作业.zip") || !aiNi.attachmentsText.Contains("实践2方案.wps"))
                        throw new Exception("ParseAiNoticeJson failed");

                    // Per-student folder collection, unnamed ZIP fallback unpack & no-double-nesting BuildZip checks
                    string subZipTask = Path.Combine(scratch, "子目录打包测试");
                    string hplDir = Core.StudentSaveDir(subZipTask, hpl, true);
                    Directory.CreateDirectory(hplDir);
                    File.WriteAllText(Path.Combine(hplDir, "实践2感想.docx"), "ok");
                    File.WriteAllText(Path.Combine(subZipTask, "_task_plan.json"), "{}");
                    FolderStatus sfSt = Core.ScanFolder(roster, subZipTask, pSubs);
                    if (!sfSt.FilesByStudent.ContainsKey("20264830222") || sfSt.Partial.Count != 1)
                        throw new Exception("ScanFolder per-student dir failed");
                    string personalZip = Path.Combine(scratch, "作业包.zip");
                    using (ZipArchive pz = ZipFile.Open(personalZip, ZipArchiveMode.Create, Encoding.UTF8))
                    {
                        ZipArchiveEntry e1 = pz.CreateEntry("实践4感想.docx");
                        using (StreamWriter sw = new StreamWriter(e1.Open())) sw.Write("r4");
                    }
                    string lastU;
                    Core.UnpackZipIntoTask(personalZip, subZipTask, roster, "{学号}-{姓名}-{任务名}", "实践作业", Core.CLASS_NAME, pSubs, true, hpl, out lastU);
                    if (!lastU.Contains("20264830222-黄沛玲" + Path.DirectorySeparatorChar))
                        throw new Exception("UnpackZipIntoTask per-student dir failed: " + lastU);
                    string subZipOut = Path.Combine(scratch, "grouped.zip");
                    Core.BuildZip(subZipTask, subZipOut, roster, true);
                    using (ZipArchive za = ZipFile.OpenRead(subZipOut))
                    {
                        bool hasNested = false, hasPlan = false, hasDouble = false;
                        foreach (ZipArchiveEntry ze in za.Entries)
                        {
                            if (ze.FullName == "grouped/20264830222-黄沛玲/实践2感想.docx") hasNested = true;
                            if (ze.FullName.Contains("20264830222-黄沛玲/20264830222-黄沛玲/")) hasDouble = true;
                            if (ze.FullName.Contains("_task_plan.json")) hasPlan = true;
                        }
                        if (!hasNested || hasPlan || hasDouble) throw new Exception("BuildZip groupByStudentFolder failed: nested=" + hasNested + " plan=" + hasPlan + " double=" + hasDouble);
                    }

                    // BatchRenameTaskFiles preserves per-student subfolder & sub-item tag + CleanEmptyStudentDirs ignores _待确认
                    int renSub = Core.BatchRenameTaskFiles(roster, subZipTask, "{学号}-{姓名}-{任务名}", "实践作业", Core.CLASS_NAME, pSubs);
                    if (renSub < 1 || !File.Exists(Path.Combine(hplDir, "20264830222-黄沛玲-实践2感想.docx")))
                        throw new Exception("BatchRenameTaskFiles subfolder/subItem failed: " + renSub);
                    string emptyStuDir = Path.Combine(subZipTask, "20264830202-张少博");
                    string pendKeepDir = Path.Combine(subZipTask, "_待确认");
                    Directory.CreateDirectory(emptyStuDir); Directory.CreateDirectory(pendKeepDir);
                    Core.CleanEmptyStudentDirs(subZipTask);
                    if (Directory.Exists(emptyStuDir) || !Directory.Exists(pendKeepDir))
                        throw new Exception("CleanEmptyStudentDirs failed");

                    File.WriteAllText(reportPath, "SELFTEST_OK v=" + Core.APP_VERSION + " exeBytes=" + new FileInfo(Application.ExecutablePath).Length + " roster=32 dynamicRules=ok aiApi=ok ocrParse=ok genericNotice=ok multiItem=ok fuzzy=ok groups=ok extract=ok formatUnify=ok notice=ok csv=ok zip=ok rename=ok thumb=ok update=9.9.9 layout=ok", Encoding.UTF8);
                    return 0;
                }
                finally { try { Directory.Delete(scratch, true); } catch { } }
            }
            catch (Exception ex) { File.WriteAllText(reportPath, "SELFTEST_FAIL: " + ex, Encoding.UTF8); return 1; }
        }

        [STAThread]
        static int Main(string[] args)
        {
            if (args.Length >= 2 && args[0] == "--selftest") return RunSelfTest(args[1]);
            if (args.Length >= 3 && args[0] == "--ocr")
            {
                string err;
                string txt = Core.OcrImageFile(args[1], out err);
                if (!string.IsNullOrEmpty(err))
                {
                    File.WriteAllText(args[2], "OCR_FAIL: " + err, Encoding.UTF8);
                    return 1;
                }
                NoticeInfo ni = Core.ParseNotice(txt, Core.CLASS_NAME);
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("OCR_OK");
                sb.AppendLine("taskName=" + ni.taskName);
                sb.AppendLine("deadline=" + ni.deadline);
                sb.AppendLine("subItemsText=" + ni.subItemsText);
                sb.AppendLine("template=" + ni.template);
                sb.AppendLine("zipName=" + ni.zipName);
                sb.AppendLine("email=" + ni.email);
                sb.AppendLine("attachmentsText=" + (ni.attachmentsText ?? "").Replace("\n", " | "));
                sb.AppendLine("---RAW---");
                sb.AppendLine(txt);
                File.WriteAllText(args[2], sb.ToString(), Encoding.UTF8);
                return 0;
            }
            if (args.Length >= 2 && args[0] == "--detect-chat")
            {
                string rPath = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "roster.json");
                List<Student> roster = Core.LoadRoster(rPath);
                Student hit = Core.DetectActiveStudent(roster, IntPtr.Zero);
                File.WriteAllText(args[1], hit != null ? hit.name : "NONE", Encoding.UTF8);
                return hit != null ? 0 : 1;
            }
            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Pharm02Collector_SingleInstance", out createdNew))
            {
                if (!createdNew) { System.Windows.Forms.MessageBox.Show("药学 02 班收图助手已经在运行了。", "提示"); return 0; }
                Native.SetProcessDPIAware();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            return 0;
        }
    }
}
