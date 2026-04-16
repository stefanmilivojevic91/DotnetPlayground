using API.Domain.Entities;
using API.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
namespace ProjectManagementSystemAPI.Infrastructure.Persistence
{
    public class UserRepository(AppDbContext dbContext) : IUserRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public void Add(User user)
        {
            _dbContext.Users.Add(user);
        }

        public Task<User?> FindByIdAsync(Guid id)
        {
            return _dbContext.Users.SingleOrDefaultAsync(item => item.Id == id);
        }
    }
}
