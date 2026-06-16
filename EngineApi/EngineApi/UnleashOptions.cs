public sealed class UnleashOptions
{
    public const string Section = "Unleash";

    public string AppName { get; set; } = "EngineApi";
    public string Server { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public int FetchIntervalSeconds { get; set; } = 30;
}
