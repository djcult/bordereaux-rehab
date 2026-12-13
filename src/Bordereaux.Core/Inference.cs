using System.Collections.ObjectModel;

namespace Bordereaux.Core;

public sealed class Fact
{
    public string Id { get; }
    public IReadOnlyDictionary<string, string> Values { get; }

    public Fact(string id, IReadOnlyDictionary<string, string> values)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        Id = id;
        Values = new ReadOnlyDictionary<string, string>(
            new Dictionary<string, string>(values, StringComparer.Ordinal));
    }
}

public sealed record Proposition(string Predicate, Fact Subject, Fact Object);
public enum SuggestionStatus { Proposed, Accepted, Rejected }
public enum DecisionOutcome { Accept, Reject }
public sealed record InferenceDecision(DecisionOutcome Outcome, string Evaluator, string Rationale);

public sealed record InferenceSuggestion
{
    public string Id { get; }
    public Proposition Proposition { get; }
    public IReadOnlyList<Fact> Evidence { get; }
    public string Origin { get; }
    public string Rationale { get; }
    public InferenceDecision? Decision { get; private init; }

    public SuggestionStatus Status => Decision?.Outcome switch
    {
        DecisionOutcome.Accept => SuggestionStatus.Accepted,
        DecisionOutcome.Reject => SuggestionStatus.Rejected,
        null => SuggestionStatus.Proposed,
        _ => throw new InvalidOperationException("Invalid decision outcome.")
    };

    public InferenceSuggestion(string id, Proposition proposition, IEnumerable<Fact> evidence,
        string origin, string rationale)
    {
        Id = id;
        Proposition = proposition;
        Evidence = Array.AsReadOnly(evidence.ToArray());
        Origin = origin;
        Rationale = rationale;
    }

    // Only the framework can create an evaluated version; earlier snapshots remain immutable.
    internal InferenceSuggestion WithDecision(InferenceDecision decision)
        => this with { Decision = decision };
}

public sealed class ReasoningContext
{
    public IReadOnlyList<Fact> SourceFacts { get; }
    public IReadOnlyList<Fact> TargetFacts { get; }
    public IReadOnlyList<InferenceSuggestion> AcceptedInferences { get; }

    internal ReasoningContext(IEnumerable<Fact> sourceFacts, IEnumerable<Fact> targetFacts,
        IEnumerable<InferenceSuggestion> suggestions)
    {
        SourceFacts = Array.AsReadOnly(sourceFacts.ToArray());
        TargetFacts = Array.AsReadOnly(targetFacts.ToArray());
        AcceptedInferences = Array.AsReadOnly(suggestions
            .Where(s => s.Status == SuggestionStatus.Accepted).ToArray());
    }
}

public interface IIntelligentCapability
{
    string Id { get; }
    IReadOnlyList<InferenceSuggestion> Evaluate(ReasoningContext context);
}

public sealed class ReasoningWorkspace
{
    private readonly Dictionary<string, Fact> sourceFacts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Fact> targetFacts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, InferenceSuggestion> suggestions = new(StringComparer.Ordinal);

    public ReasoningContext Context => new(sourceFacts.Values, targetFacts.Values, suggestions.Values);
    public IReadOnlyList<InferenceSuggestion> Suggestions => Array.AsReadOnly(suggestions.Values.ToArray());

    public void AddSourceFact(Fact fact) => AddFact(fact, sourceFacts);
    public void AddTargetFact(Fact fact) => AddFact(fact, targetFacts);

    private Fact? FindFact(string id) =>
        sourceFacts.GetValueOrDefault(id) ?? targetFacts.GetValueOrDefault(id);

    private void AddFact(Fact fact, Dictionary<string, Fact> collection)
    {
        var existing = FindFact(fact.Id);
        if (existing is not null &&
            (existing.Values.Count != fact.Values.Count ||
             existing.Values.Any(p => !fact.Values.TryGetValue(p.Key, out var value) || value != p.Value)))
            throw new InvalidOperationException("Conflicting values for the same fact identifier.");

        // Both collections reference the same immutable object when the fact ID is shared.
        collection.TryAdd(fact.Id, existing ?? fact);
    }

    private bool IsKnownFact(Fact fact) => ReferenceEquals(FindFact(fact.Id), fact);

    public void Invoke(IIntelligentCapability capability)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(capability.Id);
        var proposed = capability.Evaluate(Context).ToArray();
        var ids = new HashSet<string>(suggestions.Keys, StringComparer.Ordinal);

        // Validate the entire contribution before changing workspace state.
        foreach (var suggestion in proposed)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(suggestion.Id);
            ArgumentException.ThrowIfNullOrWhiteSpace(suggestion.Proposition.Predicate);
            ArgumentException.ThrowIfNullOrWhiteSpace(suggestion.Rationale);
            if (!ids.Add(suggestion.Id))
                throw new InvalidOperationException("Duplicate suggestion identifier.");
            if (suggestion.Decision is not null || suggestion.Origin != capability.Id)
                throw new InvalidOperationException("A capability must return its own unevaluated suggestions.");
            if (!IsKnownFact(suggestion.Proposition.Subject) ||
                !IsKnownFact(suggestion.Proposition.Object) ||
                suggestion.Evidence.Count == 0 ||
                suggestion.Evidence.Any(f => !IsKnownFact(f)) ||
                suggestion.Evidence.Select(f => f.Id).Distinct(StringComparer.Ordinal).Count() != suggestion.Evidence.Count)
                throw new InvalidOperationException("Invalid proposition or evidence reference.");
        }

        foreach (var suggestion in proposed)
            suggestions.Add(suggestion.Id, suggestion);
    }

    public void Apply(string suggestionId, InferenceDecision decision)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(decision.Evaluator);
        ArgumentException.ThrowIfNullOrWhiteSpace(decision.Rationale);
        if (!suggestions.TryGetValue(suggestionId, out var suggestion))
            throw new InvalidOperationException("Unknown suggestion.");
        if (suggestion.Decision is not null)
            throw new InvalidOperationException("Suggestion has already been evaluated.");
        if (decision.Outcome is not (DecisionOutcome.Accept or DecisionOutcome.Reject))
            throw new ArgumentOutOfRangeException(nameof(decision));

        suggestions[suggestionId] = suggestion.WithDecision(decision);
    }
}
