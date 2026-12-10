using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.AI;

namespace ElBruno.AI.Decisions;

/// <summary>A Microsoft.Extensions.AI decision client over an <see cref="IDecisionClient"/>.</summary>
[Experimental("MEAI001")]
internal sealed class ExtensionsAIDecisionClient : Microsoft.Extensions.AI.IDecisionClient
{
    /// <summary>The key into <see cref="DecisionAnswer.AdditionalProperties"/> that reports the native confidence.</summary>
    internal const string ConfidenceKey = "confidence";

    private readonly IDecisionClient _client;
    private readonly DecisionClientMetadata _metadata;

    public ExtensionsAIDecisionClient(IDecisionClient client, DecisionClientMetadata? metadata)
    {
        _client = client;
        _metadata = metadata ?? new DecisionClientMetadata(supportedKinds: [DecisionKind.Binary, DecisionKind.Choice, DecisionKind.Score]);
    }

    public async Task<DecisionResponse> GetDecisionAsync(DecisionRequest request, DecisionOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        if (options?.ModelId is { } modelId && !string.Equals(modelId, _metadata.DefaultModelId, StringComparison.Ordinal))
        {
            throw new NotSupportedException("ElBruno.AI.Decisions providers are configured with a model, which can't be changed per request.");
        }

        if (options?.RawRepresentationFactory is not null || options?.AdditionalProperties is { Count: > 0 })
        {
            throw new NotSupportedException("Provider-specific decision options are not supported.");
        }

        string input = ToInput(request);
        var prepared = new List<PreparedQuestion>(request.Questions.Count);
        foreach (DecisionQuestion question in request.Questions)
        {
            cancellationToken.ThrowIfCancellationRequested();
            prepared.Add(PrepareQuestion(question));
        }

        var answers = new List<DecisionAnswer>(request.Questions.Count);
        var usages = new List<DecisionUsage?>(request.Questions.Count);

        // Questions are answered in order, so providers that run inference in-process aren't called concurrently.
        foreach (PreparedQuestion item in prepared)
        {
            cancellationToken.ThrowIfCancellationRequested();
            DecisionQuestion question = item.Question;
            try
            {
                switch (question)
                {
                    case BinaryDecisionQuestion:
                        AssessmentDecision assessment = await _client.AssessAsync(input, item.Instructions, cancellationToken).ConfigureAwait(false);
                        answers.Add(new BinaryDecisionAnswer(question.Id, assessment.Probability) { RawRepresentation = assessment });
                        usages.Add(assessment.Usage);
                        break;

                    case ChoiceDecisionQuestion when item.Choices is { } choiceOptions:
                        ChoiceDecision choice = await _client.ChooseAsync(input, item.Instructions, choiceOptions, cancellationToken).ConfigureAwait(false);
                        if (choice.Probabilities.Keys.Any(id => !choiceOptions.ContainsKey(id)))
                        {
                            throw new DecisionException($"The provider reported an unknown candidate for question '{question.Id}'.");
                        }

                        answers.Add(new ChoiceDecisionAnswer(question.Id, choice.Choice, [.. choice.Probabilities.Select(p => new DecisionProbability(p.Key, p.Value))])
                        {
                            RawRepresentation = choice,
                            AdditionalProperties = new() { [ConfidenceKey] = choice.Confidence },
                        });
                        usages.Add(choice.Usage);
                        break;

                    case ScoreDecisionQuestion scoreQuestion when item.Rubric is { } rubric:
                        // Levels are sent from lowest to highest, and the native probabilities are reported by position.
                        ScoreDecision score = await _client.ScoreAsync(input, item.Instructions, rubric, cancellationToken).ConfigureAwait(false);
                        if (score.LevelProbabilities.Count != scoreQuestion.Levels.Count)
                        {
                            throw new DecisionException($"The provider reported {score.LevelProbabilities.Count} levels for question '{question.Id}', which has {scoreQuestion.Levels.Count}.");
                        }

                        answers.Add(new ScoreDecisionAnswer(question.Id, score.LevelProbabilities.Any(p => p > 0) ? score.Score : null,
                            [.. score.LevelProbabilities.Select((p, i) => new DecisionProbability(scoreQuestion.Levels[i].Id, p))])
                        {
                            RawRepresentation = score,
                        });
                        usages.Add(score.Usage);
                        break;

                    default:
                        throw new InvalidOperationException("The prepared decision question is invalid.");
                }
            }
            catch (DecisionException exception) when (exception.IsRefusal)
            {
                answers.Add(new UnansweredDecisionAnswer(question.Id, question.Kind)
                {
                    Reason = DecisionUnansweredReason.Refusal,
                });
                usages.Add(null);
            }
        }

        return new DecisionResponse(answers)
        {
            ModelId = _metadata.DefaultModelId,
            Usage = ToUsage(usages),
        };
    }

    public object? GetService(Type serviceType, object? serviceKey = null)
    {
        ArgumentNullException.ThrowIfNull(serviceType);

        return
            serviceKey is not null ? null :
            serviceType == typeof(DecisionClientMetadata) ? _metadata :
            serviceType.IsInstanceOfType(_client) ? _client :
            serviceType.IsInstanceOfType(this) ? this :
            null;
    }

    public void Dispose()
    {
        // The wrapped client is owned by the caller.
    }

    private static PreparedQuestion PrepareQuestion(DecisionQuestion question)
    {
        string instructions = ToText(question.Instructions, $"the instructions of question '{question.Id}'");
        if (string.IsNullOrWhiteSpace(instructions))
        {
            throw new NotSupportedException($"ElBruno.AI.Decisions requires instructions for every question, but question '{question.Id}' has none.");
        }

        switch (question)
        {
            case BinaryDecisionQuestion binary:
                if (binary.TrueDescription is not null || binary.FalseDescription is not null)
                {
                    throw new NotSupportedException($"ElBruno.AI.Decisions doesn't support outcome descriptions on binary question '{question.Id}'.");
                }

                return new(question, instructions, null, null);
            case ChoiceDecisionQuestion choice:
                if (choice.Candidates.Count is < 2 or > 255)
                {
                    throw new NotSupportedException($"Question '{question.Id}' must have 2-255 choice candidates.");
                }

                var options = new Dictionary<string, string?>(StringComparer.Ordinal);
                foreach (DecisionCandidate candidate in choice.Candidates)
                {
                    options.Add(candidate.Id, ToText(candidate.Description, $"the description of candidate '{candidate.Id}'"));
                }

                return new(question, instructions, options, null);
            case ScoreDecisionQuestion score:
                if (score.Levels.Count is < 2 or > 10)
                {
                    throw new NotSupportedException($"Question '{question.Id}' must have 2-10 score levels.");
                }

                var rubric = new List<string>(score.Levels.Count);
                foreach (DecisionScoreLevel level in score.Levels)
                {
                    string description = ToText(level.Description, $"the description of level '{level.Id}'");
                    if (string.IsNullOrWhiteSpace(description))
                    {
                        throw new NotSupportedException($"Score level '{level.Id}' must have a nonempty text description.");
                    }

                    rubric.Add(description);
                }

                return new(question, instructions, null, rubric);
            default:
                throw new NotSupportedException($"Decision questions of type '{question.GetType().Name}' are not supported by ElBruno.AI.Decisions.");
        }
    }

    private sealed record PreparedQuestion(
        DecisionQuestion Question,
        string Instructions,
        Dictionary<string, string?>? Choices,
        List<string>? Rubric);

    private static string ToInput(DecisionRequest request)
    {
        var builder = new StringBuilder();
        if (request.State is JsonElement state)
        {
            builder.Append(state.ValueKind == JsonValueKind.String ? state.GetString() : state.GetRawText());
        }

        if (request.Contents.Count > 0)
        {
            if (builder.Length > 0)
            {
                builder.Append('\n');
            }

            builder.Append(ToText(request.Contents, "the decision state"));
        }

        string input = builder.ToString();
        return string.IsNullOrWhiteSpace(input)
            ? throw new ArgumentException("The decision request must provide text state, contents, or both.", nameof(request))
            : input;
    }

    private static string ToText(IList<AIContent> contents, string usage)
    {
        if (contents.Count == 1 && contents[0] is TextContent single)
        {
            return single.Text;
        }

        var builder = new StringBuilder();
        foreach (AIContent content in contents)
        {
            builder.Append(content is TextContent text
                ? text.Text
                : throw new NotSupportedException($"Content of type '{content.GetType().Name}' is not supported in {usage}. ElBruno.AI.Decisions supports text only."));
        }

        return builder.ToString();
    }

    // Counts that any call didn't report are unknown, so they aren't summed.
    private static UsageDetails? ToUsage(List<DecisionUsage?> usages)
    {
        if (usages.Count == 0 || usages.Exists(u => u is null))
        {
            return null;
        }

        return new UsageDetails
        {
            InputTokenCount = Sum(usages, u => u.InputTokens),
            OutputTokenCount = Sum(usages, u => u.OutputTokens),
            TotalTokenCount = Sum(usages, u => u.TotalTokens),
            ReasoningTokenCount = Sum(usages, u => u.ReasoningTokens),
            CachedInputTokenCount = Sum(usages, u => u.CachedTokens),
        };

        static long? Sum(List<DecisionUsage?> usages, Func<DecisionUsage, long?> count)
        {
            long total = 0;
            foreach (DecisionUsage? usage in usages)
            {
                if (count(usage!) is not { } value)
                {
                    return null;
                }

                if (value > long.MaxValue - total)
                {
                    throw new DecisionException("The combined provider token usage exceeds the supported range.");
                }

                total += value;
            }

            return total;
        }
    }
}
