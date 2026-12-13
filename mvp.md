# Bordereaux Rehab — MVP scope and starting point

Status: agreed narrow direction, 2026-12-13. Detailed scenarios and implementation choices below are candidates for review before coding.

Companion to [README.md](README.md), [plan.md](plan.md), [soldesign.md](soldesign.md) and [sdlc.md](sdlc.md). This document defines a deliberately smaller first milestone than the broader integration proof of concept and roadmap in those documents.

## 1. Purpose

Establish shared understanding across independently maintained views of business reality in the absence of a common ledger.

The initial MVP is an architectural vertical slice, not a miniature bordereaux transformation product. Its primary purpose is to establish the **inference suggestion as a first-class concept** and prove its lifecycle using one deterministic mock intelligent capability.

We are testing how intelligence contributes to shared understanding, not the accuracy or sophistication of intelligence itself.

## 2. Scope

| Dimension | Initial MVP |
|---|---|
| Domain | Small synthetic insurance examples |
| Ontology | Minimal concepts and relationships needed for one scenario |
| Epistemology | Reported facts, proposed inferences, accepted assertions and decisions |
| Reasoning | One mock intelligent capability with controlled, repeatable output |
| Orchestration | Explicit, sequential invocation and evaluation |
| Workspace | Shared in-memory knowledge and suggestion state |
| Development | C#/.NET first; executable, table-first behavioural specifications |
| Interface | Automated specification tests; no UI required |

Out of scope: actual AI models, Python/Python.NET, MongoDB, Excel ingestion, mapping execution, adaptive routing, multiple cooperating capabilities, learning, confidence calibration, concurrency, distributed services and production governance. These may be introduced in later increments when justified by specifications.

## 3. Facts, views and reasoning context

Source and target are useful distinctions in examples and in a particular reasoning activity, but are not intrinsic classifications of facts.

- A **fact** represents information held or reported within a view. It need not be objectively true or universally agreed.
- A **view** is a collection of facts representing a perspective or representation.
- A **reasoning context** identifies the facts and existing knowledge available to a capability, including any source and target roles relevant to the task.
- An **inference suggestion** proposes a proposition or relationship based on available knowledge.

Use one underlying fact model. Do not introduce separate SourceFact and TargetFact types. Facts can participate in source, target or both roles as appropriate to the context. A context may contain only one view; the model must not require a two-organisation comparison for every inference.

Initially, named collections are sufficient; explicit organisation modelling is deferred. Preserve fact identity and provenance even when values coincide. Do not merge independent reports merely because they appear equivalent.

The specification syntax deliberately distinguishes source and target tables for readability. This does not imply separate storage models, a canonical ledger, directional identity relationships or a relational implementation.

## 4. Inference suggestion as a first-class concept

A capability receives an explicit task and read-only knowledge context and returns structured suggestions. It does not directly modify established knowledge or invoke other capabilities.

A suggestion is independently inspectable and addressable. Candidate minimum information:

| Element | Purpose |
|---|---|
| Identifier | Reference the suggestion independently of its producer |
| Proposition | Typed statement or relationship being proposed |
| Evidence | References to relevant facts or existing knowledge |
| Rationale | Explanation of why the proposition is suggested |
| Origin | Identity of the producing capability |
| Status | Proposed, Accepted or Rejected |
| Decision | Recorded evaluator, outcome and rationale, where evaluated |

Exact types and representation are intentionally deferred until the specifications require them. Confidence scores are not required initially.

The framework owns the lifecycle:

```mermaid
flowchart TD
    F[Reported facts and existing knowledge] --> C[Mock intelligent capability]
    C --> S[Proposed inference suggestion]
    S --> D[Explicit evaluation]
    D -->|Accept| A[Accepted assertion with provenance]
    D -->|Reject| R[Rejected suggestion retained]
    A --> W[Shared knowledge]
```

Creating a suggestion must not establish its proposition as accepted knowledge. Acceptance adds a traceable assertion; rejection adds no assertion and does not establish the negation of the proposition. Both outcomes retain the suggestion and decision. Neither changes the original facts. Acceptance is a governance decision, not proof of objective truth.

The MVP uses explicit test-driven evaluation; no automated approval policy or review application is required.

## 5. Table-first specifications

Use Gherkin-style specifications as described in [sdlc.md](sdlc.md), with the following additional conventions:

- Represent source and target inputs in separate tables wherever meaningful.
- Represent expected suggestions, evidence, decisions and resulting knowledge in tables wherever practical.
- Use concise Given/When/Then steps and reusable state-oriented bindings rather than bindings for individual data values.
- Use scenario-local aliases for facts and suggestions, independent of production identifier generation.
- Compare expected collections exactly, including missing or unexpected results; express empty collections explicitly.
- Keep fixtures synthetic, small, deterministic and self-contained.
- Describe observable behaviour rather than internal classes, algorithms or persistence details.
- Use ordinary unit tests for low-level logic where Gherkin adds no value.

Tables are a specification notation, not a commitment to relational persistence.

## 6. Candidate first scenario: policy identity

Two independent views report potentially the same underlying policy. The capability proposes an identity relationship without merging records or asserting it as accepted knowledge.

```gherkin
Feature: Policy identity inference

  Scenario: Suggest a shared policy identity
    Given the following source facts
      | Id | PolicyRef | Insured      | Inception  |
      | F1 | POL-00123 | Acme Limited | 2026-01-01 |
    And the following target facts
      | Id | PolicyRef | Insured  | Inception  |
      | F2 | 00123     | ACME Ltd | 2026-01-01 |
    When the mock policy identity capability is invoked
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Proposed |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the established assertions should be empty
```

The mock can return a predefined suggestion for a known fixture. It need not implement policy matching, string normalisation or any AI algorithm. It must support an empty response for a controlled no-suggestion case. The test should exercise the real framework integration, not mock the lifecycle itself.

Here SamePolicyAs relates the policy referents of the facts, not the records themselves. The row-shaped facts and predicate vocabulary are illustrative; whether propositions should be represented at record or atomic attribute level remains open.

### Candidate lifecycle specification

```gherkin
Feature: Inference suggestion lifecycle

  Scenario: Accept a suggestion
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the following target facts
      | Id | PolicyRef |
      | F2 | 00123     |
    And the following inference suggestions
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Proposed |
    And the suggestion evidence is
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale        |
      | S1         | Accept   | Reviewer  | Fixture approval |
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Accepted |
    And the established assertions should be
      | Predicate    | Subject | Object | DerivedFrom |
      | SamePolicyAs | F1      | F2     | S1          |
    And the original facts should remain unchanged
```

Add an equivalent rejection scenario with expected Rejected status, retained decision, no accepted assertion and unchanged facts. Verify retained evidence and decision details explicitly in the executable specifications. Add a no-suggestion scenario and a single-view context scenario to guard against accidental dependence on both source and target being present.

These examples are draft specifications, not implemented tests or validated insurance rules.

## 7. C# first: starting point

Begin with a small .NET solution and an executable specification harness. Reqnroll is a candidate consistent with the SDLC; verify tooling compatibility before adoption.

Candidate layout, aligned with the broader SDLC:

```text
specs/
    capabilities/policy-identity.feature
    workspace/inference-lifecycle.feature
src/
    Bordereaux.Core/
    Bordereaux.Capabilities.Mock/
tests/
    Bordereaux.Specifications/
```

Keep domain state, capability contracts and lifecycle management independent of test bindings. The mock capability is a replaceable implementation of the same conceptual contract a future real capability will use. Use an in-memory workspace and avoid infrastructure abstractions that are not yet needed.

Do not finalise the class hierarchy, serialisation format, database schema or cross-language interface before the first behaviours are specified.

## 8. Implementation sequence (after scope review)

1. Review this scope and agree the initial example and vocabulary.
2. Write the first feature file with tabular source, target and expected suggestions.
3. Establish the minimal C# test harness and observe an expected failing specification.
4. Implement the smallest fact model, context, suggestion contract, mock capability and workspace needed to pass.
5. Specify and implement acceptance and rejection, retaining provenance and original facts.
6. Cover empty capability responses and single-view contexts; run all deterministic regression tests.
7. Review what the vertical slice has taught us before extending the architecture.

## 9. Definition of done

- [ ] Executable, table-first specifications precede production implementation.
- [ ] One common fact model supports context-specific source and target roles.
- [ ] A deterministic mock capability returns a structured, independently identifiable inference suggestion with evidence and origin.
- [ ] Proposed suggestions are distinct from accepted assertions.
- [ ] Explicit acceptance establishes a traceable assertion.
- [ ] Explicit rejection retains the decision without establishing an assertion.
- [ ] Original facts and evidential provenance remain intact.
- [ ] A capability may return no suggestion and a reasoning context need not contain both views.
- [ ] All deterministic acceptance specifications pass without Python, external AI or a database.

Passing these specifications demonstrates the framework behaviour only, not inference accuracy, business generalisation or production readiness.

## 10. Beyond the first slice

Candidate subsequent increments are a second mock capability consuming accepted shared knowledge, durable persistence, real deterministic reasoning and then a standalone Python or model-backed capability. Introduce each through new specifications while retaining existing lifecycle invariants. The wider solution design remains the architectural context, not a dependency checklist for the initial MVP.

Open decisions: exact proposition granularity and vocabulary, capability request/result shape, identity and provenance representation, evaluation semantics for conflicts or repeat decisions, and BDD tooling. Resolve these incrementally through specifications rather than designing the full framework upfront.
