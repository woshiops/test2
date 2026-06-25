namespace MyApp.Api.Configuration
{
    public class RateLimitingOptions
    {
        public const string SectionName = "RateLimiting";

        public int PermitLimit { get; set; } = 100;
        public int WindowInSeconds { get; set; } = 60;
        public int QueueLimit { get; set; } = 10;
    }
}
