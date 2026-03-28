namespace ProjectManagementSystemAPI.SharedKernel
{
    public class IdResult
    {
        public Guid Id { get; private set; }
        public static IdResult Create(Guid id)
        {
            return new IdResult { Id = id };
        }
    }
}
