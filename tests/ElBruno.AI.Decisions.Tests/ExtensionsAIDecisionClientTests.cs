#pragma warning disable MEAI001 // Microsoft.Extensions.AI decision abstractions are experimental.

using System.Text.Json;
using Microsoft.Extensions.AI;

namespace ElBruno.AI.Decisions.Tests;

public sealed class ExtensionsAIDecisionClientTests
{
    private sealed class FakeDecisions : IDecisionClient, IDisposable
    {
        public List<string> Calls { get; } = [];
        public string? Input { get; private set; }
        public string? Instructions { get; private set; }
        public IReadOnlyDictionary<string, string?>? Options { get; private set; }
        public IReadOnlyList<string>? Rubric { get; private set; }
        public DecisionUsage? Usage { get; set; } = new(10, 1, 11);
        public IReadOnlyList<double> LevelProbabilities { get; set; } = [.1, .2, .7];
        public ChoiceDecision? ChoiceResult { get; set; }
        public Action? OnCall { get; set; }
        public Exception? Error { get; set; }
        public List<CancellationToken> CancellationTokens { get; } = [];
        public bool Disposed { get; private set; }

        public Task<ChoiceDecision> ChooseAsync(string input, string instructions, IReadOnlyDictionary<string, string?> options, CancellationToken cancellationToken = default)
        {
            RecordCall();
            (Input, Instructions, Options) = (input, instructions, options);
            CancellationTokens.Add(cancellationToken);
            Calls.Add("choose");
            return Task.FromResult(ChoiceResult ?? new ChoiceDecision("billing", new Dictionary<string, double> { ["billing"] = .8, ["technical"] = .2 }, .75, Usage));
        }

        public Task<ScoreDecision> ScoreAsync(string input, string instructions, IReadOnlyList<string> rubric, CancellationToken cancellationToken = default)
        {
            RecordCall();
            (Input, Instructions, Rubric) = (input, instructions, rubric);
            CancellationTokens.Add(cancellationToken);
            Calls.Add("score");
            return Task.FromResult(new ScoreDecision(LevelProbabilities, Usage));
        }

        public Task<AssessmentDecision> AssessAsync(string input, string proposition, CancellationToken cancellationToken = default)
        {
            RecordCall();
            (Input, Instructions) = (input, proposition);
            CancellationTokens.Add(cancellationToken);
            Calls.Add("assess");
            return Task.FromResult(new AssessmentDecision(.9, Usage));
        }

        private void RecordCall()
        {
            if (Error is not null) throw Error;
            OnCall?.Invoke();
        }

        public void Dispose() => Disposed = true;
    }

    private static readonly ChoiceDecisionQuestion Category = new("category",
        [new DecisionCandidate("billing", "Payments and invoices"), new DecisionCandidate("technical", "Product problems")],
        "Choose the ticket category.");

    private static readonly ScoreDecisionQuestion Urgency = new("urgency",
        [new DecisionScoreLevel("low", "Can wait"), new DecisionScoreLevel("medium", "Needs attention"), new DecisionScoreLevel("high", "Blocking")],
        "Rate the urgency.");

    private static readonly BinaryDecisionQuestion Refund = new("refund", "The customer asks for a refund.");

    private static DecisionRequest Request(params DecisionQuestion[] questions) =>
        new(questions) { Contents = [new TextContent("I was charged twice.")] };

    [Fact]
    public async Task AnswersEachQuestionKindInOrder()
    {
        var native = new FakeDecisions();
        using var client = native.AsIDecisionClient(new DecisionClientMetadata(defaultModelId: "decision-model"));

        DecisionResponse response = await client.GetDecisionAsync(Request(Category, Urgency, Refund));

        Assert.Equal(["choose", "score", "assess"], native.Calls);
        Assert.Equal("decision-model", response.ModelId);

        var category = Assert.IsType<ChoiceDecisionAnswer>(response.GetAnswer("category"));
        Assert.Equal("billing", category.SelectedCandidateId);
        Assert.Equal(.8, Assert.Single(category.Probabilities, p => p.Id == "billing").Value);
        Assert.Equal(.75, category.AdditionalProperties!["confidence"]);
        Assert.IsType<ChoiceDecision>(category.RawRepresentation);

        var urgency = Assert.IsType<ScoreDecisionAnswer>(response.GetAnswer("urgency"));
        Assert.Equal(["low", "medium", "high"], urgency.Probabilities.Select(p => p.Id));
        Assert.Equal(1.6, urgency.Score!.Value, 6);
        Assert.Equal(urgency.Score!.Value, urgency.GetExpectedScore(Urgency)!.Value, 6);

        Assert.Equal(.9, Assert.IsType<BinaryDecisionAnswer>(response.GetAnswer("refund")).TrueProbability);
    }

    [Fact]
    public async Task SendsTextInputsToTheNativeClient()
    {
        var native = new FakeDecisions();
        using var client = native.AsIDecisionClient();
        var request = new DecisionRequest([Category])
        {
            State = JsonSerializer.SerializeToElement(new { plan = "pro" }),
            Contents = [new TextContent("I was "), new TextContent("charged twice.")],
        };

        await client.GetDecisionAsync(request);

        Assert.Equal("{\"plan\":\"pro\"}\nI was charged twice.", native.Input);
        Assert.Equal("Choose the ticket category.", native.Instructions);
        Assert.Equal("Payments and invoices", native.Options!["billing"]);

        await client.GetDecisionAsync(new DecisionRequest([Urgency]) { State = JsonSerializer.SerializeToElement("Site is down") });

        Assert.Equal("Site is down", native.Input);
        Assert.Equal(["Can wait", "Needs attention", "Blocking"], native.Rubric);
    }

    [Fact]
    public async Task SumsUsageAndKeepsUnknownCountsUnknown()
    {
        var native = new FakeDecisions();
        using var client = native.AsIDecisionClient();

        UsageDetails usage = (await client.GetDecisionAsync(Request(Category, Refund))).Usage!;

        Assert.Equal(20, usage.InputTokenCount);
        Assert.Equal(2, usage.OutputTokenCount);
        Assert.Equal(22, usage.TotalTokenCount);
        Assert.Null(usage.ReasoningTokenCount);

        native.Usage = null;
        Assert.Null((await client.GetDecisionAsync(Request(Category))).Usage);
    }

    [Fact]
    public async Task RejectsWhatTheNativeApiCannotRepresent()
    {
        var native = new FakeDecisions();
        using var client = native.AsIDecisionClient(new DecisionClientMetadata(defaultModelId: "decision-model"));

        var image = new DecisionRequest([Category]) { Contents = [new DataContent(new byte[] { 1 }, "image/png")] };
        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(image));
        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(Request(new BinaryDecisionQuestion("refund", "Refund?", trueDescription: "Asks for money back"))));
        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(Request(new ChoiceDecisionQuestion("category", Category.Candidates))));
        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(Request(Category), new DecisionOptions { ModelId = "other-model" }));
        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(Request(Category), new DecisionOptions
        {
            AdditionalProperties = new() { ["providerSetting"] = "value" },
        }));
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetDecisionAsync(new DecisionRequest([Category])));

        Assert.Empty(native.Calls);
    }

    [Fact]
    public async Task PassesCancellationAndDoesNotOwnNativeClient()
    {
        var native = new FakeDecisions();
        using var cancellation = new CancellationTokenSource();
        var client = native.AsIDecisionClient();

        await client.GetDecisionAsync(Request(Category, Urgency, Refund), cancellationToken: cancellation.Token);
        Assert.Equal([cancellation.Token, cancellation.Token, cancellation.Token], native.CancellationTokens);

        client.Dispose();
        Assert.False(native.Disposed);
    }

    [Fact]
    public async Task RejectsUnsupportedLaterQuestionBeforeCallingProvider()
    {
        var native = new FakeDecisions();
        using var client = native.AsIDecisionClient();
        var unsupported = new BinaryDecisionQuestion("later", "Is it valid?", trueDescription: "Yes");

        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(Request(Refund, unsupported)));
        Assert.Empty(native.Calls);
    }

    [Fact]
    public async Task RejectsUnsupportedChoiceAndScoreShapesBeforeCallingProvider()
    {
        var native = new FakeDecisions();
        using var client = native.AsIDecisionClient();
        var singleChoice = new ChoiceDecisionQuestion("single", [new DecisionCandidate("only", "Only option")], "Choose.");
        var manyLevels = new ScoreDecisionQuestion("many",
            Enumerable.Range(0, 11).Select(i => new DecisionScoreLevel(i.ToString(), $"Level {i}")).ToArray(), "Score.");
        var emptyLevel = new ScoreDecisionQuestion("empty",
            [new DecisionScoreLevel("a", [new TextContent(" ")]), new DecisionScoreLevel("b", "Valid")], "Score.");

        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(Request(Refund, singleChoice)));
        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(Request(Refund, manyLevels)));
        await Assert.ThrowsAsync<NotSupportedException>(() => client.GetDecisionAsync(Request(Refund, emptyLevel)));
        Assert.Empty(native.Calls);
    }

    [Fact]
    public async Task SnapshotsQuestionTextBeforeProviderCalls()
    {
        var text = new TextContent("Original proposition");
        var native = new FakeDecisions { OnCall = () => text.Text = "Changed proposition" };
        using var client = native.AsIDecisionClient();

        await client.GetDecisionAsync(Request(Refund, new BinaryDecisionQuestion("second", [text])));

        Assert.Equal("Original proposition", native.Instructions);
    }

    [Fact]
    public async Task RejectsProviderChoiceOutsideRequestedCandidates()
    {
        var native = new FakeDecisions
        {
            ChoiceResult = new ChoiceDecision("unknown", new Dictionary<string, double> { ["unknown"] = 1 })
        };
        using var client = native.AsIDecisionClient();

        await Assert.ThrowsAsync<DecisionException>(() => client.GetDecisionAsync(Request(Category)));
        native.ChoiceResult = new ChoiceDecision("billing", new Dictionary<string, double> { ["billing"] = .9, ["unknown"] = .1 });
        await Assert.ThrowsAsync<DecisionException>(() => client.GetDecisionAsync(Request(Category)));
    }

    [Fact]
    public async Task RejectsOverflowInAggregatedUsage()
    {
        var native = new FakeDecisions { Usage = new DecisionUsage(inputTokens: long.MaxValue) };
        using var client = native.AsIDecisionClient();
        await Assert.ThrowsAsync<DecisionException>(() => client.GetDecisionAsync(Request(Refund, Category)));
    }

    [Fact]
    public async Task ZeroScoreDistributionHasNoExpectedScore()
    {
        var native = new FakeDecisions { LevelProbabilities = [0, 0, 0] };
        using var client = native.AsIDecisionClient();
        var answer = Assert.IsType<ScoreDecisionAnswer>((await client.GetDecisionAsync(Request(Urgency))).GetAnswer("urgency"));

        Assert.Null(answer.Score);
        Assert.Null(answer.GetExpectedScore(Urgency));
    }

    [Fact]
    public async Task PropagatesCancellationAndStopsBeforeNextQuestion()
    {
        using var cancellation = new CancellationTokenSource();
        var native = new FakeDecisions { OnCall = cancellation.Cancel };
        using var client = native.AsIDecisionClient();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetDecisionAsync(Request(Category, Refund), cancellationToken: cancellation.Token));
        Assert.Equal([cancellation.Token], native.CancellationTokens);
        Assert.Equal(["choose"], native.Calls);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.GetDecisionAsync(Request(Category), cancellationToken: cancellation.Token));
        Assert.Single(native.Calls);
    }

    [Fact]
    public async Task PropagatesProviderErrors()
    {
        var error = new InvalidOperationException("provider error");
        var native = new FakeDecisions { Error = error };
        using var client = native.AsIDecisionClient();
        Assert.Same(error, await Assert.ThrowsAsync<InvalidOperationException>(() => client.GetDecisionAsync(Request(Refund))));
    }

    [Fact]
    public async Task MapsExplicitRefusalAndContinuesRemainingQuestions()
    {
        int calls = 0;
        var native = new FakeDecisions
        {
            OnCall = () =>
            {
                if (calls++ == 0) throw new DecisionException("Refused") { IsRefusal = true };
            }
        };
        using var client = native.AsIDecisionClient();

        DecisionResponse response = await client.GetDecisionAsync(Request(Refund, Category));

        var refusal = Assert.IsType<UnansweredDecisionAnswer>(response.GetAnswer("refund"));
        Assert.Equal(DecisionKind.Binary, refusal.Kind);
        Assert.Equal(DecisionUnansweredReason.Refusal, refusal.Reason);
        Assert.IsType<ChoiceDecisionAnswer>(response.GetAnswer("category"));
        Assert.Null(response.Usage);
    }

    [Fact]
    public async Task RejectsMismatchedScoreLevels()
    {
        var native = new FakeDecisions { LevelProbabilities = [.5, .5] };
        using var client = native.AsIDecisionClient();

        await Assert.ThrowsAsync<DecisionException>(() => client.GetDecisionAsync(Request(Urgency)));
    }

    [Fact]
    public void ExposesMetadataAndTheWrappedClient()
    {
        var native = new FakeDecisions();
        var metadata = new DecisionClientMetadata("test", defaultModelId: "decision-model");
        using var client = native.AsIDecisionClient(metadata);

        Assert.Same(metadata, client.GetService<DecisionClientMetadata>());
        Assert.Same(native, client.GetService<IDecisionClient>());
        Assert.Null(client.GetService<IDecisionClient>("key"));
        Assert.Equal([DecisionKind.Binary, DecisionKind.Choice, DecisionKind.Score], native.AsIDecisionClient().GetService<DecisionClientMetadata>()!.SupportedKinds!);
        Assert.Throws<ArgumentNullException>(() => ((IDecisionClient)null!).AsIDecisionClient());
    }
}
