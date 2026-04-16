namespace API.Application.GetUsers
{
    public class GetUsersService
    {
        private readonly IGetUsersQuery _getUsersQuery;

        public GetUsersService(IGetUsersQuery getUsersQuery)
        {
            _getUsersQuery = getUsersQuery;
        }

        public async Task<IEnumerable<UserDto>> GetAll()
        {
            return await _getUsersQuery.GetUsersAsync();
        }
    }
}
