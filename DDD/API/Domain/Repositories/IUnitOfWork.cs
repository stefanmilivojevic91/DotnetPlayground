namespace API.Domain.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        public IProjectRepository ProjectRepository { get; }
        public IUserRepository UserRepository { get; }
        public Task<int> SaveChangesAsync();
    }
}
