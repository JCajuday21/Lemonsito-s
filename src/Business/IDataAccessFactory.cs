using Business.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business
{
	public interface IDataAccessFactory
	{
		List<IDataAccess> DataAccess { get; set; }

		T GetDL<T>();
	}
}
