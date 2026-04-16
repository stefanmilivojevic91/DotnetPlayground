using API.Application.Common;
using Mapster;

namespace API.Application.CreateUser
{
    public class CreateUserEndpoint : IEndpoint
    {
        public void Map(WebApplication app)
        {
            app.MapPost("/users", async (CreateUserRequest request, CreateUserService createUserService) =>
            {
                var command = request.Adapt<CreateUserCommand>();

                var result = await createUserService.CreateAsync(command);

                if (result.IsSuccess)
                {
                    var id = result.Value.Id;
                    return Results.Created($"/users/{id}", id);
                }
                else
                {
                    return Results.BadRequest(result.Error);
                }
            });
        }
    }

    public record CreateUserRequest(string FirstName, string LastName, string Email, DateTime DateOfBirth, string Address, string Position, Guid ProjectId);
}
