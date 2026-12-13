# MVP 1 implementation

See [mvp.md](mvp.md) for scope and [sdlc.md](sdlc.md) for development conventions.

## Run locally

Install the .NET 8 SDK. From the repository root:

```sh
dotnet test tests/Bordereaux.Specifications/Bordereaux.Specifications.csproj
```

The same command is run by GitHub Actions. Reqnroll/NUnit are initial candidate tooling; the SDK and package compatibility must be verified by running the suite.

## Design choices

The agreed six-type core comprises Fact, Proposition, InferenceSuggestion, InferenceDecision, ReasoningContext and ReasoningWorkspace. Facts have immutable row-shaped string attributes and scenario-local IDs. SourceFacts and TargetFacts are direct collections, sharing a canonical immutable Fact instance for the same ID. SamePolicyAs relates Fact objects as proxies for their policy referents; no policy entity merge occurs. Evidence is a read-only list of Fact references. Capabilities return InferenceSuggestion directly. Status is derived from its optional decision; AcceptedInferences is a filtered snapshot of the original suggestions. No Membership, Candidate or Assertion type remains.

The mock is scripted by the scenario table. It is not a matching algorithm. The workspace validates references, owns decision transitions and controls acceptance; rejection does not establish a negative proposition. Decisions produce an immutable updated suggestion with the same ID; earlier snapshots remain unchanged. The workspace rejects foreign fact references, incorrect origin and pre-evaluated contributions. Repeated decisions and duplicate suggestion IDs are rejected for now. Evidence is limited to fact references. No database or learning loop is implemented.

The revised feature files were committed before the refactor, and linked from the test project. The initial local authoring environment lacks the .NET SDK, so a red/green execution has not been observed there. Do not mark the MVP complete until the full suite has executed successfully. The next development stage remains the learning feedback loop rather than increased capability sophistication.

## Regression suite

Nine Gherkin scenarios: five policy/context scenarios and four lifecycle scenarios. Acceptance and rejection each verify their complete outcome rather than splitting checks into separate scenarios. Additional domain examples cover competing suggestions, conflicting reported premiums, additional evidence and inference within one view.

WorkspaceIntegrityTests adds 19 NUnit cases (including parameterised cases) covering governance, reference and identifier integrity, atomic contribution registration, decision integrity, snapshot isolation and defensive copying. The same test command discovers both sets. Expected total: 28 cases, subject to actual test discovery. No production model changes are needed for these examples. Execution remains unverified until the suite is run.
