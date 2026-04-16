using API.Application.Common;
using Mapster;

namespace API.Application.UpdateUser
{
    public class UpdateUserEndpoint : IEndpoint
    {
        public void Map(WebApplication app)
        {
            app.MapPut("/users/{id}", async (Guid id, UpdateUserRequest request, UpdateUserService updateUserService) =>
            {
                var command = request.Adapt<UpdateUserCommand>();

                var result = await updateUserService.UpdateAsync(command);

                if (result.IsSuccess)
                {
                    return Results.Ok(result.Value);
                }
                else
                {
                    return Results.BadRequest(result.Error);
                }
            });
        }
    }

    public record UpdateUserRequest(Guid Id, string FirstName, string LastName, string Email, DateTime DateOfBirth, string Address, string Position, HashSet<Guid> ProjectIds);
}
