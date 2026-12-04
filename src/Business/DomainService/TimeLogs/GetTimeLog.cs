using Business.Model;
using Shared.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DomainService.TimeLogs
{
    public class GetTimeLog : BaseTimeLogs
    {
        TimeLog _log {  get; set; }

        DateTime? _targetDate;
        string _userID;
        CancellationToken _ct;

        public GetTimeLog(List<IDataAccess> DataAccess) : base(DataAccess)
        { }

        public async Task<TimeLog> Get(DateTime? Date, string UserID, CancellationToken token)
        {
            this._targetDate = Date;
            this._userID = UserID; 
            this._ct = token;

            this.Validate();
            await this.Process();

            return _log;
        }

        public void Validate()
        {
            this.isValid = true;

            if (string.IsNullOrWhiteSpace(_userID)) 
            { 
                this.isValid = false;
                return;
            }
        }

        public async Task Process()
        {
            if(this.isValid == false) { return; }

            this._log = await this._timeLogRepository.GetLogByDate(this._targetDate ?? DateTime.Now, _ct, this._userID);
        }
    }
}
