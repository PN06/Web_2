using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQLBH.Models;
using WebQLBH.Data;
namespace WebQLBH.Models
{
    [Table("CTBH")]
    public class CTBH
    {
        [Display(Name = "Mã đơn bán hàng")]
        public byte MaDBH { get; set; }

        [Display(Name = "Mã sản phẩm")]
        public byte MaSP { get; set; }

        [Required]
        [Display(Name = "Số lượng bán")]
        public int SLB { get; set; } = 1;

        [Required]
        [Column(TypeName = "money")]
        [Display(Name = "Đơn giá bán")]
        public decimal DGB { get; set; } = 0;

        [ForeignKey("MaDBH")]
        public virtual DonBH? DonBH { get; set; }

        [ForeignKey("MaSP")]
        public virtual SanPham? SanPham { get; set; }
    }
}