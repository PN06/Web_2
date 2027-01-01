using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("Voucher")]
    public class Voucher
    {
        [Key]
        public int MaVoucher { get; set; }

        [Required(ErrorMessage = "Mã code không được để trống")]
        [StringLength(30)]
        [Display(Name = "Mã Voucher")]
        public string MaCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên voucher không được để trống")]
        [StringLength(100)]
        [Display(Name = "Tên Chương Trình")]
        public string TenVoucher { get; set; } = string.Empty;

        [Range(1, 90, ErrorMessage = "Phần trăm giảm từ 1% đến 90%")]
        [Display(Name = "Giảm (%)")]
        public int PhanTramGiam { get; set; }

        [Display(Name = "Ngày Bắt Đầu")]
        public DateTime NgayBatDau { get; set; } = DateTime.Today;

        [Display(Name = "Ngày Kết Thúc")]
        public DateTime NgayKetThuc { get; set; } = DateTime.Today.AddDays(30);

        [Display(Name = "Kích Hoạt")]
        public bool TrangThai { get; set; } = true;

        // NULL = áp dụng cho tất cả sản phẩm
        [Display(Name = "Áp Dụng Cho Sản Phẩm")]
        public byte? MaSP { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham? SanPham { get; set; }
    }
}
