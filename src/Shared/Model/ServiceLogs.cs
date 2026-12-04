using System.ComponentModel.DataAnnotations;

namespace Shared.Model
{
	public class ServiceLogs
	{
		[Key]
		public int? ServiceLogID { get; set; }
		public int? ServiceID { get; set;}
		public int? ServicePriceID { get; set;}
		public decimal? CommisionAmount { get; set; }
		public string? UserID { get; set; }
		public DateTime? TransactionDate { get; set; }
	}
}
