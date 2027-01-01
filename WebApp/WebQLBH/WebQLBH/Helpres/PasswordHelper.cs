using Microsoft.AspNetCore.Identity;

namespace WebQLBH.Helpers
{
    public static class PasswordHelper
    {
        private static readonly PasswordHasher<object> _hasher = new();
        private static readonly object _user = new();

        // Chuỗi băm của PasswordHasher (V3) luôn dài 84 ký tự và bắt đầu bằng "AQAAAA"
        public static bool DaMaHoa(string matKhau) =>
            matKhau.Length == 84 && matKhau.StartsWith("AQAAAA", StringComparison.Ordinal);

        public static string MaHoa(string matKhau) => _hasher.HashPassword(_user, matKhau);

        public static bool KiemTra(string matKhauLuu, string matKhauNhap)
        {
            // Tài khoản cũ chưa được mã hóa
            if (!DaMaHoa(matKhauLuu)) return matKhauLuu == matKhauNhap;

            return _hasher.VerifyHashedPassword(_user, matKhauLuu, matKhauNhap) != PasswordVerificationResult.Failed;
        }
    }
}
