using System.Xml.Linq;

namespace ProjectManagementSystemAPI.Features.Projects.CreateProject
{
    public class CreateProjectCommand
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
