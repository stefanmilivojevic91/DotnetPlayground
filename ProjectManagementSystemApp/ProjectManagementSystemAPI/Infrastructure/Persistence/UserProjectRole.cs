namespace ProjectManagementSystemAPI.Infrastructure.Persistence
{
    public class UserProjectRole
    {
        public User User { get; set; }
        public Guid UserId { get; set; }
        public Project Project { get; set; }
        public Guid ProjectId { get; set; }
        public required string Role { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
