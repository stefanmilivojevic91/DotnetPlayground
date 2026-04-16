namespace API.Application.UpdateUser
{
    public class UserUpdateInfo
    {
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateTime DateOfBirth { get; set; }
        public required string Address { get; set; }
        public required string Position { get; set; }
    }
}
