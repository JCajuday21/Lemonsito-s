using Business.Model;

namespace Business
{
	public interface IDLMainAccess
	{
		IUnitOfWork UnitOfWork { get; }
		ITimeLogRepository TimeLogRepository { get; }

	}
}
