using API.Domain.Entities;

namespace API.Domain.Repositories
{
    public interface IUserRepository
    {
        public Task<User?> FindByIdAsync(Guid id);
        public void Add(User user);
    }
}
