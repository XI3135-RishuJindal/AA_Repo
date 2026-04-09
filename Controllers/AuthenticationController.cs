using ApiGateway.Models;
using ApiGateway.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    [ApiController]
    [Route("api")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly ILogger<AuthenticationController> _logger;

        public AuthenticationController(IAuthenticationService authenticationService, ILogger<AuthenticationController> logger)
        {
            _authenticationService = authenticationService;
            _logger = logger;
        }

        /// <summary>
        /// Authenticate a user and return a JWT token
        /// </summary>
        /// <param name="request">Authentication request containing username and password</param>
        /// <returns>Authentication response with token or error</returns>
        [HttpPost("authenticate")]
        [ProducesResponseType(typeof(AuthenticationResponse), 200)]
        [ProducesResponseType(typeof(ErrorResponse), 401)]
        [ProducesResponseType(typeof(ErrorResponse), 400)]
        public async Task<IActionResult> Authenticate([FromBody] AuthenticationRequest request)
        {
            try
            {
                if (request == null)
                {
                    _logger.LogWarning("Authentication request is null");
                    return BadRequest(new ErrorResponse { Error = "Invalid request" });
                }

                if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                {
                    _logger.LogWarning("Authentication request missing username or password");
                    return BadRequest(new ErrorResponse { Error = "Username and password are required" });
                }

                var result = await _authenticationService.AuthenticateAsync(request);
                
                if (result != null)
                {
                    return Ok(result);
                }

                return Unauthorized(new ErrorResponse { Error = "Invalid credentials" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during authentication");
                return StatusCode(500, new ErrorResponse { Error = "Internal server error" });
            }
        }
    }
}