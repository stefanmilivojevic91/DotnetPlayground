namespace ProjectManagementSystemAPI.Features.Users.GetUsers
{
    public interface IGetUsersQuery
    {
        Task<IEnumerable<UserDto>> GetUsersAsync();
    }
}
