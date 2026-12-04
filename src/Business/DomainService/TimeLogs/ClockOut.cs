using Business.Model;
using Shared.Model;

namespace Business.DomainService.TimeLogs
{
	public class ClockOut : BaseTimeLogs
	{
		int _timeLogID;
		bool _isOvertime;
		int _userID;
		TimeLog _result;
		CancellationToken _ct;

		public ClockOut(List<IDataAccess> DataAccess) : base(DataAccess)
		{ }

		public async Task<TimeLog> LogClockOut(int TimeLogID, bool IsOvertime, int UserID, CancellationToken token)
		{
			this._timeLogID = TimeLogID;
			this._isOvertime = IsOvertime;
			this._userID = UserID;
			this._ct = token;

			this.Validate();
			await this.Initialize();

			return _result;
		}

		public void Validate()
		{
			this.isValid = true;

			if(_timeLogID == 0)
				isValid = false;
		}

		public async Task Initialize()
		{
			if (isValid == false) return;

			var log = await this._timeLogRepository.GetLog(_timeLogID, this._ct);

			if (log == null) return;

			log.ClockOut = TimeOnly.FromDateTime(DateTime.Now);
			log.IsOvertime = _isOvertime;

			_result = this._timeLogRepository.Update(log);	
			await this._unitOfWork.CommitAsync();
		}
    }
}
