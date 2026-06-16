[FeatureFlag("IsFeatureEnable")]
public sealed class DescontoProgressivoRule : IRule
{
    public bool Matches(Context ctx) => ctx.OrderTotal >= 100;
    public void Execute(Context ctx) => ctx.Discount += ctx.OrderTotal * 0.10m;
}
