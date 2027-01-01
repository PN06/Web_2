using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQLBH.Models;
using WebQLBH.Data;
namespace WebQLBH.Models
{
    [Table("LoaiSP")]
    public class LoaiSP
    {
        [Key]
        [Display(Name = "Mã Loại Sản Phẩm")]
        public byte MaLSP { get; set; }
        

        [Required(ErrorMessage = "Tên loại sản phẩm không được để trống")]
        [StringLength(100)]

        [Display(Name = "Tên Loại Sản Phẩm")]
        public string TenLSP { get; set; } = string.Empty;
        
        public byte MaNSP { get; set; }

        [ForeignKey("MaNSP")]
        public virtual NhomSP? NhomSP { get; set; }
    }
}