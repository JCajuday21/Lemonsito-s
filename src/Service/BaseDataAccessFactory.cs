using Business.Model;

namespace Service
{
	public abstract class BaseDataAccessFactory
	{
		private List<IDataAccess> _dataAcesses;
		private readonly IRegisterDataAccess _registerDataAccess;

		public List<IDataAccess> dataAcesses { get { return this._dataAcesses; } }

		public BaseDataAccessFactory(IRegisterDataAccess registerDataAccess)
		{
			this._registerDataAccess = registerDataAccess;
			this._dataAcesses = this._registerDataAccess.GetAllDataAccesses();
		}
	}
}
