using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using MyApp.Api.Configuration;
using MyApp.Api.Services;
using MyApp.Domain.Entities;

namespace MyApp.Tests.Services
{
    public class TokenServiceTests
    {
        [Fact]
        public void GenerateToken_ValidConfig_ReturnsJwtToken()
        {
            var options = Options.Create(new JwtOptions
            {
                SecretKey = "this-is-a-test-secret-key-that-is-at-least-256-bits-long-for-hmac",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 30
            });
            var service = new TokenService(options);
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = "testuser",
                Email = "test@example.com"
            };

            var token = service.GenerateToken(user);

            Assert.NotNull(token);
            Assert.NotEmpty(token);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            Assert.Equal("TestIssuer", jwtToken.Issuer);
            Assert.Contains(jwtToken.Audiences, a => a == "TestAudience");
        }

        [Fact]
        public void GenerateToken_EmptySecretKey_ThrowsInvalidOperationException()
        {
            var options = Options.Create(new JwtOptions
            {
                SecretKey = "",
                Issuer = "TestIssuer",
                Audience = "TestAudience"
            });
            var service = new TokenService(options);
            var user = new User { Id = Guid.NewGuid(), Username = "test", Email = "test@test.com" };

            Assert.Throws<InvalidOperationException>(() => service.GenerateToken(user));
        }

        [Fact]
        public void GenerateToken_ContainsCorrectClaims()
        {
            var options = Options.Create(new JwtOptions
            {
                SecretKey = "this-is-a-test-secret-key-that-is-at-least-256-bits-long-for-hmac",
                Issuer = "TestIssuer",
                Audience = "TestAudience",
                ExpirationMinutes = 60
            });
            var service = new TokenService(options);
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                Username = "claimuser",
                Email = "claims@example.com"
            };

            var token = service.GenerateToken(user);

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            Assert.Equal(userId.ToString(), jwtToken.Subject);
            Assert.Contains(jwtToken.Claims, c => c.Type == JwtRegisteredClaimNames.Email && c.Value == "claims@example.com");
            Assert.Contains(jwtToken.Claims, c => c.Type == JwtRegisteredClaimNames.UniqueName && c.Value == "claimuser");
        }
    }
}
