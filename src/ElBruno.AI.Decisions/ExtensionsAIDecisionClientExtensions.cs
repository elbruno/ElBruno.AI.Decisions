using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.AI;

namespace ElBruno.AI.Decisions;

/// <summary>Exposes an <see cref="IDecisionClient"/> as a Microsoft.Extensions.AI <see cref="Microsoft.Extensions.AI.IDecisionClient"/>.</summary>
[Experimental("MEAI001")]
public static class ExtensionsAIDecisionClientExtensions
{
    /// <summary>
    /// Wraps a provider as a <see cref="Microsoft.Extensions.AI.IDecisionClient"/> so it can be used with
    /// <c>DecisionDefinition&lt;T&gt;</c>, decision client pipelines, and dependency injection.
    /// </summary>
    /// <param name="client">The provider to wrap. The caller keeps ownership; disposing the returned client does not dispose it.</param>
    /// <param name="metadata">
    /// Optional metadata reported by <see cref="Microsoft.Extensions.AI.IDecisionClient.GetService"/>. Its
    /// <see cref="DecisionClientMetadata.DefaultModelId"/> is reported as the response model ID.
    /// </param>
    /// <returns>A Microsoft.Extensions.AI decision client that answers each question with the matching native operation.</returns>
    /// <remarks>
    /// Binary questions map to <see cref="IDecisionClient.AssessAsync"/>, choice questions to <see cref="IDecisionClient.ChooseAsync"/>,
    /// and score questions to <see cref="IDecisionClient.ScoreAsync"/>. Questions are answered one at a time, in request order.
    /// Only text is supported: request contents, JSON state, instructions, and descriptions must be text, and anything else
    /// throws <see cref="NotSupportedException"/>. Provider-specific options are not supported.
    /// </remarks>
    public static Microsoft.Extensions.AI.IDecisionClient AsIDecisionClient(this IDecisionClient client, DecisionClientMetadata? metadata = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return new ExtensionsAIDecisionClient(client, metadata);
    }
}
