#nullable enable
namespace PhanMemThiDua2026
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            // Phải nhập đúng mật khẩu mới vào được cửa sổ cấp khóa
            BoKhoaGoc? khoaGoc = null;   // có giá trị sau khi đăng nhập đúng
            using (var dangNhap = new Form_MatKhau(matKhau =>
            {
                try { khoaGoc = Module_NghiepVuCapKey.DangNhap(matKhau); return null; }
                catch (Exception ex) { return ex.Message; }
            }))
            {
                if (dangNhap.ShowDialog() != DialogResult.OK || khoaGoc == null) return 1;
            }
            // Do phần mềm thi đua mở (--tu-dong <thư mục phần mềm>): cấp khóa luôn rồi đóng, không hiện cửa sổ cấp khóa
            if (args.Length >= 2 && args[0] == Module_DinhDangKhoa.THAM_SO_TU_DONG)
            {
                string? loi;
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    // Đối chiếu khóa gốc (PBKDF2, chậm) xong mới được cấp
                    loi = Module_NghiepVuCapKey.LaKhoaGocDung(khoaGoc)
                        ? Module_NghiepVuCapKey.CapKhoaTuDong(khoaGoc, args[1])
                        : Module_NghiepVuCapKey.LOI_KHOA_GOC;
                }
                finally { Cursor.Current = Cursors.Default; }
                if (loi != null)
                    MessageBox.Show(loi, "Cấp khóa - PhanMemThiDua2026", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return loi == null ? 0 : 1;
            }
            Application.Run(new Form_CapKey(khoaGoc));
            return 0;
        }
    }
}
