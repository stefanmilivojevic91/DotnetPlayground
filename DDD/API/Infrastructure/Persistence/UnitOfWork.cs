using API.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystemAPI.Infrastructure.Persistence;

namespace API.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _dbContext;
        public UnitOfWork(AppDbContext dbContext)
        {            
            _dbContext = dbContext;
        }

        public IProjectRepository ProjectRepository => new ProjectRepository(_dbContext);

        public IUserRepository UserRepository => new UserRepository(_dbContext);

        public void Dispose()
        {
            _dbContext.Dispose();
        }

        public Task<int> SaveChangesAsync()
        {
            return _dbContext.SaveChangesAsync();
        }
    }
}
