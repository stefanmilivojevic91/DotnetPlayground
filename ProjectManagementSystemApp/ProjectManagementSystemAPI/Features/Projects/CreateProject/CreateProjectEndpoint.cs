using Mapster;
using ProjectManagementSystemAPI.SharedKernel;

namespace ProjectManagementSystemAPI.Features.Projects.CreateProject
{
    public class CreateProjectEndpoint : IEndpoint
    {
        public void Map(WebApplication app)
        {
            app.MapPost("/projects", async (CreateProjectRequest request, CreateProjectService createProjectService) =>
            {
                var command = request.Adapt<CreateProjectCommand>();

                var idResult = await createProjectService.CreateAsync(command);

                return Results.Created($"/projects/{idResult.Id}", idResult);
            });
        }
    }

    public record CreateProjectRequest(string Name, string Description, DateTime StartDate, DateTime? EndDate);
}
