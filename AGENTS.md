# Bordereaux Rehab — Agent instructions

## 1. Project context

This project explores how independently maintained views of business reality can be reconciled in the absence of a common ledger.

It is grounded in ontology, epistemology, reasoning and meta-reasoning. Data transformation is an application of the framework, not its defining purpose.

Before undertaking implementation, read:

- `README.md` — project purpose.
- `plan.md` — wider vision and research hypotheses.
- `soldesign.md` — architectural direction.
- `sdlc.md` — specification-driven development methodology.
- `mvp.md` — agreed MVP scope and priorities.
- `mvp-1-implementation.md`, where present — initial implementation decisions and limitations.
- Relevant executable specifications under `specs/`.

The current MVP scope takes precedence over the broader roadmap when deciding what to implement.

Distinguish agreed design decisions, candidate technologies, open questions and experimentally validated findings.

## 2. Development principles

- Use specification-driven, behaviour-driven development.
- Write specifications before implementing new behaviour.
- Prefer table-based source and target examples and tabular expected outcomes.
- Minimise scenario-specific Gherkin bindings. Prefer reusable, declarative, state-oriented bindings.
- Observe specifications failing for the expected reason before implementing new behaviour.
- Implement the simplest solution sufficient to satisfy the specifications.
- Do not silently weaken specifications to make an implementation pass.
- Avoid speculative abstractions and premature infrastructure.

## 3. Architectural principles

- Inference suggestions are first-class domain concepts.
- Keep reported facts, proposed inferences and accepted knowledge epistemologically distinct. Accepted knowledge is represented by accepted inference suggestions, not a separate Assertion object.
- Preserve evidence, provenance and evaluation decisions.
- Never treat acceptance as proof of objective truth.
- Keep the core fact model agnostic to source and target roles, while explicitly differentiating these roles in specifications where helpful.
- Intelligent capabilities should be independent, replaceable and testable.
- Capabilities operate through shared context and structured contributions rather than direct dependencies on each other.
- Capabilities must not directly mutate established knowledge.
- The framework owns evaluation and controlled knowledge promotion. Derive suggestion status from its optional InferenceDecision. Use ReasoningContext with direct source and target fact collections and a filtered AcceptedInferences snapshot; capabilities return InferenceSuggestion directly.

## 4. Implementation priorities

Follow the staged approach in `mvp.md`:

1. MVP 1 — inference suggestion lifecycle.
2. MVP 2 — first-order learning feedback loop.
3. MVP 3 — second-order learning feedback loop.
4. More sophisticated intelligence capabilities.

Demonstrating the learning feedback loops takes priority over increasing the sophistication of individual capabilities.

Remain C# first. Use deterministic mock capabilities until actual intelligence is required by an agreed specification.

Do not introduce Python, MongoDB, LLMs, machine learning or additional infrastructure prematurely.

## 5. Testing and verification

Run the MVP 1 specifications using:

`dotnet test tests/Bordereaux.Specifications/Bordereaux.Specifications.csproj`

Verify that the expected specifications are discovered and executed, not merely that the test command completes.

Preserve deterministic regression tests as the architecture evolves.

Report compilation failures, failing tests, skipped tests and verification limitations explicitly.

Do not claim successful implementation based solely on code inspection.

## 6. Design collaboration

The developer wishes to evolve the architecture through discussion and concrete examples.

Do not independently make substantial changes to the conceptual model, MVP scope or architectural direction.

Surface meaningful design choices, explain trade-offs and distinguish implementation conveniences from fundamental domain decisions.

Small, reversible implementation decisions are acceptable. Report material assumptions.

Maintain relevant Markdown documentation when agreed decisions change. Do not silently convert candidate designs into committed architectural decisions.

## 7. Repository discipline

Keep changes focused and reviewable. Preserve unrelated work.

Do not merge development branches into main without explicit instruction.

Use synthetic data only. Do not commit confidential insurance data, credentials or sensitive business information.

At the end of each implementation task, summarise changes, test outcomes, assumptions, limitations and outstanding design questions.
