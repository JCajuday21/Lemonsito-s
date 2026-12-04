using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Service;
using Service.TimeLogs;
using Shared.Model;

namespace Lemonsitos.Controllers
{
	[ApiController, Route("api/timelog")]
	[Authorize]
	public class TimeLogController : BaseController
	{
		ITimeLogsService _timeLogsService;

		public TimeLogController(IRegisterDataAccess DataAccess, IOptions<ConfigurationOptions> options)
		{
			_timeLogsService = new TimeLogsService(DataAccess, options);
		}

		[HttpPost, Route("clockin")]
		public async Task<IActionResult> ClockIn()
		{
			if (!ModelState.IsValid) { return BadRequest(); }

			var ID = await _timeLogsService.ClockIn(this.UserId);

            return Ok(new { ID });
		}

		[HttpPost, Route("clockout")]
		public async Task<IActionResult> ClockOut(CancellationToken ct, int TimeLogID, bool IsOvertime = false)
		{
			if (!ModelState.IsValid) { return BadRequest(); }

			TimeLog log = await _timeLogsService.ClockOut(TimeLogID, IsOvertime, 1, ct);

			return Ok(log);
		}

        [HttpGet, Route("getclockin")]
        public async Task<IActionResult> GetClockIn(CancellationToken ct, DateTime? Date = null)
        {
            if (!ModelState.IsValid) { return BadRequest(); }

            TimeLog log = await this._timeLogsService.GetTimeLog(Date, this.UserId, ct);

            return Ok(log);
        }

        [HttpGet, Route("getlogs")]
        public async Task<IActionResult> GetLogs(CancellationToken ct, string SearchType, string SearchValue)
        {
            if (!ModelState.IsValid) { return BadRequest(); }

            var log = await this._timeLogsService.GetLogs(SearchType, SearchValue, this.UserId, ct);

            return Ok(log);
        }

        [HttpGet, Route("get-system-date")]
        public IActionResult GetSystemDate()
        {
			return Ok(DateTime.Now);
        }
    }
}
