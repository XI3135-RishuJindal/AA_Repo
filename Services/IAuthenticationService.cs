using ApiGateway.Models;

namespace ApiGateway.Services
{
    public interface IAuthenticationService
    {
        Task<AuthenticationResponse?> AuthenticateAsync(AuthenticationRequest request);
    }
}