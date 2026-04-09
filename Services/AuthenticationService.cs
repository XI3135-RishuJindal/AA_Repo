using ApiGateway.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ApiGateway.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ILogger<AuthenticationService> _logger;
        private readonly IConfiguration _configuration;

        public AuthenticationService(ILogger<AuthenticationService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<AuthenticationResponse?> AuthenticateAsync(AuthenticationRequest request)
        {
            _logger.LogInformation("Attempting to authenticate user: {Username}", request.Username);

            // TODO: Replace with actual authentication logic against backend service
            // For now, using simple validation for testing purposes
            if (await ValidateCredentialsAsync(request.Username, request.Password))
            {
                var token = GenerateJwtToken(request.Username);
                _logger.LogInformation("Authentication successful for user: {Username}", request.Username);
                return new AuthenticationResponse { Token = token };
            }

            _logger.LogWarning("Authentication failed for user: {Username}", request.Username);
            return null;
        }

        private async Task<bool> ValidateCredentialsAsync(string username, string password)
        {
            // TODO: Implement actual validation against backend authentication service
            // For testing purposes, accept any non-empty credentials
            await Task.Delay(100); // Simulate async operation
            return !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password);
        }

        private string GenerateJwtToken(string username)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"] ?? "your-secret-key-here-make-it-long-enough");
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}