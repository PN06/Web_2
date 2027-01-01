using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("DonViTinh")]
    public class DonViTinh
    {
        [Key]
        [Display(Name = "Mã Đơn Vị Tính")]
        public byte MaDV { get; set; }
        
       
        [Required(ErrorMessage = "Tên đơn vị tính không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên Đơn Vị Tính")]
        public string TenDVT { get; set; } = string.Empty;
        

    }
}