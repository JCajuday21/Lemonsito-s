using Business.Model;
using Data.Model;
using Microsoft.EntityFrameworkCore;
using Shared.Enum;
using Shared.Model;

namespace Data.TimeLogs
{
	public class TimeLogRepository : ITimeLogRepository
	{
        AppIdentityDBContext _dbContext { get; set; }
        public TimeLogRepository(AppIdentityDBContext Context)
        { 
			this._dbContext = Context;
		}

        public TimeLog Update(TimeLog Log)
        {
			this._dbContext.TimeLog.Update(Log);

			return Log;
		}

		public async Task AddAsync(TimeLog Log)
		{
			await this._dbContext.TimeLog.AddAsync(Log);
		}

		public async Task<TimeLog> GetLog(int TimeLogID, CancellationToken ct)
		{
			var Log = await this._dbContext.TimeLog
				.AsNoTracking()
				.Where(x => x.TimeLogID == TimeLogID)
                .ToListAsync(ct);
			
			return Log.FirstOrDefault()!;
		}

        public async Task<TimeLog> GetLogByDate(DateTime Date, CancellationToken ct, string UserID)
        {
            List<TimeLog> Log = await this._dbContext.TimeLog
				.AsNoTracking()
				.Where(x => x.Date == DateOnly.FromDateTime(Date) && x.UserID == UserID)
                .ToListAsync(ct);

            return Log.FirstOrDefault()!;
        }

        public async Task<List<TimeLog>> GetLogsByMonth(int Month, CancellationToken ct, string UserId = null)
        {
            int year = DateTime.UtcNow.Year;
            var startOfMonth = new DateTime(year, Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            var logs = await _dbContext.TimeLog
                .AsNoTracking()
                .Where(x => x.Date >= DateOnly.FromDateTime(startOfMonth) &&
                            x.Date <= DateOnly.FromDateTime(endOfMonth) &&
                            // Only filter by user if userId is provided
                            (string.IsNullOrEmpty(UserId) || x.UserID == UserId))
                .ToListAsync(ct);

            return logs;
        }

        public async Task<List<TimeLog>> GetLogsByYear(int Year, CancellationToken ct, string UserId = null)
        {
            var startOfYear = new DateTime(Year, 1, 1);
            var endOfYear = startOfYear.AddYears(1).AddDays(-1);

            var logs = await _dbContext.TimeLog
                .AsNoTracking()
                .Where(x => x.Date >= DateOnly.FromDateTime(startOfYear) &&
                            x.Date <= DateOnly.FromDateTime(endOfYear) &&
                            (string.IsNullOrEmpty(UserId) || x.UserID == UserId))
                .ToListAsync(ct);

            return logs;
        }
    }
}
