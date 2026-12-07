using Shared.Enum;
using Shared.Model;

namespace Business.Model
{
	public interface ITimeLogRepository
	{
		TimeLog Update(TimeLog Log);
		Task AddAsync(TimeLog Log);
		Task<TimeLog> GetLog(int TimeLogID, CancellationToken ct);
		Task<TimeLog> GetLogByDate(DateTime Date, CancellationToken ct, string UserID);
		Task<List<TimeLog>> GetLogsByMonth(int Month, CancellationToken ct, string UserId = null);
		Task<List<TimeLog>> GetLogsByYear(int Year, CancellationToken ct, string UserId = null);
    }
}
