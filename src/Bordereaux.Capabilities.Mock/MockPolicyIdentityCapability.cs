using Bordereaux.Core;

namespace Bordereaux.Capabilities.Mock;

// Deliberately scripted: this exercises integration, not matching accuracy.
public sealed class MockPolicyIdentityCapability : IIntelligentCapability
{
    private readonly IReadOnlyList<Candidate> response;
    public string Id => "mock-policy-identity";

    public MockPolicyIdentityCapability(IEnumerable<Candidate> response)
        => this.response = Array.AsReadOnly(response.ToArray());

    public IReadOnlyList<Candidate> Evaluate(KnowledgeContext context) => response;
}
