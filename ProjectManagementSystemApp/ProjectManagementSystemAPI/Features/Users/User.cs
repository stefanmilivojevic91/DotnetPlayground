using ProjectManagementSystemAPI.Features.Projects;

namespace ProjectManagementSystemAPI.Features.Users
{
    public class User(Guid id, string email, string firstName, string lastName, DateTime dateOfBirth, string address, string position)
    {
        public Guid Id { get; private set; } = id;
        public string Email { get; private set; } = email;
        public string FirstName { get; private set; } = firstName;
        public string LastName { get; private set; } = lastName;
        public DateTime DateOfBirth { get; private set; } = dateOfBirth;
        public string Address { get; private set; } = address;
        public string Position { get; private set; } = position;
        public List<ProjectMember> Projects { get; private set; } = [];
        public void AssignToProject(Project project)
        {
            Projects.Add(new ProjectMember(Id, project.Id));
        }
    }

}
