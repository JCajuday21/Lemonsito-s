using Shared.Model;

namespace Service.TimeLogs
{
	public interface ITimeLogsService
	{
		Task<int> ClockIn(string UserID);
        Task<TimeLog> ClockOut(int TimeLogID, bool IsOvertime, int UserID, CancellationToken ct);
        Task<TimeLog> GetTimeLog(DateTime? Date, string UserID, CancellationToken ct);
        Task<List<TimeLog>> GetLogs(string SearchType, string SearchValue, string UserID, CancellationToken ct);
    }
}
