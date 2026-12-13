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

public enum ViewRole { Source, Target }
public sealed record Membership(string Fact, ViewRole Role);
public sealed record Proposition(string Predicate, string Subject, string Object);
public enum SuggestionStatus { Proposed, Accepted, Rejected }
public enum ReviewOutcome { Accept, Reject }
public sealed record Review(string Suggestion, ReviewOutcome Outcome, string Evaluator, string Rationale);
public sealed record Assertion(Proposition Proposition, string DerivedFrom);

public sealed class Candidate
{
    public string Id { get; }
    public Proposition Proposition { get; }
    public IReadOnlyList<string> Evidence { get; }
    public string Rationale { get; }

    public Candidate(string id, Proposition proposition, IEnumerable<string> evidence, string rationale)
    {
        Id = id;
        Proposition = proposition;
        Evidence = Array.AsReadOnly(evidence.ToArray());
        Rationale = rationale;
    }
}

public sealed record InferenceSuggestion(Candidate Candidate, string Origin,
    SuggestionStatus Status, Review? Decision);

public sealed class KnowledgeContext
{
    public IReadOnlyList<Fact> Facts { get; }
    public IReadOnlyList<Membership> Memberships { get; }
    public IReadOnlyList<Assertion> Assertions { get; }

    internal KnowledgeContext(IEnumerable<Fact> facts, IEnumerable<Membership> memberships,
        IEnumerable<Assertion> assertions)
    {
        Facts = Array.AsReadOnly(facts.ToArray());
        Memberships = Array.AsReadOnly(memberships.ToArray());
        Assertions = Array.AsReadOnly(assertions.ToArray());
    }
}

public interface IIntelligentCapability
{
    string Id { get; }
    IReadOnlyList<Candidate> Evaluate(KnowledgeContext context);
}

public sealed class InferenceWorkspace
{
    private readonly Dictionary<string, Fact> facts = new(StringComparer.Ordinal);
    private readonly HashSet<Membership> memberships = new();
    private readonly Dictionary<string, InferenceSuggestion> suggestions = new(StringComparer.Ordinal);
    private readonly List<Assertion> assertions = new();

    public KnowledgeContext Context => new(facts.Values, memberships, assertions);
    public IReadOnlyList<InferenceSuggestion> Suggestions => Array.AsReadOnly(suggestions.Values.ToArray());

    public void AddFact(Fact fact, ViewRole role)
    {
        if (facts.TryGetValue(fact.Id, out var existing))
        {
            if (existing.Values.Count != fact.Values.Count ||
                existing.Values.Any(p => !fact.Values.TryGetValue(p.Key, out var value) || value != p.Value))
                throw new InvalidOperationException("Conflicting values for the same fact identifier.");
        }
        else facts.Add(fact.Id, fact);
        memberships.Add(new Membership(fact.Id, role));
    }

    public void Invoke(IIntelligentCapability capability)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(capability.Id);
        var candidates = capability.Evaluate(Context).ToArray();
        var ids = new HashSet<string>(suggestions.Keys, StringComparer.Ordinal);
        // Validate the entire contribution before changing workspace state.
        foreach (var candidate in candidates)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(candidate.Id);
            ArgumentException.ThrowIfNullOrWhiteSpace(candidate.Proposition.Predicate);
            ArgumentException.ThrowIfNullOrWhiteSpace(candidate.Rationale);
            if (!ids.Add(candidate.Id))
                throw new InvalidOperationException("Duplicate suggestion identifier.");
            if (!facts.ContainsKey(candidate.Proposition.Subject) ||
                !facts.ContainsKey(candidate.Proposition.Object) ||
                candidate.Evidence.Count == 0 ||
                candidate.Evidence.Any(id => !facts.ContainsKey(id)) ||
                candidate.Evidence.Distinct(StringComparer.Ordinal).Count() != candidate.Evidence.Count)
                throw new InvalidOperationException("Invalid proposition or evidence reference.");
        }

        foreach (var candidate in candidates)
            suggestions.Add(candidate.Id, new(candidate, capability.Id, SuggestionStatus.Proposed, null));
    }

    public void Apply(Review review)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(review.Evaluator);
        ArgumentException.ThrowIfNullOrWhiteSpace(review.Rationale);
        if (!suggestions.TryGetValue(review.Suggestion, out var suggestion))
            throw new InvalidOperationException("Unknown suggestion.");
        if (suggestion.Status != SuggestionStatus.Proposed)
            throw new InvalidOperationException("Suggestion has already been reviewed.");
        var status = review.Outcome switch
        {
            ReviewOutcome.Accept => SuggestionStatus.Accepted,
            ReviewOutcome.Reject => SuggestionStatus.Rejected,
            _ => throw new ArgumentOutOfRangeException(nameof(review))
        };
        if (status == SuggestionStatus.Accepted)
            assertions.Add(new Assertion(suggestion.Candidate.Proposition, suggestion.Candidate.Id));
        suggestions[review.Suggestion] = suggestion with { Status = status, Decision = review };
    }
}
