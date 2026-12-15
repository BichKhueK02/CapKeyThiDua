#nullable enable
using System.ComponentModel;
using System.Drawing.Drawing2D;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Ô nhập mật khẩu bo góc: ổ khóa bên trái, ô nhập ở giữa, nút con mắt hiện/ẩn bên phải.
    /// Viền đổi màu khi rê chuột, đang nhập và khi báo lỗi.
    /// </summary>
    [DesignerCategory("Code")]
    internal sealed class OMatKhau : Control
    {
        private static readonly Color VienThuong = Color.FromArgb(203, 213, 225);
        private static readonly Color VienRe = Color.FromArgb(148, 163, 184);

        private readonly TextBox _nhap;
        private readonly NutConMat _mat;
        private bool _loi;
        private bool _reChuot;

        public OMatKhau()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);   // con trỏ nhảy thẳng vào ô nhập bên trong
            Cursor = Cursors.IBeam;
            _nhap = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                ForeColor = Module_GiaoDienCapKhoa.Chu,
                UseSystemPasswordChar = true,
                PlaceholderText = "Mật khẩu",
                AccessibleName = "Mật khẩu"
            };
            _mat = new NutConMat { BackColor = Color.White };
            Controls.AddRange(new Control[] { _nhap, _mat });

            _nhap.TextChanged += (_, _) => Loi = false;
            _nhap.GotFocus += (_, _) => Invalidate();
            _nhap.LostFocus += (_, _) => Invalidate();
            _nhap.MouseEnter += (_, _) => CapNhatReChuot();
            _nhap.MouseLeave += (_, _) => CapNhatReChuot();
            _mat.MouseEnter += (_, _) => CapNhatReChuot();
            _mat.MouseLeave += (_, _) => CapNhatReChuot();
            _mat.Click += (_, _) =>
            {
                _nhap.UseSystemPasswordChar = !_nhap.UseSystemPasswordChar;
                _mat.DangHien = !_nhap.UseSystemPasswordChar;
                _nhap.Focus();
            };
        }

        /// <summary>Mật khẩu đang nhập.</summary>
        public string MatKhau => _nhap.Text;

        /// <summary>true = tạm không cho sửa (đang kiểm tra mật khẩu), nền vẫn trắng.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ChiDoc
        {
            get => _nhap.ReadOnly;
            set => _nhap.ReadOnly = value;
        }

        /// <summary>true = viền đỏ báo sai. Tự tắt khi người dùng sửa nội dung.</summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Loi
        {
            get => _loi;
            set
            {
                if (_loi == value) return;
                _loi = value;
                Invalidate();
            }
        }

        /// <summary>Đưa con trỏ vào ô và bôi đen toàn bộ để gõ lại ngay.</summary>
        public void ChonHet()
        {
            _nhap.Focus();
            _nhap.SelectAll();
        }

        private void CapNhatReChuot()
        {
            bool re = ClientRectangle.Contains(PointToClient(MousePosition));
            if (re == _reChuot) return;
            _reChuot = re;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); CapNhatReChuot(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); CapNhatReChuot(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); _nhap.Focus(); }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            float k = DeviceDpi / 96f;
            int trai = (int)(44 * k);
            int le = (int)(6 * k);
            int coMat = Math.Max(0, Height - 2 * le);
            _mat.Bounds = new Rectangle(Width - coMat - le, le, coMat, coMat);
            int cao = _nhap.PreferredHeight;
            _nhap.Bounds = new Rectangle(trai, (Height - cao) / 2, Math.Max(0, _mat.Left - trai - le), cao);
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            PerformLayout();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            float k = DeviceDpi / 96f;
            g.Clear(Parent?.BackColor ?? Module_GiaoDienCapKhoa.Nen);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool dangNhap = _nhap.Focused;
            Color nhan = _loi ? Module_GiaoDienCapKhoa.Do : Module_GiaoDienCapKhoa.Xanh;
            Color vien = _loi || dangNhap ? nhan : _reChuot ? VienRe : VienThuong;

            // Chừa 3px quanh khung cho quầng sáng khi đang nhập
            var khung = new RectangleF(3 * k, 3 * k, Width - 6 * k - 1, Height - 6 * k - 1);
            using (var duong = Module_GiaoDienCapKhoa.BoGoc(khung, 12 * k))
            {
                if (dangNhap)
                {
                    using var quang = new Pen(Color.FromArgb(55, nhan), 5f * k);
                    g.DrawPath(quang, duong);
                }
                g.FillPath(Brushes.White, duong);
                using var but = new Pen(vien, (dangNhap || _loi ? 1.8f : 1.3f) * k);
                g.DrawPath(but, duong);
            }
            VeOKhoa(g, k, _loi || dangNhap ? nhan : VienRe);
        }

        private void VeOKhoa(Graphics g, float k, Color mau)
        {
            float x = 18 * k;
            float y = Height / 2f - 9 * k;
            using var but = new Pen(mau, 1.8f * k);
            g.DrawArc(but, x + 3 * k, y, 10 * k, 11 * k, 180, 180);
            g.DrawLine(but, x + 3 * k, y + 5.5f * k, x + 3 * k, y + 8 * k);
            g.DrawLine(but, x + 13 * k, y + 5.5f * k, x + 13 * k, y + 8 * k);
            using var than = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(x, y + 8 * k, 16 * k, 11 * k), 3 * k);
            using var to = new SolidBrush(mau);
            g.FillPath(to, than);
        }

        /// <summary>Nút con mắt: bấm để hiện/ẩn mật khẩu, không giành con trỏ của ô nhập.</summary>
        [DesignerCategory("Code")]
        private sealed class NutConMat : Control
        {
            private bool _reChuot;
            private bool _dangHien;

            public NutConMat()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                         | ControlStyles.ResizeRedraw, true);
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
                Cursor = Cursors.Hand;
                AccessibleRole = AccessibleRole.PushButton;
                AccessibleName = "Hiện mật khẩu";
            }

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool DangHien
            {
                get => _dangHien;
                set
                {
                    _dangHien = value;
                    AccessibleName = value ? "Ẩn mật khẩu" : "Hiện mật khẩu";
                    Invalidate();
                }
            }

            protected override void OnMouseEnter(EventArgs e) { _reChuot = true; Invalidate(); base.OnMouseEnter(e); }
            protected override void OnMouseLeave(EventArgs e) { _reChuot = false; Invalidate(); base.OnMouseLeave(e); }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                float k = DeviceDpi / 96f;
                g.Clear(BackColor);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                if (_reChuot)
                {
                    using var duong = Module_GiaoDienCapKhoa.BoGoc(new RectangleF(0, 0, Width - 1, Height - 1), 8 * k);
                    using var nen = new SolidBrush(Module_GiaoDienCapKhoa.XanhNhat);
                    g.FillPath(nen, duong);
                }
                Color mau = _reChuot || _dangHien ? Module_GiaoDienCapKhoa.XanhDam : Module_GiaoDienCapKhoa.ChuPhu;
                float cx = Width / 2f;
                float cy = Height / 2f;
                using var but = new Pen(mau, 1.6f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                using var mat = new GraphicsPath();
                mat.AddBezier(cx - 10 * k, cy, cx - 5 * k, cy - 8 * k, cx + 5 * k, cy - 8 * k, cx + 10 * k, cy);
                mat.AddBezier(cx + 10 * k, cy, cx + 5 * k, cy + 8 * k, cx - 5 * k, cy + 8 * k, cx - 10 * k, cy);
                g.DrawPath(but, mat);
                using (var to = new SolidBrush(mau))
                    g.FillEllipse(to, cx - 2.8f * k, cy - 2.8f * k, 5.6f * k, 5.6f * k);
                // Đang hiện mật khẩu: gạch chéo qua mắt (bấm nữa để ẩn)
                if (_dangHien) g.DrawLine(but, cx - 8 * k, cy + 8 * k, cx + 8 * k, cy - 8 * k);
            }
        }
    }
}
