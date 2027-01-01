using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        [Display(Name = "Mã nhân viên")]
        public byte MaNV { get; set; }

        [Required(ErrorMessage = "Họ nhân viên không được để trống")]
        [StringLength(30)]
        [Display(Name = "Họ nhân viên")]
        public string HoNV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên nhân viên không được để trống")]
        [StringLength(20)]
        [Display(Name = "Tên nhân viên")]
        public string TenNV { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Điện thoại")]
        public string? DienThoai { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên đăng nhập")]
        public string TenDN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [StringLength(100)]
        [Display(Name = "Mật khẩu")]
        public string MatKhau { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Ảnh đại diện")]
        public string? AnhNV { get; set; }

        [Required]
        [Display(Name = "Phòng ban")]
        public byte MaPB { get; set; }

        [ForeignKey("MaPB")]
        public virtual PhongBan? PhongBan { get; set; }

        public virtual ICollection<PhanQuyen>? PhanQuyens { get; set; }
    }
}