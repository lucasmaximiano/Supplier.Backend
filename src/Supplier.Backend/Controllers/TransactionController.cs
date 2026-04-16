using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Supplier.Application.DTOs.Request;
using Supplier.Application.Interfaces;

namespace Supplier.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class TransactionController(ITransactionApplication transactionApplication) : ControllerBase
    {
        private readonly ITransactionApplication _transactionApplication = transactionApplication;

        /// <summary>
        /// Cria uma nova transação
        /// </summary>
        /// <param name="request">Dados para criação da transação</param>
        /// <response code="201">Cliente criado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        [HttpPost]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAsync(
            [FromBody] TransactionRequest request,
            CancellationToken cancellationToken)
        {
            Guid? result = await _transactionApplication.CreateAsync(request, cancellationToken);

            if (result is not null)
                return StatusCode(StatusCodes.Status201Created);

            return BadRequest(new ProblemDetails
            {
                Title = "Erro ao criar transação",
                Detail = "Valor solicitado superior ao limite ou cliente não cadastrado",
                Status = StatusCodes.Status400BadRequest
            });
        }
    }
}