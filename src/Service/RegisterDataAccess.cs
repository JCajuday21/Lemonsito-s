using Business.Model;
using Data;
using Data.Model;
using Microsoft.Extensions.Options;
using Shared.Model;

namespace Service
{
	public class RegisterDataAccess : IRegisterDataAccess
	{
		private readonly IOptions<ConfigurationOptions> _options;
		private readonly List<IDataAccess> _dataAccesses;
		private readonly AppIdentityDBContext _dbContext;
        public RegisterDataAccess(AppIdentityDBContext Context, IOptions<ConfigurationOptions> options)
		{
			this._dbContext = Context;
			this._options = options;
			this._dataAccesses = this.Register();
		}


		private List<IDataAccess> Register()
		{
			List<IDataAccess> dataAccesses = new()
			{
				new DLMainAccess(this._dbContext)
			};

			return dataAccesses;
		}

		public List<IDataAccess> GetAllDataAccesses()
		{
			return this._dataAccesses;
		}
	}
}
