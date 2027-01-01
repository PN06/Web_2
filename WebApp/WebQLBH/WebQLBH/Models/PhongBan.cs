using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("PhongBan")]
    public class PhongBan
    {
        [Key]
        [Display(Name = "Mã phòng ban")]
        public byte MaPB { get; set; }

        [Required(ErrorMessage = "Tên phòng ban không được để trống")]
        [StringLength(50)]
        [Display(Name = "Tên phòng ban")]
        public string TenPB { get; set; } = string.Empty;

        public virtual ICollection<NhanVien>? NhanViens { get; set; }
    }
}