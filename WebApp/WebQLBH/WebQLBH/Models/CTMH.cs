using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQLBH.Models;
using WebQLBH.Data;
namespace WebQLBH.Models
{
    [Table("CTMH")]
    public class CTMH
    {
        [Display(Name = "Mã đơn mua hàng")]
        public byte MaDMH { get; set; }

        [Display(Name = "Mã sản phẩm")]
        public byte MaSP { get; set; }

        [Required]
        [Display(Name = "Số lượng mua")]
        public int SLM { get; set; } = 1;

        [Required]
        [Column(TypeName = "money")]
        [Display(Name = "Đơn giá mua")]
        public decimal DGM { get; set; } = 0;

        [ForeignKey("MaDMH")]
        public virtual DonMH? DonMH { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham? SanPham { get; set; }
    }
}