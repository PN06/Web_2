using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("Quyen")]
    public class Quyen
    {
        [Key]
        [Display(Name = "Mã quyền")]
        public byte MaQuyen { get; set; }

        [Required(ErrorMessage = "Tên quyền không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên quyền")]
        public string TenQuyen { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        public virtual ICollection<PhanQuyen>? PhanQuyens { get; set; }
    }
}