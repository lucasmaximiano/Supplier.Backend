namespace Supplier.Application.DTOs
{
    public class CreateCustomerRequest
    {
        public required string Name { get; set; }
        public required string Cpf { get; set; }
        public decimal MaxAmount { get; set; }
    }
}
