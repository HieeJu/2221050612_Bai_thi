namespace DemoMVC.Models.Process;

public sealed class MailSettings
{
    public string Mail { get; set; } = string.Empty;
    public string DisplayName { get; set; } = "DemoMVC";
    public string Password { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
}
