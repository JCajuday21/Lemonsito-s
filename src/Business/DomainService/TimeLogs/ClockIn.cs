using Business.Model;
using Shared.Model;

namespace Business.DomainService.TimeLogs
{
	public class ClockIn : BaseTimeLogs
	{
		string _userID;
		int _resultID;
        public ClockIn(List<IDataAccess> DataAccess) : base(DataAccess)
		{ }

		public async Task<int> LogClockIn(string UserID)
		{
			this._userID = UserID;

			this.Validate();
			await this.Initialize();

			return this._resultID;
		}

		void Validate()
		{
			this.isValid = true;

			if(string.IsNullOrEmpty(this._userID))
				this.isValid = false;
		}

		async Task Initialize()
		{
			if(isValid == false) { return; }

			TimeLog log = new TimeLog
			{
				UserID = this._userID,
				Date = DateOnly.FromDateTime(DateTime.Now),
				ClockIn = TimeOnly.FromDateTime(DateTime.Now)
            };

			await this._timeLogRepository.AddAsync(log);
			await this._unitOfWork.CommitAsync();

			this._resultID = (int)log.TimeLogID;
		}
    }
}
