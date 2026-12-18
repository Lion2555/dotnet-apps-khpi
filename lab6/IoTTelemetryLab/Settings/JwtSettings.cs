namespace IoTTelemetryLab.Settings;

/// <summary>
/// Налаштування випуску та перевірки JWT-токенів із секції Jwt файлу appsettings.json.
/// </summary>
public class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public int ExpiresMinutes { get; set; } = 60;
}