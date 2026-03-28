namespace ProjectManagementSystemAPI.Features.Users
{
    public interface IUserRepository
    {
        public Task AddAsync(User user);
        public Task UpdateAsync(User user);
    }
}
