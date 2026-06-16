using System.Collections.Concurrent;
using System.Reflection;

public sealed class RuleEngine
{
    private readonly IEnumerable<IRule> _rules;

    private static readonly ConcurrentDictionary<Type, FeatureFlagAttribute?> _cache = new();

    public RuleEngine(IEnumerable<IRule> rules) => _rules = rules;

    public void Run(Context ctx)
    {
        foreach (var rule in _rules)
        {
            var flag = _cache.GetOrAdd(
                rule.GetType(),
                t => t.GetCustomAttribute<FeatureFlagAttribute>());

            if (flag is not null && !flag.IsEnabled)
                continue;

            if (rule.Matches(ctx))
                rule.Execute(ctx);
        }
    }
}