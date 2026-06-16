using System.Reflection;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class FeatureFlagAttribute : Attribute
{
    public string Name { get; }
    public bool DefaultWhenDisabled { get; }

    public FeatureFlagAttribute(string name, bool defaultWhenDisabled = false)
    {
        Name = name;
        DefaultWhenDisabled = defaultWhenDisabled;
    }

    public bool IsEnabled => FeatureToggle.IsEnabled(Name, DefaultWhenDisabled);
}