namespace SIGT.Municipal.Core.Security;

public class JwtOptions
{
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "SIGT.Municipal.Api";
    public string Audience { get; set; } = "SIGT.Municipal.Client";
    public int AccessTokenExpirationMinutes { get; set; } = 60;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}
