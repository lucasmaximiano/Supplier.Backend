
namespace Supplier.Application.DTOs.Response
{
    public class CustomerReponse
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Cpf { get; set; }
        public decimal MaxAmount { get; set; }
    }
}
