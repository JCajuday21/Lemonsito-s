namespace Business.Model
{
	public interface IUnitOfWork
	{
		Task CommitAsync();
	}
}
