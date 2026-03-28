using ProjectManagementSystemAPI.Features.Users;

namespace ProjectManagementSystemAPI.Features.Projects
{
    public class Project(Guid id, string name, string description, DateTime startDate, DateTime? endDate)
    {
        public Guid Id { get; private set; } = id;
        public string Name { get; private set; } = name;
        public string Description { get; private set; } = description;
        public DateTime StartDate { get; private set; } = startDate;
        public DateTime? EndDate { get; private set; } = endDate;
    }
}
