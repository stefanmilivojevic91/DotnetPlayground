using Mapster;
using Microsoft.EntityFrameworkCore;
using ProjectManagementSystemAPI.Features.Projects;
using DomainProject = ProjectManagementSystemAPI.Features.Projects.Project;
namespace ProjectManagementSystemAPI.Infrastructure.Persistence
{
    public class ProjectRepository(AppDbContext dbContext) : IProjectRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task AddAsync(DomainProject project)
        {
            var projectEntity = project.Adapt<Project>();
            _dbContext.Projects.Add(projectEntity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<DomainProject> FindProject(Guid id)
        {
            var projectEntity = await _dbContext.Projects.SingleOrDefaultAsync(item => item.Id == id);
            return projectEntity?.Adapt<DomainProject>();
        }
    }
}
