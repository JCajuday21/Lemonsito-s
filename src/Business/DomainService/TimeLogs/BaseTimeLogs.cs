using Business.Model;

namespace Business.DomainService.TimeLogs
{
	public class BaseTimeLogs : BaseDataInfo
	{
        public ITimeLogRepository _timeLogRepository { get { return this.dlMainData.TimeLogRepository; } }
        public IUnitOfWork _unitOfWork { get { return this.dlMainData.UnitOfWork; } }

        public BaseTimeLogs(List<IDataAccess> DataAccess) : base(DataAccess)
        { }
    }
}
