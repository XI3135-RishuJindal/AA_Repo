using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AuthenticationService
{
    public interface IAuthenticationService
    {
        Task<AuthenticationResult> AuthenticateAsync(string username, string password);
    }

    public class AuthenticationService : IAuthenticationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthenticationService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        // TODO: Replace with actual user store or external authentication service
        private readonly Dictionary<string, string> _users = new()
        {
            { "admin", "password123" },
            { "user", "userpass" },
            { "test", "testpass" }
        };

        public AuthenticationService(
            IConfiguration configuration,
            ILogger<AuthenticationService> logger,
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<AuthenticationResult> AuthenticateAsync(string username, string password)
        {
            _logger.LogInformation("Validating credentials for user: {Username}", username);

            try
            {
                // TODO: Replace with actual backend authentication service call
                // For now, using in-memory validation as per testing requirements
                var isValid = await ValidateCredentialsAsync(username, password);

                if (isValid)
                {
                    var token = GenerateJwtToken(username);
                    _logger.LogInformation("Token generated successfully for user: {Username}", username);
                    
                    return new AuthenticationResult
                    {
                        IsSuccess = true,
                        Token = token
                    };
                }
                else
                {
                    _logger.LogWarning("Invalid credentials provided for user: {Username}", username);
                    return new AuthenticationResult
                    {
                        IsSuccess = false,
                        ErrorMessage = "Invalid credentials"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during authentication for user: {Username}", username);
                return new AuthenticationResult
                {
                    IsSuccess = false,
                    ErrorMessage = "Authentication service error"
                };
            }
        }

        private async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            // TODO: Replace with actual backend service call
            // Simulating async operation for future backend integration
            await Task.Delay(100);

            // For testing purposes, using in-memory user store
            if (_users.TryGetValue(username, out var storedPassword))
            {
                return storedPassword == password;
            }

            return false;
        }

        private string GenerateJwtToken(string username)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? "DefaultSecretKeyForTesting123456789";
            var issuer = jwtSettings["Issuer"] ?? "AuthenticationService";
            var audience = jwtSettings["Audience"] ?? "ApiGateway";
            var expiryMinutes = int.Parse(jwtSettings["ExpiryMinutes"] ?? "60");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.NameIdentifier, username),
                new Claim("service_id", "SEC-01"),
                new Claim("org_id", "95bd4e80-e002-4fe5-ab71-fa85aad9fec8"),
                new Claim("project_id", "c146ce5e-9e07-49d9-8d30-a184f2c17e32"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class AuthenticationResult
    {
        public bool IsSuccess { get; set; }
        public string Token { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}