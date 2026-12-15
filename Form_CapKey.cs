#nullable enable
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Cửa sổ cấp khóa (mở sau khi đăng nhập): Nạp yêu cầu → Tạo khóa. Khóa được lưu ngay trong thư mục chứa tệp yêu cầu,
    /// tạo xong thì tệp yêu cầu được xóa. Khóa gốc nhúng sẵn trong exe (xem Module_NghiepVuCapKey).
    /// </summary>
    [DesignerCategory("Code")]
    internal sealed class Form_CapKey : Form
    {
        private const string LIEN_HE = ThongTinLienHe.DIEN_THOAI;
        private readonly BoKhoaGoc _khoaGoc;
        private DeNghiCapKey? _deNghi;
        private string? _tepDeNghi;
        private readonly TheThongTin _the;
        private readonly NutBoGoc _nutNap;
        private readonly NutBoGoc _nutTao;
        private readonly Label _trangThai;
        private readonly Task<bool> _kiemTraKhoa;
        private bool _khoaDung;      // chỉ true sau khi khóa gốc đối chiếu đạt
        private string? _loiKhoa;

        public Form_CapKey(BoKhoaGoc khoaGoc)
        {
            _khoaGoc = khoaGoc;
            // Đối chiếu khóa gốc song song với lúc dựng cửa sổ, để vào form ngay
            _kiemTraKhoa = Task.Run(() => Module_NghiepVuCapKey.LaKhoaGocDung(khoaGoc));
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Text = "Cấp khóa - PhanMemThiDua2026";
            Font = new Font("Segoe UI", 9.75F);
            BackColor = Module_GiaoDienCapKhoa.Nen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(460, 468);
            AllowDrop = true;
            try { if (Environment.ProcessPath is string exe) Icon = Icon.ExtractAssociatedIcon(exe); }
            catch (Exception ex) { Debug.WriteLine(ex.Message); }

            var dau = new DauTrang("Cấp khóa bảo mật", "Phần mềm Thi đua - Khen thưởng 2026",
                Module_GiaoDienCapKhoa.BieuTuongExe(128)) { Bounds = new Rectangle(0, 0, 460, 96) };
            _the = new TheThongTin { Bounds = new Rectangle(24, 116, 412, 150) };
            _nutNap = new NutBoGoc("Nạp yêu cầu", false) { Bounds = new Rectangle(24, 284, 200, 48), TabIndex = 0 };
            _nutTao = new NutBoGoc("Tạo khóa", true) { Bounds = new Rectangle(236, 284, 200, 48), TabIndex = 1 };
            _trangThai = new Label
            {
                Bounds = new Rectangle(24, 342, 412, 52),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true,
                UseMnemonic = false
            };
            var lienKetHuongDan = new LinkLabel
            {
                Bounds = new Rectangle(24, 400, 412, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "Hướng dẫn và liên hệ hỗ trợ",
                LinkColor = Module_GiaoDienCapKhoa.XanhDam,
                ActiveLinkColor = Module_GiaoDienCapKhoa.XanhSam,
                TabIndex = 2
            };
            var chanTrang = new Label
            {
                Bounds = new Rectangle(0, 434, 460, 24),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Module_GiaoDienCapKhoa.ChuPhu,
                Font = new Font("Segoe UI", 8.5F),
                Text = ThongTinChanTrang()
            };
            Controls.AddRange(new Control[]
            {
                dau, _the, _nutNap, _nutTao, _trangThai, lienKetHuongDan, chanTrang
            });
            ResumeLayout(false);
            PerformLayout();
            BoYeuCau();

            _nutNap.Click += (_, _) => Chay(ChonTepYeuCau);
            _nutTao.Click += (_, _) => Chay(TaoKhoa);
            lienKetHuongDan.LinkClicked += (_, _) => HienHuongDan();
            DragEnter += (_, e) => e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true
                ? DragDropEffects.Copy : DragDropEffects.None;
            DragDrop += (_, e) =>
            {
                if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } ds) Chay(() => NapYeuCau(ds[0]));
            };
        }

        /// <summary>Tên nhà phát triển và phiên bản đọc từ thông tin phát hành trong .csproj.</summary>
        private static string ThongTinChanTrang()
        {
            var asm = typeof(Form_CapKey).Assembly;
            string congTy = asm.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? "TrungKien";
            string phienBan = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "";
            return $"{congTy}  •  Liên hệ: {LIEN_HE}  •  Phiên bản {phienBan}";
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Activate();   // hộp đăng nhập vừa đóng: kéo cửa sổ này lên trước
            try
            {
                _khoaDung = await _kiemTraKhoa;
                if (!_khoaDung) _loiKhoa = Module_NghiepVuCapKey.LOI_KHOA_GOC;
            }
            catch (Exception ex) { _loiKhoa = ex.Message; }
            if (IsDisposed) return;
            CapNhatNutTao();
            if (_loiKhoa != null) BaoTrangThai(_loiKhoa, Module_GiaoDienCapKhoa.Do);
        }

        private void CapNhatNutTao() => _nutTao.Enabled = _khoaDung && _deNghi != null;

        private void Chay(Action viec)
        {
            try { viec(); }
            catch (Exception ex) { BaoTrangThai(ex.Message, Module_GiaoDienCapKhoa.Do); }
            finally { Cursor = Cursors.Default; }
        }

        private void BaoTrangThai(string chu, Color mau)
        {
            _trangThai.ForeColor = mau;
            _trangThai.Text = chu;
        }

        // ===================== NẠP YÊU CẦU =====================
        private void ChonTepYeuCau()
        {
            using var mo = new OpenFileDialog
            {
                Title = "Chọn tệp yêu cầu cấp khóa",
                Filter = "Yêu cầu cấp khóa (*" + Module_DinhDangKhoa.DUOI_TEP_DE_NGHI + ")|*" + Module_DinhDangKhoa.DUOI_TEP_DE_NGHI
            };
            if (mo.ShowDialog(this) == DialogResult.OK) NapYeuCau(mo.FileName);
        }

        /// <summary>Trở về trạng thái chưa có yêu cầu.</summary>
        private void BoYeuCau()
        {
            _deNghi = null;
            _tepDeNghi = null;
            _the.HienGoiY("Chưa có yêu cầu cấp khóa",
                "Bấm \"Nạp yêu cầu\" hoặc kéo tệp " + Module_DinhDangKhoa.TEN_TEP_DE_NGHI + " vào đây");
            CapNhatNutTao();
        }

        private void NapYeuCau(string tep)
        {
            // Nạp tệp lỗi thì bỏ luôn yêu cầu cũ, tránh tạo nhầm khóa cho máy trước đó
            BoYeuCau();
            BaoTrangThai(_loiKhoa ?? "", Module_GiaoDienCapKhoa.Do);
            DeNghiCapKey dn = Module_DinhDangKhoa.DocDeNghi(Module_DinhDangKhoa.DocTepVanBan(tep));
            _the.Hien(new[]
            {
                ("Tên máy", dn.TenMay),
                ("Mã máy", Module_MaMay.MaHienThi(Convert.FromBase64String(dn.VanTay))),
                ("Tài khoản", dn.TaiKhoan),
                ("Tạo lúc", dn.TaoLuc),
                ("Phiên bản", dn.PhienBan)
            });
            _deNghi = dn;
            _tepDeNghi = Path.GetFullPath(tep);
            CapNhatNutTao();
            _nutTao.Focus();
        }

        // ===================== TẠO KHÓA =====================
        private void TaoKhoa()
        {
            if (!_khoaDung || _deNghi is not DeNghiCapKey dn || _tepDeNghi is not string tepDeNghi) return;
            Cursor = Cursors.WaitCursor;
            string tep = Module_NghiepVuCapKey.CapKhoa(_khoaGoc, dn, Path.GetDirectoryName(tepDeNghi)!);
            bool daDon = Module_NghiepVuCapKey.XoaTepDeNghi(tepDeNghi, tep);
            Cursor = Cursors.Default;
            BoYeuCau();
            BaoTrangThai($"✔ Đã tạo khóa cho máy \"{dn.TenMay}\"", Module_GiaoDienCapKhoa.XanhDam);
            MessageBox.Show(this, $"Đã tạo khóa cho máy \"{dn.TenMay}\".\n\nTệp khóa:\n{tep}\n\n" +
                    (daDon ? "Tệp yêu cầu đã được dọn." : "Không xóa được tệp yêu cầu, có thể xóa tay."),
                "Tạo khóa thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ===================== HƯỚNG DẪN =====================
        private void HienHuongDan() => MessageBox.Show(this,
            "CÁCH CẤP KHÓA\n" +
            "1. Trên máy cần cấp, mở phần mềm thi đua, bấm \"Tạo yêu cầu\" để có tệp " +
            Module_DinhDangKhoa.TEN_TEP_DE_NGHI + ".\n" +
            "2. Tại đây bấm \"Nạp yêu cầu\", chọn tệp đó, rồi bấm \"Tạo khóa\".\n" +
            "3. Gửi tệp " + Module_DinhDangKhoa.TEN_TEP_KHOA + " (nằm cùng thư mục với tệp yêu cầu) cho máy đó.\n" +
            "4. Trên máy đó bấm \"Chọn tệp khóa\" và chọn tệp vừa nhận.\n\n" +
            "LIÊN HỆ HỖ TRỢ\n" +
            "Nhà phát triển: TrungKien\n" +
            "Điện thoại: " + LIEN_HE,
            "Hướng dẫn " + Module_DinhDangKhoa.TEN_EXE_CAP_KEY, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
