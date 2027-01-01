using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebQLBH.Models
{
	[Table("Tinh")]
	public class Tinh
	{
		[Key]
		[Display(Name = "Mã tỉnh")]
		public byte MaTinh { get; set; }

		[Required(ErrorMessage = "Tên tỉnh không được để trống")]
		[StringLength(50)]
		[Display(Name = "Tên tỉnh")]
		public string TenTinh { get; set; } = string.Empty;

		public virtual ICollection<XaPhuong>? XaPhuongs { get; set; }
	}
}