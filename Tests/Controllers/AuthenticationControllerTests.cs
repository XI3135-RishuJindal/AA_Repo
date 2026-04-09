using ApiGateway.Controllers;
using ApiGateway.Models;
using ApiGateway.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ApiGateway.Tests.Controllers
{
    public class AuthenticationControllerTests
    {
        private readonly Mock<IAuthenticationService> _mockAuthService;
        private readonly Mock<ILogger<AuthenticationController>> _mockLogger;
        private readonly AuthenticationController _controller;

        public AuthenticationControllerTests()
        {
            _mockAuthService = new Mock<IAuthenticationService>();
            _mockLogger = new Mock<ILogger<AuthenticationController>>();
            _controller = new AuthenticationController(_mockAuthService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task Authenticate_ValidCredentials_ReturnsOkWithToken()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "testuser", Password = "testpass" };
            var expectedResponse = new AuthenticationResponse { Token = "test-token" };
            _mockAuthService.Setup(x => x.AuthenticateAsync(request)).ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.Authenticate(request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var response = Assert.IsType<AuthenticationResponse>(okResult.Value);
            Assert.Equal("test-token", response.Token);
        }

        [Fact]
        public async Task Authenticate_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "testuser", Password = "wrongpass" };
            _mockAuthService.Setup(x => x.AuthenticateAsync(request)).ReturnsAsync((AuthenticationResponse?)null);

            // Act
            var result = await _controller.Authenticate(request);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            var response = Assert.IsType<ErrorResponse>(unauthorizedResult.Value);
            Assert.Equal("Invalid credentials", response.Error);
        }

        [Fact]
        public async Task Authenticate_NullRequest_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.Authenticate(null!);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var response = Assert.IsType<ErrorResponse>(badRequestResult.Value);
            Assert.Equal("Invalid request", response.Error);
        }

        [Fact]
        public async Task Authenticate_EmptyUsername_ReturnsBadRequest()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "", Password = "testpass" };

            // Act
            var result = await _controller.Authenticate(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var response = Assert.IsType<ErrorResponse>(badRequestResult.Value);
            Assert.Equal("Username and password are required", response.Error);
        }

        [Fact]
        public async Task Authenticate_EmptyPassword_ReturnsBadRequest()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "testuser", Password = "" };

            // Act
            var result = await _controller.Authenticate(request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var response = Assert.IsType<ErrorResponse>(badRequestResult.Value);
            Assert.Equal("Username and password are required", response.Error);
        }

        [Fact]
        public async Task Authenticate_ServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var request = new AuthenticationRequest { Username = "testuser", Password = "testpass" };
            _mockAuthService.Setup(x => x.AuthenticateAsync(request)).ThrowsAsync(new Exception("Service error"));

            // Act
            var result = await _controller.Authenticate(request);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            var response = Assert.IsType<ErrorResponse>(statusCodeResult.Value);
            Assert.Equal("Internal server error", response.Error);
        }
    }
}