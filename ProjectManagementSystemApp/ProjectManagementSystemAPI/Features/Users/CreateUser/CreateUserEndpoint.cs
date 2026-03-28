using Mapster;
using ProjectManagementSystemAPI.SharedKernel;

namespace ProjectManagementSystemAPI.Features.Users.CreateUser
{
    public class CreateUserEndpoint : IEndpoint
    {
        public void Map(WebApplication app)
        {
            app.MapPost("/users", async (CreateUserRequest request, CreateUserService createUserService) =>
            {
                var command = request.Adapt<CreateUserCommand>();

                var idResult = await createUserService.CreateAsync(command);

                return Results.Created($"/users/{idResult.Id}", idResult);
            });
        }
    }

    public record CreateUserRequest(string FirstName, string LastName, string Email, DateTime DateOfBirth, string Address, string Position, Guid ProjectId);
}
