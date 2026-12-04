using Business.DomainService.TimeLogs;
using Microsoft.Extensions.Options;
using Shared.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service.TimeLogs
{
	public class TimeLogsService : BaseDataAccessFactory, ITimeLogsService
	{
		public TimeLogsService(IRegisterDataAccess DataAccess, IOptions<ConfigurationOptions> options) : base(DataAccess)
        { }

		public async Task<int> ClockIn(string UserID)
		{
			return await new ClockIn(this.dataAcesses).LogClockIn(UserID);
		}

		public async Task<TimeLog> ClockOut(int TimeLogID, bool IsOvertime, int UserID, CancellationToken ct)
		{
			return await new ClockOut(this.dataAcesses).LogClockOut(TimeLogID, IsOvertime, UserID, ct);
		}

        public async Task<TimeLog> GetTimeLog(DateTime? Date, string UserID, CancellationToken ct)
        {
            return await new GetTimeLog(this.dataAcesses).Get(Date, UserID, ct);
        }

        public async Task<List<TimeLog>> GetLogs(string SearchType, string SearchValue, string UserID, CancellationToken ct)
        {
            return await new GetTimeLogs(this.dataAcesses).Get(SearchType, SearchValue, UserID, ct);
        }
    }
}
