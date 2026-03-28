namespace ProjectManagementSystemAPI.Infrastructure.Persistence
{
    public class User
    {
        public Guid Id { get; private set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public required string Address { get; set; }
        public required string Position { get; set; }

        public ICollection<UserProjectRole> UserProjectRoles { get; set; } = [];
    }
}
