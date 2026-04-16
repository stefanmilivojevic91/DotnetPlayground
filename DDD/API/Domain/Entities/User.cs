namespace API.Domain.Entities
{
    public class User
    {
        private User() { }
        public Guid Id { get; private set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public required string Address { get; set; }
        public required string Position { get; set; }

        public ICollection<UserProjectRole> UserProjectRoles { get; private set; } = [];

        public static User Create(Guid id, string email, string firstName, string lastName, DateTime dateOfBirth, string address, string position)
        {
            return new User
            {
                Id = id,
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = dateOfBirth,
                Address = address,
                Position = position
            };
        }

        public void AssignToProjectAsMember(Guid projectId, DateTime date) 
        { 
            var userProjectRole = new UserProjectRole
            {                
                ProjectId = projectId,
                Role = "Member",
                StartDate = date
            };
            UserProjectRoles.Add(userProjectRole);
        }

        public void UpdateBasicInfo(string firstName, string lastName, DateTime dateOfBirth, string address, string position)
        {
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Address = address;
            Position = position;
        }

        public void AssignToProjectsAsMember(HashSet<Guid> projectIds, DateTime date)
        {
            UserProjectRoles.Clear();
            
            foreach (var projectId in projectIds)
            {
                AssignToProjectAsMember(projectId, date);
            }
        }
    }
}
