using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
    [Table("DonMH")]
    public class DonMH
    {
        [Key]
        [Display(Name = "Mã đơn mua hàng")]
        public byte MaDMH { get; set; }

        [Required]
        [Display(Name = "Ngày đặt")]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Display(Name = "Ngày giao")]
        public DateTime? NgayGiao { get; set; }

        [Required]
        [Display(Name = "Nhân viên lập")]
        public byte MaNV { get; set; }

        [Required]
        [Display(Name = "Nhà cung cấp")]
        public byte MaNCC { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVien? NhanVien { get; set; }

        [ForeignKey("MaNCC")]
        public virtual NhaCC? NhaCC { get; set; }

        public virtual ICollection<CTMH>? CTMHs { get; set; }
    }
}