# Bordereaux Rehab — Software development lifecycle

Status: agreed specification-led direction, 2026-12-13. Companion to [plan.md](plan.md) and [soldesign.md](soldesign.md). Tooling and detailed conventions are candidates to validate.

## 1. Engineering philosophy

Use behaviour-driven design and development (BDD) as the default engineering approach. Specifications precede implementation and describe observable behaviour rather than prescribing internal algorithms. Small synthetic examples make intelligence tangible, independently testable and progressively composable.

Apply the simplest sufficient intelligence to each problem. Do not build sophisticated capabilities in anticipation of hypothetical needs: introduce complexity when specifications demonstrate a gap. Specifications become an executable regression corpus and a shared language for human and AI-assisted development.

## 2. Specification scope

| Architectural component | Behaviour to specify |
|---|---|
| Semantic concept layer | Contextual meanings, bindings, relationships and constraints |
| Shared inference workspace | Claims, evidence, conflicts, provenance, context versions and decisions |
| Intelligence capabilities | Independent inference from explicit inputs, including abstention |
| Adaptive orchestration | Selection, combination, escalation and deliberate non-use of intelligence |

Also specify cross-cutting persistence, knowledge promotion, deterministic transformation execution, recovery and governance. Test individual components independently, then their contracts and cooperation, then complete source-to-target scenarios.

## 3. Executable toy examples

Use Gherkin-style Given/When/Then specifications with small synthetic tables, workbooks, semantic definitions, validated cases and expected outputs. Keep fixtures minimal and readable; introduce complexity incrementally.

### Statistical inference

```gherkin
Feature: Numerical relationship validation

  Scenario: Premium components reconcile
    Given a source table containing
      | Basic | Extra | Gross |
      | 1000  | 200   | 1200  |
      | 2000  | 300   | 2300  |
      | 500   | 100   | 600   |
    And a proposed relationship "Gross = Basic + Extra"
    When statistical intelligence evaluates the relationship
    Then all 3 records should reconcile
    And the maximum residual should be 0
    And supporting evidence should be returned
    And the claim should remain unapproved
```

Numerical agreement is evidence, not proof of semantic equivalence.

### Shared inference workspace

```gherkin
Feature: Independent contributions

  Scenario: Evidence accumulates without overwriting
    Given a proposed claim that "Brokerage represents commission"
    When semantic intelligence returns supporting evidence
    And statistical intelligence returns supporting evidence
    Then both evidence records should be retained
    And both should reference the same claim
    And their provenance should be preserved
    And neither should overwrite the other
```

Add scenarios for contradictory evidence, duplicate contributions, stale context, correlated evidence, checkpoint recovery and controlled promotion of reviewed knowledge.

### Adaptive orchestration

```gherkin
Feature: Appropriate intelligence selection

  Scenario: A previously validated source
    Given a recognised source structure
    And an applicable validated transformation
    And no evidence of structural drift
    When the orchestrator evaluates the source
    Then deterministic intelligence should be used
    And generative intelligence should not be invoked
    And the transformation should be validated
```

Test invocation decisions with controlled capability responses and recorded traces. Include cases requiring escalation, abstention and human review. Validation does not imply automatic approval.

### Ambiguous inference

```gherkin
Feature: Semantic ambiguity

  Scenario: Insufficient context to resolve premium terminology
    Given a source field named "Premium"
    And multiple applicable premium concepts
    And insufficient contextual evidence
    When semantic intelligence evaluates the field
    Then plausible candidates should be returned
    And the ambiguity should be retained
    And no binding should be automatically approved
```

These examples are illustrative specifications, not implemented tests or universal insurance rules.

## 4. Cross-language development and testing

Scenario B in the solution design means Python capabilities are ordinary standalone modules. Use the same versioned request/result contracts and representative fixtures in C# and Python. Candidate tooling: Reqnroll for .NET BDD, pytest-bdd and pytest for Python, standard .NET unit testing and JSON Schema for cross-language contract validation. Verify compatibility before adopting dependencies.

Keep feature files language-neutral where behaviour spans runtimes. Bind steps to the relevant implementation; do not duplicate every test in both languages. Test Python capabilities directly without a .NET host; test orchestration with C# mocks or fakes; test Python.NET adapters separately against the real Python implementation. Verify equivalent contract behaviour when swapping adapters.

Candidate repository layout:

```text
specs/
    semantic/
    workspace/
    capabilities/
    orchestration/
    integration/
fixtures/
    workbooks/
    concepts/
    cases/
    requests/
    expected/
contracts/
tests/
python/
```

Physical layout remains open. Use VS Code for independent C# and Python development and debugging, with pinned environments and reproducible test commands.

## 5. Deterministic and probabilistic behaviour

Use exact assertions for deterministic calculations, schema validity, provenance, state transitions and governance. Specify numeric tolerances and null, currency and precision semantics explicitly.

For probabilistic capabilities, assert acceptable candidate sets, ranking or retrieval criteria, evidence requirements, abstention and safety invariants rather than exact prose or unstable scores. Use controlled doubles for deterministic orchestration tests and separate real-model evaluations. Record model, prompt, configuration, seed where supported, and fixture versions. Repeated trials may be needed; fixed seeds do not guarantee reproducibility.

BDD establishes expected behaviour; empirical evaluation establishes how reliably it occurs. Evaluate accuracy, false acceptance, calibration, review effort, latency and cost on representative held-out data. Keep development examples separate from evaluation sets, hold out source families and use chronological replay to avoid leaking future validated experience. Do not treat passing toy examples as evidence of generalisation.

## 6. Development cycle

1. Describe a small problem and its expected behaviour before implementation.
2. Create minimal synthetic inputs, relevant context and expected claims or evidence.
3. Make the specification executable and observe the expected failure for missing behaviour.
4. Implement the simplest sufficient capability or framework change.
5. Run focused tests and relevant regression tests; refactor while preserving behaviour.
6. Introduce harder cases: ambiguity, drift, conflicting evidence, missing information and novel relationships.
7. Add or combine intelligence only where evidence shows it is needed.
8. Retain specifications, fixtures, decisions and measured outcomes in version control.

Use conventional unit tests for low-level logic rather than forcing every assertion into Gherkin. Treat changed specifications as explicit changes to expected behaviour, not a way to make failing implementations pass.

## 7. AI-assisted development and quality gates

Specifications and contracts are the primary instructions for coding agents. Ask agents to implement against agreed behaviour, preserve existing tests and report assumptions, failures and deviations. Review specification changes separately from implementation changes where practical. Do not allow generated code to silently weaken assertions or promote unvalidated knowledge.

Candidate CI gates: contract validation, C# and Python standalone tests, deterministic integration tests, and a separate model-dependent evaluation suite. Run fast deterministic tests routinely; run expensive or nondeterministic evaluations on an explicit schedule or before relevant releases. Report failures and skipped tests distinctly. Keep synthetic or authorised fixtures only; no confidential bordereaux, credentials or sensitive review records in the public repository.

## 8. First milestone and decision status

Start with a small set of executable scenarios covering concept binding, numerical reconciliation, independent evidence accumulation, known-case reuse without generative inference, and ambiguous input requiring escalation or review. Demonstrate standalone Python tests, C# orchestration tests and one end-to-end hybrid scenario with persisted evidence.

Established direction: specification-led, behaviour-driven development using toy examples and progressive complexity.

Proposed: Gherkin, Reqnroll, pytest-bdd, shared fixture conventions, repository layout and CI gates. Validate these during the integration proof of concept. No test suite or tooling compatibility has yet been demonstrated.
