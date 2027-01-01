using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("XaPhuong")]
    public class XaPhuong
    {
        [Key]
        [Display(Name = "Mã xã/phường")]
        public byte MaXP { get; set; }

        [Required(ErrorMessage = "Tên xã/phường không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên xã/phường")]
        public string TenXP { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Tỉnh/Thành phố")]
        public byte MaTinh { get; set; }

        [ForeignKey("MaTinh")]
        public virtual Tinh? Tinh { get; set; }
    }
}