using System.ComponentModel.DataAnnotations;

namespace Shared.Model
{
	public class Service
	{
		[Key]
		public int? ServiceID { get; set; }
		public string? Description { get; set; }
		public string? Code { get; set; }
		public bool? IsActive { get; set; }
	}
}
