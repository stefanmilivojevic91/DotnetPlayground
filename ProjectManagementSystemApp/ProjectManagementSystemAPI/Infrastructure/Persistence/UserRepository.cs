using Mapster;
using ProjectManagementSystemAPI.Features.Users;
using DomainUser = ProjectManagementSystemAPI.Features.Users.User;
using EntityUser = ProjectManagementSystemAPI.Infrastructure.Persistence.User;
namespace ProjectManagementSystemAPI.Infrastructure.Persistence
{
    public class UserRepository(AppDbContext dbContext) : IUserRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task AddAsync(DomainUser user)
        {
            var userEntity = user.Adapt<EntityUser>();

            foreach(var item in user.Projects)
            {
                userEntity.UserProjectRoles.Add(new UserProjectRole
                {
                    ProjectId = item.ProjectId,
                    Role = "Member",
                    StartDate = DateTime.UtcNow
                });
            }

            _dbContext.Users.Add(userEntity);
            await _dbContext.SaveChangesAsync();
        }

        public Task UpdateAsync(DomainUser user)
        {
            throw new NotImplementedException();
        }
    }
}
