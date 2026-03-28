using Microsoft.EntityFrameworkCore;
using ProjectManagementSystemAPI.Features.Users.GetUsers;

namespace ProjectManagementSystemAPI.Infrastructure.Persistence
{
    public class GetUsersQuery : IGetUsersQuery
    {
        private readonly AppDbContext _dbContext;

        public GetUsersQuery(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<UserDto>> GetUsersAsync()
        {
            var dtos = await _dbContext.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    DateOfBirth = u.DateOfBirth
                })
                .ToListAsync();

            return dtos;
        }
    }
}
