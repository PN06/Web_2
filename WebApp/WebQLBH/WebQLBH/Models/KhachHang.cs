using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("KhachHang")]
    public class KhachHang
    {
        [Key]
        [Display(Name = "Mã khách hàng")]
        public byte MaKH { get; set; }

        [Required(ErrorMessage = "Họ khách hàng không được để trống")]
        [StringLength(30)]
        [Display(Name = "Họ khách hàng")]
        public string HoKH { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên khách hàng không được để trống")]
        [StringLength(20)]
        [Display(Name = "Tên khách hàng")]
        public string TenKH { get; set; } = string.Empty;

        [StringLength(15)]
        [Display(Name = "Điện thoại")]
        public string? DienThoai { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [StringLength(150)]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [Required]
        [Display(Name = "Xã/Phường")]
        public byte MaXP { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên đăng nhập")]
        public string TenDN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [StringLength(100)]
        [Display(Name = "Mật khẩu")]
        public string MatKhau { get; set; } = string.Empty;

        [ForeignKey("MaXP")]
        public virtual XaPhuong? XaPhuong { get; set; }
    }
}