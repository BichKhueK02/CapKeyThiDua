#nullable enable
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
namespace PhanMemThiDua2026
{
    /// <summary>Thông tin liên hệ hỗ trợ: sửa số điện thoại thì chỉ sửa ở đây.</summary>
    internal static class ThongTinLienHe
    {
        public const string DIEN_THOAI = "0975287973";

        public static string NhaPhatTrien =>
            typeof(ThongTinLienHe).Assembly.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? "TrungKien";

        public static string PhienBan =>
            typeof(ThongTinLienHe).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
    }

    /// <summary>Hộp "Hướng dẫn" của màn hình đăng nhập: cách đăng nhập và thông tin liên hệ.</summary>
    [DesignerCategory("Code")]
    internal sealed class Form_HuongDan : Form
    {
        private const int RONG = 400;

        public Form_HuongDan()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Hướng dẫn";
            Font = new Font("Segoe UI", 10F);
            BackColor = Module_GiaoDienCapKhoa.Nen;
            ForeColor = Module_GiaoDienCapKhoa.Chu;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(RONG, 436);

            var dau = new DauTrang("Hướng dẫn", "Đăng nhập và liên hệ hỗ trợ",
                Module_GiaoDienCapKhoa.BieuTuongExe(128)) { Bounds = new Rectangle(0, 0, RONG, 90) };
            var tieuDeDangNhap = TieuDeMuc("Cách đăng nhập", 104);
            var cachDangNhap = new Label
            {
                Bounds = new Rectangle(24, 132, RONG - 48, 88),
                ForeColor = Module_GiaoDienCapKhoa.Chu,
                UseMnemonic = false,
                Text = "1. Nhập mật khẩu của công cụ vào ô mật khẩu.\n" +
                       "2. Bấm biểu tượng con mắt nếu muốn xem lại.\n" +
                       "3. Bấm \"Đăng nhập\" hoặc phím Enter.\n" +
                       "Quên mật khẩu: liên hệ nhà phát triển."
            };
            var tieuDeLienHe = TieuDeMuc("Thông tin liên hệ", 232);
            var the = new TheThongTin { Bounds = new Rectangle(24, 260, RONG - 48, 104) };
            the.Hien(new[]
            {
                ("Phát triển", ThongTinLienHe.NhaPhatTrien),
                ("Điện thoại", ThongTinLienHe.DIEN_THOAI),
                ("Phiên bản", ThongTinLienHe.PhienBan)
            });
            var saoChep = new NutBoGoc("Sao chép số", false) { Bounds = new Rectangle(24, 378, 170, 42), TabIndex = 1 };
            var dong = new NutBoGoc("Đóng", true)
            {
                Bounds = new Rectangle(206, 378, 170, 42),
                TabIndex = 0,
                DialogResult = DialogResult.Cancel
            };
            Controls.AddRange(new Control[] { dau, tieuDeDangNhap, cachDangNhap, tieuDeLienHe, the, saoChep, dong });
            AcceptButton = dong;
            CancelButton = dong;
            ResumeLayout(false);
            PerformLayout();

            saoChep.Click += (_, _) =>
            {
                try
                {
                    Clipboard.SetText(ThongTinLienHe.DIEN_THOAI);
                    saoChep.Text = "✔ Đã sao chép";
                }
                catch (ExternalException ex)   // bộ nhớ tạm đang bị chương trình khác giữ
                {
                    Debug.WriteLine(ex.Message);
                    saoChep.Text = "Chưa chép được";
                }
                saoChep.Invalidate();
            };
        }

        private static Label TieuDeMuc(string chu, int y) => new()
        {
            Bounds = new Rectangle(24, y, RONG - 48, 24),
            Font = new Font("Segoe UI Semibold", 11F),
            ForeColor = Module_GiaoDienCapKhoa.XanhDam,
            Text = chu,
            UseMnemonic = false
        };
    }
}
