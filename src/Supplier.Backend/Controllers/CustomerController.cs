using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Supplier.Application;
using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;
using Supplier.Application.Interfaces;

namespace Supplier.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CustomerController(ICustomerApplication customerApplication) : ControllerBase
{
    private readonly ICustomerApplication _customerApplication = customerApplication;

    /// <summary>
    /// Cria um novo cliente
    /// </summary>
    /// <param name="request">Dados para criação do cliente</param>
    /// <response code="201">Cliente criado com sucesso</response>
    /// <response code="400">Dados inválidos</response>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        bool result = await _customerApplication.CreateAsync(request, cancellationToken);

        if (result)
            return StatusCode(StatusCodes.Status201Created);

        return BadRequest(new ProblemDetails
        {
            Title = "Erro ao criar cliente",
            Detail = "Não foi possível criar o cliente",
            Status = StatusCodes.Status400BadRequest
        });
    }

    /// <summary>
    /// Retorna todos os clientes cadastrados.
    /// </summary>
    /// <response code="200">Clientes retornados com sucesso.</response>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<CustomerReponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync(
        CancellationToken cancellationToken)
    {
        IEnumerable<CustomerReponse> customers = await _customerApplication.GetAllAsync(cancellationToken);
        return Ok(customers);
    }
}