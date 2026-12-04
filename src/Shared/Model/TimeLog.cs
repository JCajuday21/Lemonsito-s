using System.ComponentModel.DataAnnotations;

namespace Shared.Model
{
	public class TimeLog
	{
		[Key]
		public int? TimeLogID {  get; set; }
		public string? UserID { get; set;}
		public DateOnly? Date { get; set;}
		public TimeOnly? ClockIn { get; set;}
		public TimeOnly? ClockOut { get; set;}
		public bool? IsOvertime { get; set;}
	}
}
