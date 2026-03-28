namespace ProjectManagementSystemAPI.Features.Projects
{
    public interface IProjectRepository
    {
        public Task<Project> FindProject(Guid id);
        public Task AddAsync(Project project);
    }
}
