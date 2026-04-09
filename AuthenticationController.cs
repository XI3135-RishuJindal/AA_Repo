using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace AuthenticationService.Controllers
{
    [ApiController]
    [Route("api")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly ILogger<AuthenticationController> _logger;

        public AuthenticationController(
            IAuthenticationService authenticationService,
            ILogger<AuthenticationController> logger)
        {
            _authenticationService = authenticationService;
            _logger = logger;
        }

        /// <summary>
        /// Authenticate a user and return a token
        /// </summary>
        /// <param name="request">Authentication request containing username and password</param>
        /// <returns>Authentication response with token or error</returns>
        [HttpPost("authenticate")]
        public async Task<IActionResult> Authenticate([FromBody] AuthenticationRequest request)
        {
            _logger.LogInformation("Authentication request received for user: {Username}", request?.Username);

            try
            {
                if (request == null || string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                {
                    _logger.LogWarning("Invalid authentication request - missing username or password");
                    return BadRequest(new { error = "Username and password are required" });
                }

                var result = await _authenticationService.AuthenticateAsync(request.Username, request.Password);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("Authentication successful for user: {Username}", request.Username);
                    return Ok(new { token = result.Token });
                }
                else
                {
                    _logger.LogWarning("Authentication failed for user: {Username}", request.Username);
                    return Unauthorized(new { error = "Invalid credentials" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during authentication for user: {Username}", request?.Username);
                return StatusCode(500, new { error = "Internal server error" });
            }
        }
    }

    public class AuthenticationRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AuthenticationResult
    {
        public bool IsSuccess { get; set; }
        public string Token { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}