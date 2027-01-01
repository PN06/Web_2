using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("PhanQuyen")]
    public class PhanQuyen
    {
        [Display(Name = "Mã quyền")]
        public byte MaQuyen { get; set; }

        [Display(Name = "Mã nhân viên")]
        public byte MaNV { get; set; }

        [ForeignKey("MaQuyen")]
        public virtual Quyen? Quyen { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVien? NhanVien { get; set; }
    }
}