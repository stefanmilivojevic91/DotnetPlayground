namespace ProjectManagementSystemAPI.Features.Projects
{
    public class ProjectMember(Guid userId, Guid projectId)
    {
        public Guid UserId { get; private set; } = userId;
        public Guid ProjectId { get; private set; } = projectId;
    }

}
