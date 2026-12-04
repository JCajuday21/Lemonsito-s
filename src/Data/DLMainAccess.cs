using Business;
using Business.Model;
using Data.Model;
using Data.TimeLogs;

namespace Data
{
    public class DLMainAccess : BaseDataAccess, IDataAccess, IDLMainAccess
	{
		IUnitOfWork _unitOfWork;
		ITimeLogRepository _timeLogRepository;

        public IUnitOfWork UnitOfWork { get { return _unitOfWork; } }
		public ITimeLogRepository TimeLogRepository {  get { return _timeLogRepository; } }

		
		public readonly AppIdentityDBContext _appDbContext;

		public DLMainAccess(AppIdentityDBContext Context)
        {
			_appDbContext = Context;

			this._unitOfWork = new UnitOfWork(_appDbContext);
			this._timeLogRepository = new TimeLogRepository(_appDbContext);
        }
    }
}
