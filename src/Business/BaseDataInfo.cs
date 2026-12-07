using Business.Model;

namespace Business
{
	public class BaseDataInfo
	{
		public Boolean isValid;
		public List<IDataAccess> dataAccess { get; set; }
		public IDataAccessFactory dataFactory { get; set; }

		public IDLMainAccess dlMainData;

		public BaseDataInfo(IDataAccessFactory pDataFactory)
		{
			this.dataFactory = pDataFactory;
			this.dataAccess = this.dataFactory.DataAccess;
			this.dlMainData = this.dataFactory.GetDL<IDLMainAccess>();
		}

		public BaseDataInfo(List<IDataAccess> pDataAccess)
		{
			this.dataAccess = pDataAccess;
			this.dataFactory = new DataAccessFactory(this.dataAccess);
			this.dlMainData = this.dataFactory.GetDL<IDLMainAccess>();
		}

		public BaseDataInfo() { }
	}
}
