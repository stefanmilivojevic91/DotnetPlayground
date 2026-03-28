using ProjectManagementSystemAPI.Features.Projects;
using ProjectManagementSystemAPI.SharedKernel;

namespace ProjectManagementSystemAPI.Features.Users.CreateUser
{
    public class CreateUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IProjectRepository _projectRepository;
        public CreateUserService(IUserRepository userRepository, IProjectRepository projectRepository) 
        { 
            _userRepository = userRepository;
            _projectRepository = projectRepository;
        }

        public async Task<IdResult> CreateAsync(CreateUserCommand command)
        {
            var id = Guid.NewGuid();

            var user = new User(id, command.Email, command.FirstName, command.LastName, command.DateOfBirth, command.Address, command.Position);

            var project = await _projectRepository.FindProject(command.ProjectId);

            if (project == null)
            {
                throw new Exception("project not found");
            }

            user.AssignToProject(project);

            await _userRepository.AddAsync(user);

            return IdResult.Create(id);
        }
    }
}
