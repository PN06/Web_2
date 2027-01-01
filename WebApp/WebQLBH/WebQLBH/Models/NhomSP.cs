using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebQLBH.Models;
using WebQLBH.Data;
namespace WebQLBH.Models
{
    public class NhomSP
    {
        [Key]
        [Required(ErrorMessage = "Mã nhóm sản phẩm không được để trống")]
        [Display(Name = "Mã Nhóm Sản Phẩm")]
        public byte MaNSP { get; set; }

        [Required(ErrorMessage = "Tên nhóm sản phẩm không được để trống")]
        [Display(Name = "Tên Nhóm Sản Phẩm")]
        public string TenNSP { get; set; } = string.Empty;
    }
}