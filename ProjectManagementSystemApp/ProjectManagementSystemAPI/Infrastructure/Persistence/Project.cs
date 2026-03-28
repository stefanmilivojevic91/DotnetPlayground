namespace ProjectManagementSystemAPI.Infrastructure.Persistence
{
    public class Project
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ICollection<UserProjectRole> UserProjectRoles { get; set; } = [];
    }
}
