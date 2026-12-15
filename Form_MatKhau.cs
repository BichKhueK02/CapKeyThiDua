#nullable enable
using System.ComponentModel;
namespace PhanMemThiDua2026
{
    /// <summary>Hộp đăng nhập: kiểm tra mật khẩu ngay trong hộp, sai thì báo và cho nhập tiếp.</summary>
    [DesignerCategory("Code")]
    internal sealed class Form_MatKhau : Form
    {
        private const int RONG = 360;
        private readonly OMatKhau _o1;
        private readonly Label _loi;
        private readonly NutBoGoc _dongY;
        private readonly NutBoGoc _huongDan;
        private readonly Func<string, string?> _kiemTra;

        /// <param name="kiemTra">Trả thông báo lỗi, hoặc null khi mật khẩu đúng. Được gọi trên luồng nền.</param>
        public Form_MatKhau(Func<string, string?> kiemTra)
        {
            _kiemTra = kiemTra;
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Cấp khóa - PhanMemThiDua2026";
            Font = new Font("Segoe UI", 10.5F);
            BackColor = Module_GiaoDienCapKhoa.Nen;
            ForeColor = Module_GiaoDienCapKhoa.Chu;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(RONG, 336);
            try { if (Environment.ProcessPath is string exe) Icon = Icon.ExtractAssociatedIcon(exe); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }

            var dau = new DauTrang("Đăng nhập", "Công cụ cấp khóa bảo mật",
                Module_GiaoDienCapKhoa.BieuTuongExe(128)) { Bounds = new Rectangle(0, 0, RONG, 90) };
            var nhan = new Label
            {
                Bounds = new Rectangle(24, 104, RONG - 48, 24),
                ForeColor = Module_GiaoDienCapKhoa.ChuPhu,
                Font = new Font("Segoe UI", 9.5F),
                Text = "Nhập mật khẩu để sử dụng:",
                UseMnemonic = false
            };
            // Ô rộng hơn nút 3px mỗi bên vì chừa chỗ cho quầng sáng, nhờ vậy viền thẳng hàng với nút
            _o1 = new OMatKhau
            {
                Bounds = new Rectangle(21, 130, RONG - 42, 52),
                Font = new Font("Segoe UI", 11.5F),
                TabIndex = 0
            };
            _loi = new Label
            {
                Bounds = new Rectangle(24, 184, RONG - 48, 38),
                ForeColor = Module_GiaoDienCapKhoa.Do,
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true
            };
            _dongY = new NutBoGoc("Đăng nhập", true)
            {
                Bounds = new Rectangle(24, 224, RONG - 48, 44),
                TabIndex = 1
            };
            _huongDan = new NutBoGoc("Hướng dẫn", false)
            {
                Bounds = new Rectangle(24, 278, RONG - 48, 40),
                TabIndex = 2
            };
            Controls.AddRange(new Control[] { dau, nhan, _o1, _loi, _dongY, _huongDan });
            AcceptButton = _dongY;
            ResumeLayout(false);
            PerformLayout();

            _dongY.Click += (_, _) => XacNhan();
            _huongDan.Click += (_, _) =>
            {
                using (var hop = new Form_HuongDan()) hop.ShowDialog(this);
                _o1.ChonHet();
            };
        }

        /// <summary>Kiểm tra mật khẩu trên luồng nền để cửa sổ không bị đứng.</summary>
        private async void XacNhan()
        {
            string matKhau = _o1.MatKhau;
            _loi.Text = "";
            _o1.Loi = false;
            DatDangKiemTra(true);
            string? loi;
            try { loi = await Task.Run(() => _kiemTra(matKhau)); }
            catch (Exception ex) { loi = ex.Message; }
            if (IsDisposed || !Visible) return;   // người dùng đã đóng cửa sổ trong lúc chờ
            if (loi == null) { DialogResult = DialogResult.OK; return; }
            DatDangKiemTra(false);
            _loi.Text = loi;
            _o1.Loi = true;
            _o1.ChonHet();
        }

        private void DatDangKiemTra(bool dang)
        {
            _o1.ChiDoc = dang;
            _dongY.Enabled = !dang;   // nút bị khóa thì phím Enter cũng không gửi lần nữa
            _huongDan.Enabled = !dang;
            _dongY.Text = dang ? "Đang kiểm tra..." : "Đăng nhập";
            UseWaitCursor = dang;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Activate();
            _o1.ChonHet();
        }
    }
}
