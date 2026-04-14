using Microsoft.AspNetCore.Mvc;
using Supplier.Application.DTOs;
using Supplier.Application.Interfaces;

namespace Supplier.Backend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthApplication _authApplication;

        public AuthController(IAuthApplication authApplication)
        {
            _authApplication = authApplication;
        }

        /// <summary>
        /// Realiza autenticação do usuário
        /// </summary>
        /// <param name="request">Credenciais de acesso</param>
        /// <returns>Token JWT</returns>
        /// <response code="200">Autenticado com sucesso</response>
        /// <response code="401">Credenciais inválidas</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> LoginAsync([FromBody] AuthRequest request)
        {
            string accessToken = await _authApplication.LoginAsync(request);

            if (accessToken == null)
                return Unauthorized("Usuário ou senha inválidos");

            return Ok(accessToken);
        }
    }
}
