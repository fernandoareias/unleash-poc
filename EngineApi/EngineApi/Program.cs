using Unleash;

var builder = WebApplication.CreateBuilder(args);

var unleashOptions = builder.Configuration
    .GetSection(UnleashOptions.Section)
    .Get<UnleashOptions>()
    ?? throw new InvalidOperationException($"Seção '{UnleashOptions.Section}' ausente no appsettings.");

builder.Services.AddSingleton<IUnleash>(_ => new DefaultUnleash(new UnleashSettings
{
    AppName = unleashOptions.AppName,
    UnleashApi = new Uri(unleashOptions.Server),
    FetchTogglesInterval = TimeSpan.FromSeconds(unleashOptions.FetchIntervalSeconds),
    CustomHttpHeaders = new Dictionary<string, string>
    {
        ["Authorization"] = unleashOptions.Token
    }
}));

foreach (var ruleType in typeof(Program).Assembly.GetTypes()
    .Where(t => t is { IsClass: true, IsAbstract: false } && t.IsAssignableTo(typeof(IRule))))
{
    builder.Services.AddTransient(typeof(IRule), ruleType);
}

builder.Services.AddTransient<RuleEngine>();

var app = builder.Build();

FeatureToggle.Configure(app.Services.GetRequiredService<IUnleash>());

app.UseHttpsRedirection();

app.MapPost("/orders/evaluate", (OrderRequest req, RuleEngine engine) =>
{
    var ctx = new Context { CustomerId = req.CustomerId, OrderTotal = req.Total };
    engine.Run(ctx);
    return Results.Ok(new { customerId = ctx.CustomerId, orderTotal = ctx.OrderTotal, discount = ctx.Discount });
})
.WithName("EvaluateOrder");

app.Run();

record OrderRequest(string CustomerId, decimal Total);
