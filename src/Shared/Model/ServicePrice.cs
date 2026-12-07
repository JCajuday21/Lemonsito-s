using System.ComponentModel.DataAnnotations;

namespace Shared.Model
{
	public class ServicePrice
	{
		[Key]
		public int? ServicePriceID { get; set; }
		public int? ServiceID { get; set; }
		public decimal? Price { get; set; }
		public DateTime? EffectiveDate { get; set; }
		public DateTime? ExpirationDate { get; set; }
		public bool? IsActive { get; set; }
	}
}
