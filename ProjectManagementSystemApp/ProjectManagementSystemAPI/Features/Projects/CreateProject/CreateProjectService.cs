using ProjectManagementSystemAPI.Features.Projects;
using ProjectManagementSystemAPI.SharedKernel;

namespace ProjectManagementSystemAPI.Features.Projects.CreateProject
{
    public class CreateProjectService
    {
        private readonly IProjectRepository _projectRepository;
        public CreateProjectService(IProjectRepository projectRepository) 
        { 
            _projectRepository = projectRepository;
        }

        public async Task<IdResult> CreateAsync(CreateProjectCommand command)
        {
            var id = Guid.NewGuid();

            var project = new Project(id, command.Name, command.Description, command.StartDate, command.EndDate);

            await _projectRepository.AddAsync(project);

            return IdResult.Create(id);
        }
    }
}
