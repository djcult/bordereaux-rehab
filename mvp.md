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
| Epistemology | Reported facts, proposed inferences, accepted inferences and decisions |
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

Initially, direct SourceFacts and TargetFacts collections on ReasoningContext are sufficient; explicit organisation modelling and a separate Membership type are unnecessary. Preserve fact identity and provenance even when values coincide. Do not merge independent reports merely because they appear equivalent.

The specification syntax deliberately distinguishes source and target tables for readability. This does not imply separate storage models, a canonical ledger, directional identity relationships or a relational implementation.

## 4. Inference suggestion as a first-class concept

A capability receives a read-only ReasoningContext and returns InferenceSuggestion objects directly. An explicit task may be introduced when needed. It does not directly modify established knowledge or invoke other capabilities.

A suggestion is independently inspectable and addressable. Candidate minimum information:

| Element | Purpose |
|---|---|
| Identifier | Reference the suggestion independently of its producer |
| Proposition | Typed statement or relationship being proposed |
| Evidence | References to relevant facts or existing knowledge |
| Rationale | Explanation of why the proposition is suggested |
| Origin | Identity of the producing capability |
| Status | Derived from the decision: Proposed, Accepted or Rejected |
| Decision | Recorded evaluator, outcome and rationale, where evaluated |

The agreed MVP 1 model comprises Fact, Proposition, InferenceSuggestion, InferenceDecision, ReasoningContext and ReasoningWorkspace. Fact and Proposition remain separate. Proposition.Subject, Proposition.Object and suggestion evidence reference Fact objects. The workspace owns decision transitions; status is derived from the optional decision. AcceptedInferences is a filtered, read-only snapshot of the original accepted suggestions, not a second stored collection or separate Assertion type. Confidence scores are not required initially.

The framework owns the lifecycle:

```mermaid
flowchart TD
    F[Reported facts and existing knowledge] --> C[Mock intelligent capability]
    C --> S[Proposed inference suggestion]
    S --> D[Explicit evaluation]
    D -->|Accept| A[Accepted suggestion with provenance]
    D -->|Reject| R[Rejected suggestion retained]
    A --> W[Shared knowledge]
```

Creating a suggestion must not establish its proposition as accepted knowledge. Acceptance makes the original suggestion available as accepted knowledge; rejection makes no accepted inference available and does not establish the negation of the proposition. Both outcomes retain the suggestion and decision. Neither changes the original facts. Acceptance is a governance decision, not proof of objective truth.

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
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Controlled hypothesis |
    When the mock policy identity capability is invoked
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | Proposed | mock-policy-identity | Controlled hypothesis |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the accepted inferences should be empty
    And the original facts should remain unchanged

  Scenario: No suggestion from a source-only context
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    When the mock policy identity capability is invoked
    Then the inference suggestions should be empty
    And the accepted inferences should be empty
    And the context target facts should be empty
    And the original facts should remain unchanged

  Scenario: The same fact can belong to both roles
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the following target facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    When the mock policy identity capability is invoked
    Then the context source facts should be
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the context target facts should be
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the inference suggestions should be empty
    And the original facts should remain unchanged

  Scenario: Suggest identity using additional reference history
    Given the following source facts
      | Id | PolicyRef | Insured  |
      | F1 | POL-123   | Acme Ltd |
    And the following target facts
      | Id | PolicyRef | Insured      |
      | F2 | ABC-789   | Acme Limited |
    And the following source facts
      | Id | OldReference | NewReference |
      | F3 | POL-123      | ABC-789      |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale         |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2,F3 | Reference history |
    When the mock policy identity capability is invoked
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale         |
      | S1 | SamePolicyAs | F1      | F2     | Proposed | mock-policy-identity | Reference history |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
      | S1         | F3   |
    And the accepted inferences should be empty
    And the original facts should remain unchanged

  Scenario: Suggest a duplicate within the source view
    Given the following source facts
      | Id | PolicyRef | Insured      |
      | F1 | POL-123   | Acme Ltd     |
      | F2 | POL-123   | Acme Limited |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale          |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Possible duplicate |
    When the mock policy identity capability is invoked
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale          |
      | S1 | SamePolicyAs | F1      | F2     | Proposed | mock-policy-identity | Possible duplicate |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the context target facts should be empty
    And the accepted inferences should be empty
    And the original facts should remain unchanged
```

The mock can return a predefined suggestion for a known fixture. It need not implement policy matching, string normalisation or any AI algorithm. It must support an empty response for a controlled no-suggestion case. The test should exercise the real framework integration, not mock the lifecycle itself.

Here SamePolicyAs relates the policy referents of the facts, not the records themselves. The row-shaped facts and predicate vocabulary are illustrative; whether propositions should be represented at record or atomic attribute level remains open.

### Candidate lifecycle specification

```gherkin
Feature: Inference suggestion lifecycle

  Scenario: Accept an inference suggestion
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the following target facts
      | Id | PolicyRef |
      | F2 | 00123     |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Controlled hypothesis |
    And the mock policy identity capability is invoked
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Reviewed  |
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | Accepted | mock-policy-identity | Controlled hypothesis |
    And the recorded decisions should be
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Reviewed  |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the accepted inferences should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Accepted |
    And the original facts should remain unchanged

  Scenario: Reject an inference suggestion
    Given the following source facts
      | Id | PolicyRef |
      | F1 | POL-00123 |
    And the following target facts
      | Id | PolicyRef |
      | F2 | 00123     |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Controlled hypothesis |
    And the mock policy identity capability is invoked
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Reject   | Reviewer  | Reviewed  |
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale             |
      | S1 | SamePolicyAs | F1      | F2     | Rejected | mock-policy-identity | Controlled hypothesis |
    And the recorded decisions should be
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Reject   | Reviewer  | Reviewed  |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
    And the accepted inferences should be empty
    And the original facts should remain unchanged

  Scenario: Evaluate competing suggestions independently
    Given the following source facts
      | Id | PolicyRef | Insured  |
      | F1 | POL-123   | Acme Ltd |
    And the following target facts
      | Id | PolicyRef | Insured      |
      | F2 | 123       | Acme Limited |
      | F3 | 123-A     | Acme Limited |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale        |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | First hypothesis |
      | S2 | SamePolicyAs | F1      | F3     | F1,F3    | Other hypothesis |
    And the mock policy identity capability is invoked
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Confirmed |
    Then the inference suggestions should be
      | Id | Predicate    | Subject | Object | Status   | Origin               | Rationale        |
      | S1 | SamePolicyAs | F1      | F2     | Accepted | mock-policy-identity | First hypothesis |
      | S2 | SamePolicyAs | F1      | F3     | Proposed | mock-policy-identity | Other hypothesis |
    And the recorded decisions should be
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Confirmed |
    And the accepted inferences should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Accepted |
    And the suggestion evidence should be
      | Suggestion | Fact |
      | S1         | F1   |
      | S1         | F2   |
      | S2         | F1   |
      | S2         | F3   |
    And the original facts should remain unchanged

  Scenario: Preserve conflicting reported premiums after accepting identity
    Given the following source facts
      | Id | PolicyRef | Premium |
      | F1 | POL-123   | 1000    |
    And the following target facts
      | Id | PolicyRef | Premium |
      | F2 | POL-123   | 1200    |
    And the mock capability is configured to return
      | Id | Predicate    | Subject | Object | Evidence | Rationale        |
      | S1 | SamePolicyAs | F1      | F2     | F1,F2    | Shared reference |
    And the mock policy identity capability is invoked
    When the following decisions are applied
      | Suggestion | Decision | Evaluator | Rationale |
      | S1         | Accept   | Reviewer  | Confirmed |
    Then the accepted inferences should be
      | Id | Predicate    | Subject | Object | Status   |
      | S1 | SamePolicyAs | F1      | F2     | Accepted |
    And the context source facts should be
      | Id | PolicyRef | Premium |
      | F1 | POL-123   | 1000    |
    And the context target facts should be
      | Id | PolicyRef | Premium |
      | F2 | POL-123   | 1200    |
    And the original facts should remain unchanged
```

The acceptance and rejection scenarios each verify the complete outcome, including provenance and accepted knowledge. The additional behavioural scenarios cover competing suggestions, conflicting facts, additional evidence and single-view inference. Technical governance and snapshot invariants are exercised separately with NUnit. Keep one scenario per meaningful behaviour, rather than one scenario per assertion.

These examples mirror the executable feature files on the MVP 1 branch; they are not validated insurance rules. Execution verification is tracked in the implementation notes.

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
- [ ] Proposed suggestions are excluded from accepted knowledge.
- [ ] Explicit acceptance exposes the original suggestion as traceable accepted knowledge.
- [ ] Explicit rejection retains the decision without exposing an accepted inference.
- [ ] Original facts and evidential provenance remain intact.
- [ ] A capability may return no suggestion and a reasoning context need not contain both views.
- [ ] All deterministic acceptance specifications pass without Python, external AI or a database.

Passing these specifications demonstrates the framework behaviour only, not inference accuracy, business generalisation or production readiness.

## 10. Preferred next stages: close the learning feedback loop

MVP 1 establishes the inference suggestion lifecycle and captures the raw material for learning. It does not itself implement a learning feedback loop: retained decisions do not yet influence subsequent reasoning.

The preferred priority after MVP 1 is to demonstrate that feedback changes future inference and subsequently changes how intelligence is applied. Prove these architectural behaviours using simple deterministic C# capabilities before investing in more sophisticated intelligence or learning algorithms.

| Stage | Objective | Minimum demonstration |
|---|---|---|
| MVP 1 — Inference suggestion lifecycle | Controlled, traceable contributions to shared knowledge | Generate, accept or reject a suggestion and retain its evidence and decision |
| MVP 2 — First-order learning | Use validated experience to inform subsequent reasoning | A later inference activity produces a different, justified result because of an earlier review decision |
| MVP 3 — Second-order learning | Use experience to improve how intelligence is applied | An explicit orchestration policy changes capability selection or evidence handling based on recorded outcomes |

### MVP 2 — First-order learning

Close the loop from suggestion to evaluation, retained experience and subsequent inference. Start with two sequential inference activities and the same mock capability or a second simple mock capability operating through the shared knowledge layer.

A candidate table-first specification should compare otherwise identical subsequent tasks with different prior review histories:

| Prior experience | Expected subsequent behaviour |
|---|---|
| No applicable reviewed experience | Baseline suggestion or abstention |
| Applicable accepted inference | Reuse the validated relationship as evidence for a new suggestion |
| Applicable rejected inference | Do not reuse the rejected proposition as accepted knowledge; account for the rejection in context |
| Experience outside the applicable context | Baseline behaviour; do not generalise indiscriminately |

Keep initial facts, current task and other inputs controlled so the influence of experience is observable. Preserve references to the original suggestion, evidence and decision. Rejection is not proof of the opposite proposition; acceptance does not justify universal generalisation or automatic approval of a new suggestion.

Demonstrate the loop across distinct inference activities, not merely a capability reading an accepted inference during the same invocation. In-memory experience is sufficient initially; introduce durable persistence and restart/replay specifications when needed to demonstrate retention across application runs.

### MVP 3 — Second-order learning

Demonstrate a minimal feedback loop governing capability use rather than domain knowledge alone. Use simple mock capabilities, controlled review outcomes and explicit deterministic policy rules. For example, an applicable history of rejected suggestions could cause an additional validation capability to be invoked before another suggestion is presented for review.

Specify the initial history, current task, expected capability invocation trace and resulting suggestions in tables. Compare behaviour with and without relevant experience. Retain the basis for the changed routing or evidence policy. Do not equate fewer invocations or fewer suggestions with improved accuracy; toy specifications demonstrate adaptive behaviour, not empirical improvement.

Learned routing, statistical confidence calibration, model training and sophisticated evidence weighting are later candidates, not requirements for this stage.

### Priority and guardrails

- Keep MVP 1 scope unchanged.
- Prefer closing the first-order and second-order feedback loops over increasing the sophistication of individual capabilities or learning algorithms.
- Continue C#-first, specification-led, table-first development with deterministic fixtures.
- Introduce additional mock capabilities only where necessary to demonstrate the feedback behaviour; continue to use shared state rather than direct capability-to-capability dependencies.
- Defer Python/Python.NET, real AI models and MongoDB unless a specific specification demonstrates a need; durable persistence is a supporting concern rather than the definition of learning.
- Preserve the original inference lifecycle invariants and run the existing regression suite at every stage.

Only after these loops are demonstrated should more sophisticated reasoning, retrieval, statistical or generative capabilities become the preferred focus. The broader solution design remains the architectural context, not a dependency checklist.

Open decisions: exact proposition granularity and vocabulary, capability request/result shape, identity and provenance representation, evaluation semantics for conflicts or repeat decisions, experience applicability and retention rules, adaptive policy semantics, and BDD tooling. Resolve these incrementally through specifications rather than designing the full framework upfront.
