using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("NhaCC")]
    public class NhaCC
    {
        [Key]
        [Display(Name = "Mã nhà cung cấp")]
        public byte MaNCC { get; set; }

        [Required(ErrorMessage = "Tên nhà cung cấp không được để trống")]
        [StringLength(100)]
        [Display(Name = "Tên nhà cung cấp")]
        public string TenNCC { get; set; } = string.Empty;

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

        [ForeignKey("MaXP")]
        public virtual XaPhuong? XaPhuong { get; set; }
    }
}