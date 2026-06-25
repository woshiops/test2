using MyApp.Api.Configuration;

namespace MyApp.Tests.Configuration
{
    public class OptionsTests
    {
        [Fact]
        public void JwtOptions_DefaultValues()
        {
            var options = new JwtOptions();

            Assert.Equal(string.Empty, options.SecretKey);
            Assert.Equal(string.Empty, options.Issuer);
            Assert.Equal(string.Empty, options.Audience);
            Assert.Equal(60, options.ExpirationMinutes);
            Assert.Equal("Jwt", JwtOptions.SectionName);
        }

        [Fact]
        public void JwtOptions_SetValues()
        {
            var options = new JwtOptions
            {
                SecretKey = "my-secret",
                Issuer = "my-issuer",
                Audience = "my-audience",
                ExpirationMinutes = 120
            };

            Assert.Equal("my-secret", options.SecretKey);
            Assert.Equal("my-issuer", options.Issuer);
            Assert.Equal("my-audience", options.Audience);
            Assert.Equal(120, options.ExpirationMinutes);
        }

        [Fact]
        public void RateLimitingOptions_DefaultValues()
        {
            var options = new RateLimitingOptions();

            Assert.Equal(100, options.PermitLimit);
            Assert.Equal(60, options.WindowInSeconds);
            Assert.Equal(10, options.QueueLimit);
            Assert.Equal("RateLimiting", RateLimitingOptions.SectionName);
        }

        [Fact]
        public void RateLimitingOptions_SetValues()
        {
            var options = new RateLimitingOptions
            {
                PermitLimit = 200,
                WindowInSeconds = 120,
                QueueLimit = 50
            };

            Assert.Equal(200, options.PermitLimit);
            Assert.Equal(120, options.WindowInSeconds);
            Assert.Equal(50, options.QueueLimit);
        }
    }
}
