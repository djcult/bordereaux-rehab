using Bordereaux.Core;
using Bordereaux.Capabilities.Mock;
using NUnit.Framework;
using Reqnroll;
using System.Text.Json;

namespace Bordereaux.Specifications;

[Binding]
public sealed class WorkspaceSteps
{
    private readonly InferenceWorkspace workspace = new();
    private readonly List<Candidate> response = new();
    private readonly Dictionary<string, string> expectedFacts = new(StringComparer.Ordinal);

    private static string FactSnapshot(IReadOnlyDictionary<string, string> values) =>
        JsonSerializer.Serialize(values.OrderBy(x => x.Key, StringComparer.Ordinal).ToArray());

    [Given("the following source facts")]
    public void SourceFacts(Table table) => AddFacts(table, ViewRole.Source);

    [Given("the following target facts")]
    public void TargetFacts(Table table) => AddFacts(table, ViewRole.Target);

    private void AddFacts(Table table, ViewRole role)
    {
        foreach (var row in table.Rows)
        {
            var values = table.Header.Where(h => h != "Id")
                .ToDictionary(h => h, h => row[h], StringComparer.Ordinal);
            var fact = new Fact(row["Id"], values);
            workspace.AddFact(fact, role);
            expectedFacts[fact.Id] = FactSnapshot(values);
        }
    }

    [Given("the mock capability is configured to return")]
    public void Configure(Table table)
    {
        foreach (var row in table.Rows)
            response.Add(new Candidate(row["Id"],
                new Proposition(row["Predicate"], row["Subject"], row["Object"]),
                row["Evidence"].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries),
                row["Rationale"]));
    }

    [Given("the mock policy identity capability is invoked")]
    [When("the mock policy identity capability is invoked")]
    public void Invoke() => workspace.Invoke(new MockPolicyIdentityCapability(response));

    [When("the following decisions are applied")]
    public void ReviewSuggestions(Table table)
    {
        foreach (var row in table.Rows)
            workspace.Apply(new Review(row["Suggestion"], Enum.Parse<ReviewOutcome>(row["Decision"]),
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
        s.Candidate.Id, s.Candidate.Proposition.Predicate, s.Candidate.Proposition.Subject,
        s.Candidate.Proposition.Object, s.Status.ToString(), s.Origin, s.Candidate.Rationale
    }));

    [Then("the suggestion evidence should be")]
    public void Evidence(Table table) => Compare(table, workspace.Suggestions.SelectMany(s =>
        s.Candidate.Evidence.Select(e => new[] { s.Candidate.Id, e })));

    [Then("the recorded decisions should be")]
    public void Decisions(Table table) => Compare(table, workspace.Suggestions
        .Where(s => s.Decision is not null).Select(s => s.Decision!)
        .Select(d => new[] { d.Suggestion, d.Outcome.ToString(), d.Evaluator, d.Rationale }));

    [Then("the established assertions should be")]
    public void Assertions(Table table) => Compare(table, workspace.Context.Assertions.Select(a => new[]
    {
        a.Proposition.Predicate, a.Proposition.Subject, a.Proposition.Object, a.DerivedFrom
    }));

    [Then("the context memberships should be")]
    public void Memberships(Table table) => Compare(table,
        workspace.Context.Memberships.Select(m => new[] { m.Fact, m.Role.ToString() }));

    [Then("the inference suggestions should be empty")]
    public void NoSuggestions() => Assert.That(workspace.Suggestions, Is.Empty);

    [Then("the established assertions should be empty")]
    public void NoAssertions() => Assert.That(workspace.Context.Assertions, Is.Empty);

    [Then("the original facts should remain unchanged")]
    public void FactsUnchanged()
    {
        var actual = workspace.Context.Facts.ToDictionary(f => f.Id, f => FactSnapshot(f.Values));
        Assert.That(actual, Is.EquivalentTo(expectedFacts));
    }
}
