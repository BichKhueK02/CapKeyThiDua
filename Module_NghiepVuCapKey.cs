#nullable enable
using System.Diagnostics;
namespace PhanMemThiDua2026
{
    /// <summary>
    /// Nghiệp vụ cấp khóa (không giao diện).
    /// KHO KHÓA GỐC được NHÚNG SẴN trong exe, khóa bằng mật khẩu cố định của công cụ (không cho đổi)
    /// => công cụ chỉ là một tệp duy nhất.
    /// </summary>
    internal static class Module_NghiepVuCapKey
    {
        public const string LOI_KHOA_GOC = "Khóa gốc trong công cụ không đúng. Hãy đóng gói lại.";

        /// <summary>
        /// Đối chiếu khóa gốc với dấu kiểm tra nhúng trong exe. Tính chậm (PBKDF2) nên chạy nền sau khi đăng nhập;
        /// chưa đạt thì KHÔNG được cấp khóa.
        /// </summary>
        public static bool LaKhoaGocDung(BoKhoaGoc khoa) => Module_DinhDangKhoa.LaDungKhoaGoc(khoa) == true;

        /// <summary>Mở kho nhúng bằng mật khẩu. Sai mật khẩu thì ném lỗi. Sau đó phải gọi LaKhoaGocDung.</summary>
        public static BoKhoaGoc DangNhap(string matKhau)
        {
            using Stream s = typeof(Module_NghiepVuCapKey).Assembly.GetManifestResourceStream(Module_DinhDangKhoa.TEN_TEP_KHO)
                             ?? throw new InvalidOperationException("Bản công cụ này không có khóa gốc. Hãy đóng gói lại.");
            using var r = new StreamReader(s);
            try { return Module_DinhDangKhoa.MoKho(r.ReadToEnd(), matKhau); }
            catch (InvalidDataException) { throw new InvalidDataException("Sai mật khẩu."); }
        }

        /// <summary>Tạo PhanMemThiDua2026.pmtdkey cho máy trong tệp yêu cầu, đặt ngay trong thư mục đã cho. Trả đường dẫn.</summary>
        public static string CapKhoa(BoKhoaGoc khoa, DeNghiCapKey deNghi, string thuMuc)
        {
            string tepLuu = Path.Combine(thuMuc, Module_DinhDangKhoa.TEN_TEP_KHOA);
            // Không bao giờ ghi đè tệp khóa gốc, kể cả cùng khóa: đó thường là bản gốc đang cất giữ
            if (File.Exists(tepLuu) && Module_DinhDangKhoa.LaKhoaTho(Module_DinhDangKhoa.DocTepVanBan(tepLuu)))
                throw new IOException("Thư mục này đang chứa tệp KHÓA GỐC trùng tên, không được ghi đè.\n" +
                                      "Hãy chuyển tệp yêu cầu sang thư mục khác.");
            Module_DinhDangKhoa.GhiNguyenTu(tepLuu,
                Module_DinhDangKhoa.TaoKey(khoa, Convert.FromBase64String(deNghi.VanTay), deNghi.TenMay));
            return tepLuu;
        }

        /// <summary>
        /// Chế độ tự động (phần mềm thi đua gọi): đọc yêu cầu trong Database\KhoaBaoMat của thư mục phần mềm, cấp khóa vào
        /// Database\KhoaBaoMat và Database Backup\KhoaBaoMat rồi xóa tệp yêu cầu. Trả null nếu xong, hoặc thông báo lỗi.
        /// Chỉ ghi đúng 2 tệp tên cố định + xóa tệp yêu cầu; khóa chỉ mở được trên máy ghi trong yêu cầu.
        /// </summary>
        public static string? CapKhoaTuDong(BoKhoaGoc khoa, string thuMucPhanMem)
        {
            try
            {
                string goc = Path.GetFullPath(thuMucPhanMem);
                string thuMucYeuCau = Path.Combine(goc, Module_DinhDangKhoa.TEN_THU_MUC_DATABASE, Module_DinhDangKhoa.TEN_THU_MUC_KHOA);
                string tepYeuCau = Path.Combine(thuMucYeuCau, Module_DinhDangKhoa.TEN_TEP_DE_NGHI);
                if (!File.Exists(tepYeuCau))
                    return "Không thấy tệp yêu cầu " + Module_DinhDangKhoa.TEN_TEP_DE_NGHI + " trong:\n" + thuMucYeuCau;
                DeNghiCapKey dn = Module_DinhDangKhoa.DocDeNghi(Module_DinhDangKhoa.DocTepVanBan(tepYeuCau));
                string noiDung = Module_DinhDangKhoa.TaoKey(khoa, Convert.FromBase64String(dn.VanTay), dn.TenMay);
                foreach (string thuMucDich in new[]
                {
                    thuMucYeuCau,
                    Path.Combine(goc, Module_DinhDangKhoa.TEN_THU_MUC_DATABASE_BACKUP, Module_DinhDangKhoa.TEN_THU_MUC_KHOA)
                })
                    Module_DinhDangKhoa.GhiNguyenTu(Path.Combine(thuMucDich, Module_DinhDangKhoa.TEN_TEP_KHOA), noiDung);
                XoaTepDeNghi(tepYeuCau, Path.Combine(thuMucYeuCau, Module_DinhDangKhoa.TEN_TEP_KHOA));
                return null;
            }
            catch (Exception ex) { return "Không cấp được khóa: " + ex.Message; }
        }

        /// <summary>Dọn tệp yêu cầu đã cấp khóa xong. false = không xóa được (vd. USB chống ghi), khóa vẫn đã tạo.</summary>
        public static bool XoaTepDeNghi(string tepDeNghi, string tepKhoaVuaTao)
        {
            // Tệp yêu cầu bị đặt trùng tên tệp khóa thì đã được thay bằng khóa: không được xóa
            if (string.Equals(Path.GetFullPath(tepDeNghi), Path.GetFullPath(tepKhoaVuaTao), StringComparison.OrdinalIgnoreCase))
                return true;
            try
            {
                Module_DinhDangKhoa.BoChiDoc(tepDeNghi);
                File.Delete(tepDeNghi);
                return true;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Debug.WriteLine("Không xóa được tệp yêu cầu: " + ex.Message);
                return false;
            }
        }
    }
}
