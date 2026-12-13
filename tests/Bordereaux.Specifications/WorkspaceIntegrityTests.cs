using Bordereaux.Core;
using Bordereaux.Capabilities.Mock;
using NUnit.Framework;

namespace Bordereaux.Specifications;

[TestFixture]
public sealed class WorkspaceIntegrityTests
{
    private ReasoningWorkspace workspace = null!;
    private Fact source = null!;
    private Fact target = null!;

    private const string Origin = "mock-policy-identity";

    [SetUp]
    public void SetUp()
    {
        workspace = new ReasoningWorkspace();
        source = NewFact("F1");
        target = NewFact("F2");
        workspace.AddSourceFact(source);
        workspace.AddTargetFact(target);
    }

    private static Fact NewFact(string id, string reference = "123") =>
        new(id, new Dictionary<string, string> { ["PolicyRef"] = reference });

    private InferenceSuggestion Suggestion(string id = "S1", Fact? subject = null,
        Fact? @object = null, IEnumerable<Fact>? evidence = null, string origin = Origin) =>
        new(id, new Proposition("SamePolicyAs", subject ?? source, @object ?? target),
            evidence ?? new[] { source, target }, origin, "Controlled hypothesis");

    private void Invoke(params InferenceSuggestion[] suggestions) =>
        workspace.Invoke(new MockPolicyIdentityCapability(suggestions));

    private static InferenceDecision Decision(DecisionOutcome outcome = DecisionOutcome.Accept) =>
        new(outcome, "Reviewer", "Reviewed");

    [Test]
    public void PreEvaluatedSuggestionCannotBeRegistered()
    {
        // Obtain a genuinely evaluated suggestion through another workspace.
        var other = new ReasoningWorkspace();
        other.AddSourceFact(source);
        other.AddTargetFact(target);
        other.Invoke(new MockPolicyIdentityCapability(new[] { Suggestion() }));
        other.Apply("S1", Decision());

        Assert.Throws<InvalidOperationException>(() => Invoke(other.Suggestions.Single()));
        Assert.That(workspace.Suggestions, Is.Empty);
        Assert.That(workspace.Context.AcceptedInferences, Is.Empty);
    }

    [Test]
    public void IncorrectOriginCannotBeRegistered()
    {
        Assert.Throws<InvalidOperationException>(() => Invoke(Suggestion(origin: "other-capability")));
        Assert.That(workspace.Suggestions, Is.Empty);
    }

    [TestCase("subject")]
    [TestCase("object")]
    [TestCase("evidence")]
    public void UnknownFactCannotBeReferenced(string position)
    {
        var foreign = NewFact("F3");
        var suggestion = position switch
        {
            "subject" => Suggestion(subject: foreign),
            "object" => Suggestion(@object: foreign),
            _ => Suggestion(evidence: new[] { source, target, foreign })
        };

        Assert.Throws<InvalidOperationException>(() => Invoke(suggestion));
        Assert.That(workspace.Suggestions, Is.Empty);
    }

    [Test]
    public void LookalikeFactIsNotTheRegisteredFact()
    {
        Assert.Throws<InvalidOperationException>(() => Invoke(Suggestion(subject: NewFact("F1"))));
        Assert.That(workspace.Suggestions, Is.Empty);
    }

    [Test]
    public void EmptyEvidenceIsRejected()
    {
        Assert.Throws<InvalidOperationException>(() => Invoke(Suggestion(evidence: Array.Empty<Fact>())));
        Assert.That(workspace.Suggestions, Is.Empty);
    }

    [Test]
    public void DuplicateEvidenceIsRejected()
    {
        Assert.Throws<InvalidOperationException>(() => Invoke(Suggestion(evidence: new[] { source, source })));
        Assert.That(workspace.Suggestions, Is.Empty);
    }

    [Test]
    public void DuplicateSuggestionIdDoesNotOverwriteExistingSuggestion()
    {
        var original = Suggestion();
        Invoke(original);

        Assert.Throws<InvalidOperationException>(() => Invoke(Suggestion()));
        Assert.That(workspace.Suggestions.Single(), Is.SameAs(original));
    }

    [Test]
    public void DuplicateIdsWithinOneContributionAreRejectedAtomically()
    {
        Assert.Throws<InvalidOperationException>(() => Invoke(Suggestion(), Suggestion()));
        Assert.That(workspace.Suggestions, Is.Empty);
    }

    [Test]
    public void InvalidContributionDoesNotPartiallyUpdateWorkspace()
    {
        var original = Suggestion("Existing");
        Invoke(original);
        var valid = Suggestion("Valid");
        var invalid = Suggestion("Invalid", evidence: Array.Empty<Fact>());

        Assert.Throws<InvalidOperationException>(() => Invoke(valid, invalid));
        Assert.That(workspace.Suggestions.Single(), Is.SameAs(original));
        Assert.That(workspace.Context.AcceptedInferences, Is.Empty);
    }

    [Test]
    public void UnknownSuggestionCannotBeEvaluated()
    {
        Assert.Throws<InvalidOperationException>(() => workspace.Apply("Missing", Decision()));
        Assert.That(workspace.Suggestions, Is.Empty);
    }

    [TestCase(DecisionOutcome.Accept)]
    [TestCase(DecisionOutcome.Reject)]
    public void SecondDecisionDoesNotOverwriteOriginalDecision(DecisionOutcome outcome)
    {
        Invoke(Suggestion());
        var originalDecision = Decision(outcome);
        workspace.Apply("S1", originalDecision);
        var evaluated = workspace.Suggestions.Single();
        var secondOutcome = outcome == DecisionOutcome.Accept ? DecisionOutcome.Reject : DecisionOutcome.Accept;

        Assert.Throws<InvalidOperationException>(() => workspace.Apply("S1", Decision(secondOutcome)));
        Assert.That(workspace.Suggestions.Single(), Is.SameAs(evaluated));
        Assert.That(evaluated.Decision, Is.SameAs(originalDecision));
        Assert.That(workspace.Context.AcceptedInferences.Count,
            Is.EqualTo(outcome == DecisionOutcome.Accept ? 1 : 0));
    }

    [Test]
    public void UndefinedDecisionOutcomeIsRejected()
    {
        var original = Suggestion();
        Invoke(original);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            workspace.Apply("S1", Decision((DecisionOutcome)999)));
        Assert.That(workspace.Suggestions.Single(), Is.SameAs(original));
        Assert.That(original.Status, Is.EqualTo(SuggestionStatus.Proposed));
    }

    [Test]
    public void EarlierSnapshotsDoNotChangeAfterAcceptanceOrNewFacts()
    {
        var original = Suggestion();
        Invoke(original);
        var before = workspace.Context;
        var suggestionsBefore = workspace.Suggestions;

        workspace.Apply("S1", Decision());
        var after = workspace.Context;
        workspace.AddSourceFact(NewFact("F3"));

        Assert.That(before.AcceptedInferences, Is.Empty);
        Assert.That(suggestionsBefore.Single().Status, Is.EqualTo(SuggestionStatus.Proposed));
        Assert.That(suggestionsBefore.Single().Decision, Is.Null);
        Assert.That(after.AcceptedInferences.Single(), Is.SameAs(workspace.Suggestions.Single()));
        Assert.That(after.SourceFacts.Single(), Is.SameAs(source));
        Assert.That(before.SourceFacts.Single(), Is.SameAs(source));
        Assert.That(workspace.Context.SourceFacts.Count, Is.EqualTo(2));
    }

    [Test]
    public void EqualValuesDoNotCollapseIndependentFacts()
    {
        var context = workspace.Context;
        Assert.That(context.SourceFacts.Single().Values, Is.EquivalentTo(context.TargetFacts.Single().Values));
        Assert.That(context.SourceFacts.Single().Id, Is.Not.EqualTo(context.TargetFacts.Single().Id));
        Assert.That(context.SourceFacts.Single(), Is.Not.SameAs(context.TargetFacts.Single()));
    }

    [Test]
    public void ConflictingValuesForSameIdDoNotOverwriteFact()
    {
        Assert.Throws<InvalidOperationException>(() => workspace.AddTargetFact(NewFact("F1", "456")));
        var context = workspace.Context;
        Assert.That(context.SourceFacts.Single(), Is.SameAs(source));
        Assert.That(context.TargetFacts.Single(), Is.SameAs(target));
        Assert.That(source.Values["PolicyRef"], Is.EqualTo("123"));
    }

    [Test]
    public void FactAndEvidenceDefensivelyCopyInputCollections()
    {
        var values = new Dictionary<string, string> { ["PolicyRef"] = "123" };
        var fact = new Fact("F3", values);
        values["PolicyRef"] = "changed";
        var evidence = new List<Fact> { source, target };
        var suggestion = Suggestion(evidence: evidence);
        evidence.Clear();

        Assert.That(fact.Values["PolicyRef"], Is.EqualTo("123"));
        Assert.That(suggestion.Evidence, Is.EqualTo(new[] { source, target }));
    }
}
