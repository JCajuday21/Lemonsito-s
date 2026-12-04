using Business.Model;
using Data.Model;

namespace Data
{
	public class UnitOfWork : IUnitOfWork
	{
        AppIdentityDBContext _context;

		public UnitOfWork(AppIdentityDBContext Context)
        {
            _context = Context;
        }

		public async Task CommitAsync()
		{
			await _context.SaveChangesAsync();
		}
    }
}
