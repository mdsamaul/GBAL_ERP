namespace GCTL.Data.Email;

public sealed class EmailSmtpOptions
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromAddress { get; set; } = string.Empty;
    public string FromDisplayName { get; set; } = "GCTL ERP";
    public bool UseSslOnConnect { get; set; }
    public int TimeoutSeconds { get; set; } = 15;
}
