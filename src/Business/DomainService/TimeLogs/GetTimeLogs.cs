using Business.Model;
using Shared.Enum;
using Shared.Model;
using Shared.Tools;

namespace Business.DomainService.TimeLogs
{
    public class GetTimeLogs : BaseTimeLogs
    {
        List<TimeLog> _logs { get; set; }
        string _userID { get; set; }
        string _searchType { get; set; }
        string _searchValue { get; set; }
        CancellationToken _ct;

        public GetTimeLogs(List<IDataAccess> DataAccess) : base(DataAccess)
        {
            this._logs = new List<TimeLog>();
        }

        public async Task<List<TimeLog>> Get(string SearchType, string SearchValue, string UserID, CancellationToken token)
        {
            this._searchType = SearchType;
            this._searchValue = SearchValue;
            this._userID = UserID;
            this._ct = token;

            this.Validate();
            await this.Process();

            return _logs;
        }

        private void Validate()
        {
            this.isValid = true;

            if (string.IsNullOrWhiteSpace(_userID))
                this.isValid = false;
        }

        private void Initialize()
        {
            if(this._searchType == "Month")
            {

            }
        }

        private async Task Process()
        {
            if (this.isValid == false) { return; }

            var searchVal = ValueCheck.Cast<int>(this._searchValue);

            if (this._searchType == "Month")
            {
                this._logs = await this._timeLogRepository.GetLogsByMonth(searchVal, _ct, this._userID);
            }
            else
            {
                this._logs = await this._timeLogRepository.GetLogsByYear(searchVal, _ct, this._userID);
            }
        }
    }
}
