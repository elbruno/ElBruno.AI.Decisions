#pragma warning disable MEAI001 // The Microsoft.Extensions.AI decision API is experimental.

using System.ComponentModel;
using ElBruno.AI.Decisions;
using ElBruno.AI.Decisions.Ollama;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NativeDecisionClient = ElBruno.AI.Decisions.IDecisionClient;
using StandardDecisionClient = Microsoft.Extensions.AI.IDecisionClient;

bool offline = args.Contains("--offline", StringComparer.Ordinal);
string Arg(string name, string fallback)
{
    int index = Array.IndexOf(args, name);
    return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
}

string model = Arg("--model", "nimble");
var services = new ServiceCollection();
services.AddLogging(builder => builder.SetMinimumLevel(LogLevel.Warning));
services.AddSingleton<NativeDecisionClient>(_ => offline
    ? new SyntheticDecisionClient()
    : new OllamaDecisionClient(new OllamaDecisionOptions
    {
        Model = model,
        Endpoint = new Uri(Arg("--endpoint", "http://localhost:11434/"))
    }));
services.AddDecisionClient(provider => provider.GetRequiredService<NativeDecisionClient>()
        .AsIDecisionClient(new DecisionClientMetadata(offline ? "synthetic" : "ollama", defaultModelId: offline ? "synthetic" : model)))
    .UseLogging();

using ServiceProvider provider = services.BuildServiceProvider();
StandardDecisionClient client = provider.GetRequiredService<StandardDecisionClient>();
if (offline)
{
    Console.WriteLine("OFFLINE: synthetic decisions, no model or network calls.");
}

var definition = DecisionDefinition<TicketDecision>.Create(builder =>
{
    builder.Choice(result => result.Category);
    builder.BinaryProbability(result => result.RefundProbability, "Is the customer asking for a refund?");
    builder.ExpectedScore(result => result.Urgency,
    [
        new("low", "Can wait for normal processing."),
        new("medium", "Should be handled today."),
        new("high", "Needs immediate attention.")
    ]);
});

DecisionResponse<TicketDecision> response = await client.GetDecisionAsync(
    new SupportTicket("T-1001", "I was charged twice and want a refund."), definition);
Console.WriteLine($"Category: {response.Result.Category}");
Console.WriteLine($"Refund probability: {response.Result.RefundProbability:P0}");
Console.WriteLine($"Expected urgency: {response.Result.Urgency:F2} of 2");

public sealed record SupportTicket(string Id, string Text);
public sealed record TicketDecision(
    [Description("Classify the customer's main concern.")] TicketCategory Category,
    double RefundProbability,
    [Description("Rate how urgent the ticket is.")] double Urgency);

public enum TicketCategory
{
    [Description("Payment, invoice, or charge concerns.")] Billing,
    [Description("Product defects, errors, or outages.")] Technical
}

sealed class SyntheticDecisionClient : NativeDecisionClient
{
    public Task<ChoiceDecision> ChooseAsync(string input, string instructions, IReadOnlyDictionary<string, string?> options, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string first = options.Keys.First();
        return Task.FromResult(new ChoiceDecision(first, options.Keys.ToDictionary(key => key, key => key == first ? 0.8 : 0.2), 0.6));
    }

    public Task<ScoreDecision> ScoreAsync(string input, string instructions, IReadOnlyList<string> rubric, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new ScoreDecision([0.1, 0.2, 0.7]));
    }

    public Task<AssessmentDecision> AssessAsync(string input, string proposition, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new AssessmentDecision(0.9));
    }
}
