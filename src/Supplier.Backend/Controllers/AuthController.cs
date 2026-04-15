using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Supplier.Application.DTOs;
using Supplier.Application.DTOs.Response;
using Supplier.Application.Interfaces;

namespace Supplier.Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthController(IAuthApplication authApplication) : ControllerBase
    {
        private readonly IAuthApplication _authApplication = authApplication;

        /// <summary>
        /// Realiza autenticação do usuário
        /// </summary>
        /// <param name="request">Credenciais de acesso</param>
        /// <returns>Token JWT</returns>
        /// <response code="200">Autenticado com sucesso</response>
        /// <response code="401">Credenciais inválidas</response>
        [HttpPost]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> LoginAsync(
            [FromBody] AuthRequest request,
            CancellationToken cancellationToken)
        {
            AccessTokenResponse? accessToken = await _authApplication.LoginAsync(request, cancellationToken);

            if (accessToken == default)
                return Unauthorized("Usuário ou senha inválidos");

            return Ok(accessToken);
        }
    }
}
