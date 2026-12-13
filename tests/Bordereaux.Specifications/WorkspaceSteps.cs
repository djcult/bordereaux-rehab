using Bordereaux.Core;
using Bordereaux.Capabilities.Mock;
using NUnit.Framework;
using Reqnroll;
using System.Text.Json;

namespace Bordereaux.Specifications;

[Binding]
public sealed class WorkspaceSteps
{
    private readonly ReasoningWorkspace workspace = new();
    private readonly List<InferenceSuggestion> response = new();
    private readonly Dictionary<string, string> expectedSource = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> expectedTarget = new(StringComparer.Ordinal);

    private static string FactSnapshot(IReadOnlyDictionary<string, string> values) =>
        JsonSerializer.Serialize(values.OrderBy(x => x.Key, StringComparer.Ordinal).ToArray());

    [Given("the following source facts")]
    public void SourceFacts(Table table) => AddFacts(table, workspace.AddSourceFact, expectedSource);

    [Given("the following target facts")]
    public void TargetFacts(Table table) => AddFacts(table, workspace.AddTargetFact, expectedTarget);

    private static void AddFacts(Table table, Action<Fact> add, Dictionary<string, string> expected)
    {
        foreach (var row in table.Rows)
        {
            var values = table.Header.Where(h => h != "Id")
                .ToDictionary(h => h, h => row[h], StringComparer.Ordinal);
            var fact = new Fact(row["Id"], values);
            add(fact);
            expected[fact.Id] = FactSnapshot(values);
        }
    }

    private Fact ResolveFact(string id) => workspace.Context.SourceFacts
        .Concat(workspace.Context.TargetFacts).First(f => f.Id == id);

    [Given("the mock capability is configured to return")]
    public void Configure(Table table)
    {
        foreach (var row in table.Rows)
            response.Add(new InferenceSuggestion(row["Id"],
                new Proposition(row["Predicate"], ResolveFact(row["Subject"]), ResolveFact(row["Object"])),
                row["Evidence"].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
                    .Select(ResolveFact),
                "mock-policy-identity", row["Rationale"]));
    }

    [Given("the mock policy identity capability is invoked")]
    [When("the mock policy identity capability is invoked")]
    public void Invoke() => workspace.Invoke(new MockPolicyIdentityCapability(response));

    [When("the following decisions are applied")]
    public void ApplyDecisions(Table table)
    {
        foreach (var row in table.Rows)
            workspace.Apply(row["Suggestion"], new InferenceDecision(Enum.Parse<DecisionOutcome>(row["Decision"]),
                row["Evaluator"], row["Rationale"]));
    }

    // Compare complete sets, including multiplicity; order is not meaningful.
    private static void Compare(Table expected, IEnumerable<string[]> actual)
    {
        var expectedRows = expected.Rows
            .Select(r => JsonSerializer.Serialize(expected.Header.Select(h => r[h]).ToArray()));
        Assert.That(actual.Select(r => JsonSerializer.Serialize(r)), Is.EquivalentTo(expectedRows));
    }

    [Then("the inference suggestions should be")]
    public void Suggestions(Table table) => Compare(table, workspace.Suggestions.Select(s => new[]
    {
        s.Id, s.Proposition.Predicate, s.Proposition.Subject.Id,
        s.Proposition.Object.Id, s.Status.ToString(), s.Origin, s.Rationale
    }));

    [Then("the suggestion evidence should be")]
    public void Evidence(Table table) => Compare(table, workspace.Suggestions.SelectMany(s =>
        s.Evidence.Select(e => new[] { s.Id, e.Id })));

    [Then("the recorded decisions should be")]
    public void Decisions(Table table) => Compare(table, workspace.Suggestions
        .Where(s => s.Decision is not null)
        .Select(s => new[] { s.Id, s.Decision!.Outcome.ToString(), s.Decision.Evaluator, s.Decision.Rationale }));

    [Then("the accepted inferences should be")]
    public void AcceptedInferences(Table table)
    {
        var accepted = workspace.Context.AcceptedInferences;
        Compare(table, accepted.Select(s => new[]
        {
            s.Id, s.Proposition.Predicate, s.Proposition.Subject.Id, s.Proposition.Object.Id, s.Status.ToString()
        }));
        foreach (var inference in accepted)
            Assert.That(inference, Is.SameAs(workspace.Suggestions.Single(s => s.Id == inference.Id)));
    }

    private static void CompareFacts(Table table, IEnumerable<Fact> facts)
    {
        Compare(table, facts.Select(f => table.Header.Select(h => h == "Id" ? f.Id : f.Values[h]).ToArray()));
    }

    [Then("the context source facts should be")]
    public void ContextSourceFacts(Table table) => CompareFacts(table, workspace.Context.SourceFacts);

    [Then("the context target facts should be")]
    public void ContextTargetFacts(Table table)
    {
        var context = workspace.Context;
        CompareFacts(table, context.TargetFacts);
        foreach (var fact in context.TargetFacts)
        {
            var source = context.SourceFacts.SingleOrDefault(f => f.Id == fact.Id);
            if (source is not null)
                Assert.That(fact, Is.SameAs(source));
        }
    }

    [Then("the context target facts should be empty")]
    public void NoTargetFacts() => Assert.That(workspace.Context.TargetFacts, Is.Empty);

    [Then("the inference suggestions should be empty")]
    public void NoSuggestions() => Assert.That(workspace.Suggestions, Is.Empty);

    [Then("the accepted inferences should be empty")]
    public void NoAcceptedInferences() => Assert.That(workspace.Context.AcceptedInferences, Is.Empty);

    [Then("the original facts should remain unchanged")]
    public void FactsUnchanged()
    {
        var context = workspace.Context;
        Assert.That(context.SourceFacts.ToDictionary(f => f.Id, f => FactSnapshot(f.Values)),
            Is.EquivalentTo(expectedSource));
        Assert.That(context.TargetFacts.ToDictionary(f => f.Id, f => FactSnapshot(f.Values)),
            Is.EquivalentTo(expectedTarget));
    }
}
