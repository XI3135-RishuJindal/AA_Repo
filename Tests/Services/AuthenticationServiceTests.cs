using ApiGateway.Models;
using ApiGateway.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ApiGateway.Tests.Services
{
    public class AuthenticationServiceTests
    {
        private readonly Mock<ILogger<AuthenticationService>> _mockLogger;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly AuthenticationService _service;

        public AuthenticationServiceTests()
        {
            _mockLogger = new Mock<ILogger<AuthenticationService>>();
            _mockConfiguration = new Mock<IConfiguration>();
            _mockConfiguration.Setup(x => x["Jwt:Key"]).Returns("test-secret-key-that-is-long-enough-for-hmac-sha256");
            _service = new AuthenticationService(_mockLogger.Object, _mockConfiguration.Object);
        }

        [Fact]
        public async Task AuthenticateAsync_ValidCredentials_ReturnsToken()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "testuser", Password = "testpass" };

            // Act
            var result = await _service.AuthenticateAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.NotEmpty(result.Token);
        }

        [Fact]
        public async Task AuthenticateAsync_EmptyUsername_ReturnsNull()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "", Password = "testpass" };

            // Act
            var result = await _service.AuthenticateAsync(request);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AuthenticateAsync_EmptyPassword_ReturnsNull()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "testuser", Password = "" };

            // Act
            var result = await _service.AuthenticateAsync(request);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AuthenticateAsync_BothEmpty_ReturnsNull()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "", Password = "" };

            // Act
            var result = await _service.AuthenticateAsync(request);

            // Assert
            Assert.Null(result);
        }
    }
}