#pragma warning disable MEAI001 // Microsoft.Extensions.AI decision APIs are experimental.

using System.ComponentModel;
using ElBruno.AI.Decisions;
using ElBruno.AI.Decisions.Jev;
using Jev.Samples;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

return await SampleConfiguration.RunAsync(args, async (jev, cancellationToken) =>
{
    var native = new JevDecisionClientAdapter(jev);
    var services = new ServiceCollection();
    services.AddLogging();
    services.AddSingleton<ElBruno.AI.Decisions.IDecisionClient>(native);
    services.AddDecisionClient(sp => sp.GetRequiredService<ElBruno.AI.Decisions.IDecisionClient>().AsIDecisionClient())
        .UseLogging();
    using ServiceProvider provider = services.BuildServiceProvider();
    var client = provider.GetRequiredService<Microsoft.Extensions.AI.IDecisionClient>();
    var definition = DecisionDefinition<TicketDecision>.Create(builder =>
    {
        builder.Choice(result => result.Category);
        builder.BinaryProbability(result => result.ReviewProbability, "Does this ticket need human review?");
    });

    DecisionResponse<TicketDecision> response = await client.GetDecisionAsync(
        new SupportTicket("A customer disputes an invoice."), definition, cancellationToken: cancellationToken);
    Console.WriteLine($"Category: {response.Result.Category}; review probability: {response.Result.ReviewProbability:F2}");
});

public sealed record SupportTicket(string Text);

public sealed record TicketDecision(
    [Description("Classify the customer request.")] TicketCategory Category,
    double ReviewProbability);

public enum TicketCategory
{
    [Description("Billing and payment questions.")] Billing,
    [Description("Product problems.")] Technical,
}
