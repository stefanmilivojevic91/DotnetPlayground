namespace API.Application.GetUsers
{
    public interface IGetUsersQuery
    {
        Task<IEnumerable<UserDto>> GetUsersAsync();
    }
}
