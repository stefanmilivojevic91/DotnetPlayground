using API.Domain.Entities;
using API.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystemAPI.Infrastructure.Persistence;
namespace API.Infrastructure.Persistence
{
    public class ProjectRepository(AppDbContext dbContext) : IProjectRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public void Add(Project project)
        {
            _dbContext.Projects.Add(project);
        }

        public Task<Project?> FindByIdAsync(Guid id)
        {
            return _dbContext.Projects.SingleOrDefaultAsync(item => item.Id == id);
        }
    }
}
