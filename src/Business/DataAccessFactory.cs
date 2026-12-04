using Business.Model;

namespace Business
{
	public class DataAccessFactory : IDataAccessFactory
	{
		public List<IDataAccess> DataAccess { get; set; }


		public DataAccessFactory(List<IDataAccess> pDataAccess)
		{
			this.DataAccess = pDataAccess;
		}

		public T GetDL<T>()
		{
			T Value = default(T);

			try
			{
				foreach (IDataAccess DL in this.DataAccess)
				{
					Type tDL = DL.GetType();
					Type[] ArrInterfaces = tDL.GetInterfaces();

					foreach (Type iT in ArrInterfaces)
					{
						if (iT.Name == typeof(T).Name)
						{
							Value = (T)DL;
							break;
						}
					}

					if (Value != null)
					{
						break;
					}
				}

			}
			catch (Exception ex)
			{
				throw ex;
			}

			return (T)Value;
		}
	}
}
