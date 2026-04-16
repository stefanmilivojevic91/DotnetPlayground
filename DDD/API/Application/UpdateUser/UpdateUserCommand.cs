namespace API.Application.UpdateUser
{
    public class UpdateUserCommand
    {
        public required Guid Id { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required DateTime DateOfBirth { get; set; }
        public required string Address { get; set; }
        public required string Position { get; set; }
        public required HashSet<Guid> ProjectIds { get; set; }
    }
}
