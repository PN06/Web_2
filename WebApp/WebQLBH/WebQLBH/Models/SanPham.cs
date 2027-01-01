using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Required]
        [Key]
        [Display(Name = "Mã Sản Phẩm")]
        public byte MaSP { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(40)]
        [Display(Name = "Tên Sản Phẩm")]
        public string TenSP { get; set; } = string.Empty;

        [Column(TypeName = "money")]
        [Display(Name = "Đơn Giá")]
        public decimal DonGia { get; set; }

        [StringLength(100)]
        [Display(Name = "Ảnh Đại Diện")]
        public string? AnhDD { get; set; }

        [StringLength(100)]
        [Display(Name = "Mô Tả Thông Tin")]
        public string? MoTaTT { get; set; }

        [Display(Name = "Thông Tin Chi Tiết")]
        public string? ThongTinCT { get; set; }

        public bool TrangThai { get; set; } = true;

        public byte MaNSP { get; set; }
        public byte MaLSP { get; set; }
        public byte MaDV { get; set; }

        [ForeignKey("MaNSP")]
        public virtual NhomSP? NhomSP { get; set; }

        [ForeignKey("MaLSP")]
        public virtual LoaiSP? LoaiSP { get; set; }

        [ForeignKey("MaDV")]
        public virtual DonViTinh? DonViTinh { get; set; }
    }
}
