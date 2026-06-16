using Unleash;

public static class FeatureToggle
{
    private static IUnleash? _unleash;

    public static void Configure(IUnleash unleash) => _unleash = unleash;

    internal static bool IsEnabled(string name, bool defaultValue)
    {
        return _unleash?.IsEnabled(name, defaultValue) ?? defaultValue;
    }
}