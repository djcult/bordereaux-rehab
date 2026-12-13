using Bordereaux.Core;

namespace Bordereaux.Capabilities.Mock;

// Deliberately scripted: this exercises integration, not matching accuracy.
public sealed class MockPolicyIdentityCapability : IIntelligentCapability
{
    private readonly IReadOnlyList<InferenceSuggestion> response;
    public string Id => "mock-policy-identity";

    public MockPolicyIdentityCapability(IEnumerable<InferenceSuggestion> response)
        => this.response = Array.AsReadOnly(response.ToArray());

    public IReadOnlyList<InferenceSuggestion> Evaluate(ReasoningContext context) => response;
}
