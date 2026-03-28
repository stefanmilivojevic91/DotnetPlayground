using ProjectManagementSystemAPI.SharedKernel;

namespace ProjectManagementSystemApp.Features.Users.GetUsers
{
    public class GetUsersEndpoint : IEndpoint
    {
        public void Map(WebApplication app)
        {
            app.MapGet("/users", (GetUsersService getUsersService) =>
            {
                return getUsersService.GetAll();
            });
        }
    }
}
