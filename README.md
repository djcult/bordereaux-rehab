# Bordereaux Rehab

**Shared understanding in the absence of a common ledger.**

*Giving bad data — and good ideas — a second chance.*

## The problem

Organisations participating in shared business activities often maintain independent systems of record. Each has its own terminology, structures, accounting conventions and interpretation of business events.

In insurance, bordereaux — reports exchanged between parties covering risks, premiums or claims — communicate information between these systems. They can differ substantially in structure and meaning, even when describing related business activity.

Exchanging data does not necessarily establish a shared understanding of it. A familiar column name may mean something different in another organisation; a required business value may be represented by several fields; records may disagree.

How can participants establish sufficiently justified shared understanding without adopting a common ledger?

## The proposed solution

Bordereaux Rehab is an experimental adaptive intelligence framework grounded in four complementary disciplines:

| Discipline | Architectural component | Purpose |
|---|---|---|
| Ontology | Semantic concept layer | Represent business meanings, relationships and constraints. |
| Epistemology | Shared inference workspace | Represent what is known, inferred or uncertain, with supporting evidence. |
| Reasoning | Independent intelligence capabilities | Interpret, reconcile and derive information. |
| Meta-reasoning | Adaptive orchestration | Select the appropriate intelligence for the problem. |

```mermaid
flowchart TD
    A[Independent source records] --> O[Adaptive orchestration]
    O <--> R[Independent reasoning capabilities]
    O <--> W[Shared inference workspace]
    W <--> S[Semantic concept layer]
    W <--> K[(Validated knowledge and experience)]
    O --> V[Proposed interpretation and validation]
    V --> T[Target representation or unresolved discrepancy]
    V --> H[Human review]
    H --> K
```

The framework combines deterministic, statistical, semantic, experiential, symbolic and generative intelligence. These capabilities are independently implemented and share context through explicit contracts. The aim is to apply the right intelligence at the right time, rather than rely on an LLM for every problem.

For example, one participant may report basic and additional premium separately while another requires gross premium. The framework can identify candidate meanings, retrieve previously validated relationships, test numerical consistency and propose a transformation for review. Numerical agreement alone does not establish business meaning.

Validated experience should improve both domain knowledge and the selection of reasoning strategies over time.

## What makes this different?

The objective is semantic interoperability without requiring uniformity of systems or data structures. Data transformation is an outcome of establishing understanding, not the defining purpose of the framework. The project does not propose a replacement ledger, assume all records agree, or promise automatic reconciliation of every discrepancy.

Insurance bordereaux are the initial application. The broader ambition is a reusable framework for coordinating different forms of intelligence across independently maintained representations of business reality.

## Project approach and status

Development is specification-led: small synthetic examples and executable behavioural specifications drive the introduction of capabilities and progressively harder problems.

The leading technical candidates are a C#/.NET core, standalone Python capabilities integrated through Python.NET, and MongoDB for persistent knowledge. These are candidates, not validated dependencies.

This is an experimental design-stage project. Performance, generalisation and commercial differentiation remain to be demonstrated.

## Further reading

- [Project plan](plan.md) — vision, scope, research hypotheses and milestones.
- [Solution design](soldesign.md) — architecture, shared state, persistence and technical candidates.
- [Software development lifecycle](sdlc.md) — specification-driven development and testing.
