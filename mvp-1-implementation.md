# MVP 1 implementation

See [mvp.md](mvp.md) for scope and [sdlc.md](sdlc.md) for development conventions.

## Run locally

Install the .NET 8 SDK. From the repository root:

```sh
dotnet test tests/Bordereaux.Specifications/Bordereaux.Specifications.csproj
```

The same command is run by GitHub Actions. Reqnroll/NUnit are initial candidate tooling; the SDK and package compatibility must be verified by running the suite.

## Design choices

The core has immutable facts with row-shaped string attributes and scenario-local IDs, context memberships separate from facts, a structured candidate, an inference suggestion, recorded review and accepted assertion. SamePolicyAs references fact IDs as proxies for their policy referents; no policy entity merge occurs.

The mock is scripted by the scenario table. It is not a matching algorithm. The workspace validates references, owns suggestion status and controls acceptance; rejection does not establish a negative assertion. Repeated decisions and duplicate suggestion IDs are rejected for now. Evidence is limited to fact references. No database or learning loop is implemented.

The feature files are authored before implementation, and linked from the test project. The initial local authoring environment lacks the .NET SDK, so a red/green execution has not been observed there. Do not mark the MVP complete until the full suite has executed successfully. The next development stage remains the learning feedback loop rather than increased capability sophistication.
