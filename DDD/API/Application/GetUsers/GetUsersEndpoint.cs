using API.Application.Common;

namespace API.Application.GetUsers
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
