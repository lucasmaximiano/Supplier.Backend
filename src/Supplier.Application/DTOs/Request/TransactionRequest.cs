namespace Supplier.Application.DTOs.Request
{
    public class TransactionRequest
    {
        public Guid CustomerId { get; set; }
        public decimal SimulationAmount { get; set; }
    }
}
