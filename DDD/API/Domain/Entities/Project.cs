namespace API.Domain.Entities
{
    public class Project
    {
        private Project() { }
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ICollection<UserProjectRole> UserProjectRoles { get; set; } = [];

        public static Project Create(Guid id, string name, string description, DateTime startDate, DateTime? endDate)
        {
            return new Project
            {
                Id = id,
                Name = name,
                Description = description,
                StartDate = startDate,
                EndDate = endDate
            };
        }
    }
}
