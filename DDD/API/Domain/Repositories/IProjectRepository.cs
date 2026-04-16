using API.Domain.Entities;

namespace API.Domain.Repositories
{
    public interface IProjectRepository
    {
        public Task<Project?> FindByIdAsync(Guid id);
        public void Add(Project project);
    }
}
