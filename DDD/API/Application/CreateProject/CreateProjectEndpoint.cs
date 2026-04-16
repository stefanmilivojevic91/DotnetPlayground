using API.Application.Common;
using Mapster;

namespace API.Application.CreateProject
{
    public class CreateProjectEndpoint : IEndpoint
    {
        public void Map(WebApplication app)
        {
            app.MapPost("/projects", async (CreateProjectRequest request, CreateProjectService createProjectService) =>
            {
                var command = request.Adapt<CreateProjectCommand>();

                var id = await createProjectService.CreateAsync(command);

                return Results.Created($"/projects/{id}", id);
            });
        }
    }

    public record CreateProjectRequest(string Name, string Description, DateTime StartDate, DateTime? EndDate);
}
