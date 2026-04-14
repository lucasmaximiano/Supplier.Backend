using Microsoft.AspNetCore.Mvc;
using Supplier.Application;
using Supplier.Application.DTOs;
using Supplier.Application.Interfaces;

namespace Supplier.Backend.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {

        private readonly IUsersApplication _usersApplication;

        public UsersController(IUsersApplication usersApplication)
        {
            _usersApplication = usersApplication;
        }

        /// <summary>
        /// Cria um novo usuário
        /// </summary>
        /// <param name="request">Dados para criação do usuário</param>
        /// <response code="201">Usuário criado com sucesso</response>
        /// <response code="400">Dados inválidos</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateUserRequest request)
        {
            var result = await _usersApplication.CreateAsync(request);

            if (result)
                return StatusCode(StatusCodes.Status201Created);

            return BadRequest(new ProblemDetails
            {
                Title = "Erro ao criar usuário",
                Detail = "Não foi possível criar o usuário",
                Status = StatusCodes.Status400BadRequest
            });
        }
    }
}
