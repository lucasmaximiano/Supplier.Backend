namespace Supplier.Domain.Entities
{
    public class UserEntity
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
    }
}
