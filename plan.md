# Bordereaux Rehab — Project plan

> Shared understanding in the absence of a common ledger.
>
> Giving bad data — and good ideas — a second chance.

Status: living design document, architecture revision 4, 2026-12-13.

## 1. Vision and scope

### Conceptual foundation

Bordereaux Rehab explores how organisations can establish a shared understanding of business reality in the absence of a common ledger.

Organisations participating in shared business activities maintain independent systems of record, each with its own terminology, structures, conventions and interpretation of business events. Bordereaux are a mechanism for exchanging these representations, but the exchange of data does not necessarily establish a shared understanding of its meaning.

Rather than requiring participants to adopt a common system of record, Bordereaux Rehab explores how an adaptive intelligence framework can interpret, reconcile and translate between independently maintained representations of business reality.

The framework is grounded in four complementary disciplines:

- **Ontology:** representing business concepts, relationships and contextual constraints independently of their physical representation.
- **Epistemology:** establishing what is known, inferred or uncertain about the information exchanged, together with the evidence that supports that understanding.
- **Reasoning:** applying independent forms of intelligence to interpret and reconcile different representations of business reality.
- **Meta-reasoning:** determining which forms of intelligence to apply, individually or in combination, to establish a sufficiently justified understanding.

Through validated experience, the framework progressively develops both its knowledge of the business domain and its ability to reason about unfamiliar information.

The objective is semantic interoperability without requiring uniformity of systems, data structures or business representations. Data transformation is an outcome of establishing shared understanding, rather than the defining purpose of the framework.

Insurance bordereaux provide the initial application through which this general-purpose architecture will be developed and evaluated.

### Practical scope

Build a domain-agnostic adaptive intelligence framework for semantic interoperability between independent systems of record, centred on a semantic concept layer. The framework does not replace participants' ledgers, assume their records agree, or require a shared transactional schema. It aims to establish sufficiently justified interpretations for downstream use while retaining discrepancies and uncertainty. Independently implemented intelligence capabilities interpret heterogeneous Excel documents, infer mappings to target schemas and learn from validated outcomes. The intended differentiating IP is the flexible framework that selects the right level of intelligence at the right time, not a particular model or execution library. Insurance bordereaux are the first reference use case, not a constraint on the core engine.

Build for insurance. Architect for generalisation. Prove generalisation later.

### Core problem spaces

1. **Structural interpretation:** assume maximum input variety. Excel is a canvas, not necessarily a well-formed dataset. Inputs may originate from manual, automated or semi-automated processes.
2. **Semantic inference:** use business context to identify equivalent concepts, relationships and transformations, including many-to-one mappings such as X + Y = Z.
3. **Continuous learning and assurance:** capture human review, corrections and output validation; use these to improve future decisions and measure reliability.

See the [repository introduction](README.md) for a high-level overview of the problem and solution space.

## 2. Architectural principles

- Separate generic processing from configurable domain knowledge.
- Make the semantic concept layer the shared foundation of the solution, not a mandatory canonical data schema.
- Implement intelligence capabilities independently: standalone, replaceable, independently testable and invocable, with no direct dependencies on each other's internals.
- Share state and context through explicit contracts; orchestration selects, combines, repeats or escalates capabilities rather than enforcing a fixed pipeline.
- Prefer sufficient evidence and appropriate cost over unnecessary generative inference.
- Intelligence capabilities propose transformations; deterministic software executes them.
- Preserve source provenance, transformation lineage and version history.
- Treat missing or ambiguous information explicitly; never invent values.
- Keep models replaceable and benchmark alternatives.
- Make human review and application-level learning first-class capabilities.
- Treat confidence as evidence to be calibrated against observed outcomes, not an LLM's self-reported certainty.
- Validate both mapping rules and resulting data independently.

## 3. Conceptual architecture

The four conceptual disciplines correspond to the semantic concept layer (ontology), shared inference workspace (epistemology), independent intelligence capabilities (reasoning), and adaptive orchestration (meta-reasoning). Persistence and accumulated experience support all four. This framing does not require formal ontology languages, an epistemological calculus or learned orchestration from the outset. Shared understanding does not imply that independent records necessarily agree; preserve unresolved discrepancies and uncertainty.

See [soldesign.md](soldesign.md) for technical architecture and [sdlc.md](sdlc.md) for specification-led development.

```mermaid
flowchart TD
    A[Source workbook and target schema] --> O[Adaptive intelligence orchestration]
    O --> D[Deterministic inference]
    O --> P[Statistical inference]
    O --> S[Semantic matching]
    O --> C[Experiential inference / CBR]
    O --> Y[Symbolic reasoning]
    O --> L[Generative reasoning]
    D <--> K
    P <--> K
    S <--> K
    C <--> K
    Y <--> K
    L <--> K
    O <--> K
    subgraph Shared[Shared state and context]
        K[Working state, candidates and evidence] <--> M[Semantic concept layer]
        K <--> X[Experience and outcome store]
    end
    O --> E[Executable mapping specification]
    E --> F[Deterministic execution and validation]
    F --> G[Human review and assurance]
    G --> H[Approved target dataset]
    G --> X
    G --> M
    F --> K
```

### 3.1 Semantic concept layer

The central abstraction is meaning rather than a physical schema. Source and target fields bind to domain-scoped concepts with stable identifiers, definitions, representations, contextual qualifiers, relationships and constraints. A concept may have multiple source and target representations. Similar labels need not denote the same concept.

Maintain a lightweight, versioned concept registry that can evolve through validated experience. Seed only the vocabulary needed for the initial use case; the balance between seeded and emergent concepts remains open. New concepts, equivalences and generalised relationships require explicit approval. A validated individual mapping is not automatically a universally applicable semantic rule.

The concept layer is not a mandatory canonical record format. Direct source-to-target execution remains possible. Separate physical field identity, semantic concept identity and executable transformation specifications.

### 3.2 Independent intelligence capabilities

The following decomposition is proposed; the independence principle is established direction. Levels describe forms of intelligence, not a mandatory ordering or a claim that one is always more capable than another.

| Capability | Responsibility | Candidate implementation |
|---|---|---|
| Deterministic inference | Recognise exact structures, reuse approved rules and match explicit identifiers | Python, fingerprints, relational queries |
| Statistical inference | Profile data, detect patterns and test numerical relationships | Polars, statistical methods |
| Semantic matching | Propose concept bindings and rank semantic candidates | Embeddings, rerankers |
| Experiential inference | Retrieve and adapt validated cases | Case-based reasoning, hybrid retrieval |
| Symbolic reasoning | Compose compatible approved relationships and search constrained transformation spaces | Python, graph search, typed expressions |
| Generative reasoning | Propose novel concepts, interpretations and relationships when evidence is insufficient | Replaceable general-purpose or specialist LLM |

Each capability accepts a versioned context snapshot and task, and returns typed candidates, evidence, provenance, limitations and abstentions. It must be usable in isolation with supplied context and test fixtures. It must not invoke another intelligence capability directly. Shared infrastructure and libraries are permitted; cross-capability coordination belongs to orchestration. Capabilities may address overlapping tasks and corroborate or contradict each other.

### 3.3 Shared state and context

Provide common contracts for source observations and structural interpretations, target requirements, concept definitions and bindings, historical cases, candidate transformations, evidence, constraints, validation results and review outcomes. Distinguish per-run working state from durable validated knowledge. Preserve competing hypotheses rather than silently overwriting them. Version state and record provenance; control promotion to trusted knowledge through explicit review and governance.

### 3.4 Adaptive orchestration — intended core IP

The framework chooses the appropriate capability or combination for the current task, given available evidence, novelty, risk, cost, latency and policy. It can invoke capabilities independently, in parallel or iteratively, request further evidence, resolve conflicts or abstain and escalate to human expertise. A known mapping may require no model inference; a novel relationship may require generative reasoning and numerical tests. Human approval remains mandatory initially.

Start with explicit, inspectable routing policies. Later evaluate learned routing and evidence weighting against fixed-policy baselines. Record capability invocations, inputs, candidates, decisions, costs and outcomes so routing is auditable and improvable. Bound retries and search, and enforce validation and approval independently of routing. The proposed differentiator is the combination of shared semantics, interchangeable intelligence, evidence-aware selection and continuous learning; commercial novelty and performance are not established.

## 4. Structural interpretation

Extract workbook cells, formulas, formatting and metadata using conventional software. Use heuristics and AI selectively to resolve ambiguous structures.

Challenges include multiple worksheets, arbitrary header rows, titles, multi-row headers, merged cells, multiple tables per sheet, subtotals, hidden rows and columns, inconsistent dates, formulas, notes, formatting signals, transposed data and repeated headers.

### Intermediate representation

Represent logical tables, header hierarchies, data regions, aggregate rows, metadata, column profiles and original cell coordinates independently of the target domain. Preserve original values and formula provenance.

Illustrative source:

| Cert No | Assured | Premium.Basic | Premium.Additional |
|---|---|---:|---:|
| A001 | Smith Ltd | 1000 | 250 |
| A002 | Jones Ltd | 2000 | 100 |
| | Total | 3000 | 350 |

The workbook may contain a title, a GBP currency declaration and a merged Premium header above the two premium columns. The interpreter should identify those as metadata and hierarchy, and exclude the total row from the record dataset while retaining it for reconciliation.

## 5. Semantic inference and transformation

Provide target field definitions, data types, constraints, business terminology, relationships, sample values and approved examples. Compare direct LLM inference with embedding retrieval and reranking. Consider the full table context rather than isolated header similarity.

| Mapping class | Example |
|---|---|
| Direct | Currency to currency |
| Synonym | Assured to insured |
| Contextual | Certificate number to policy reference, where justified |
| Many-to-one | Basic plus additional premium |
| One-to-many | Address decomposition |
| Conditional | Derive status from multiple fields |
| Lookup | Country name to ISO code |
| Inherited | Workbook-level currency to every record |
| Aggregation | Transactions to policy-level totals |
| Structural | Flat records to nested objects |
| Unavailable | Required target field cannot be inferred |

### Executable mapping specification

Any inference capability may propose a declarative, validated specification rather than generate every output row.

```json
{
  "target_field": "total_premium",
  "mapping_type": "derived",
  "source_fields": ["Premium.Basic", "Premium.Additional"],
  "operation": "sum",
  "reasoning": "The source separates basic and additional premium.",
  "review_status": "pending"
}
```

This is an illustrative rule, not a universally valid insurance relationship. Execute approved rules with a constrained transformation engine. Define null handling, precision, currency and error semantics explicitly.

### Domain configuration

Keep schemas, terminology, definitions, relationships, validation rules and approved examples outside the generic engine. Insurance relationships such as gross premium, commission, taxes and net premium must be contextual, not assumed universally valid.

## 6. Continuous learning

Start with application-level memory rather than model fine-tuning.

### Experiential inference: case-based reasoning (CBR)

Use the retrieve, reuse, revise, retain cycle. Store cases at workbook, table, field, relationship, transformation and validation granularity. Retrieve using exact fingerprints, metadata filters, lexical search, concept queries, vector similarity and statistical compatibility. RAG is an optional way to supply retrieved experience to a generative model, not a prerequisite for CBR.

Retain concrete approved mappings alongside separately validated abstract patterns with typed input concepts, output concept, constrained expression and applicability conditions. Bind abstract inputs to current source fields, check preconditions, and return candidate specifications for execution and review. Symbolic composition is a separate capability invoked by orchestration, not an internal dependency of CBR.

Retain rejected mappings, corrections, contextual exceptions and case provenance. For example, Written Date may mean transaction booking date for a particular source rather than inception date.

### ML within CBR

First-order learning retains validated experiences; second-order learning improves how those experiences are used. Begin with explicit similarity weights and deterministic adaptation. Later test learned case relevance/ranking, similarity metric learning, adaptation ranking and case-base maintenance (clustering and utility). Capture retrieved cases, ranks, adaptations, actual reuse outcomes and negative examples from day one. Preserve full audit history even when optimising the retrieval index. Train and evaluate on chronological and source-family holdouts; avoid treating unreviewed candidates as negatives.

Separately, supervised ML may learn evidence weighting, correctness prediction, calibration and routing across capabilities. Pretrained embeddings and rerankers are ML too, but do not initially require training on our own cases. Polars is a computational engine, not a CBR or ML framework.

### Durable knowledge

| Learning layer | Knowledge retained |
|---|---|
| Workbook recognition | Previously encountered document structures |
| Source recognition | Organisation-specific conventions |
| Semantic knowledge | Approved synonyms and concepts |
| Transformation knowledge | Approved mapping and calculation rules |
| Decision history | Accepted, corrected and rejected suggestions |
| Confidence calibration | Observed reliability of decision classes |

Reuse exact approved mappings for recognised structures, subject to drift and validation checks. For changed structures, reuse relevant components and review changes. For unfamiliar sources, retrieve comparable approved examples and domain knowledge; escalate unresolved ambiguity.

Keep knowledge scoped to source, domain, schema version and relevant context. An approved interpretation of Written Premium at one organisation must not automatically become a universal rule.

Record reviewer decisions, corrected specifications, evidence, model and prompt versions, source fingerprints, schema versions and validation outcomes. Retain superseded decisions for audit. Prevent unreviewed suggestions from becoming trusted knowledge.

## 7. Confidence and human assurance

Candidate evidence signals:

- Structural certainty and document novelty.
- Semantic compatibility and domain support.
- Source/target type and value compatibility.
- Historical approval and correction outcomes.
- Reconciliation and business rule results.
- Agreement between independent inference methods.

Initially these are evidence signals, not calibrated probabilities. Collect review outcomes and test whether confidence predicts correctness on held-out examples. Separate mapping confidence from output data quality and structural confidence.

### Review application

Show each target field, proposed source fields, transformation rule, supporting evidence, source and output previews, validation failures and alternative candidates. Support approve, correct, reject and defer. Capture corrections as structured data. Allow review of structural interpretations as well as mappings and output records.

Require human approval initially. Later consider selective automation based on measured error rates, business criticality, drift detection and policy thresholds. Retain sampling and audit of automatically accepted mappings to detect errors and avoid biased feedback.

## 8. Evaluation

Primary outcome: reduce human effort required to produce a correctly transformed dataset without sacrificing quality.

Track structural interpretation accuracy, first-pass mapping accuracy, transformation accuracy, false acceptance rate, review time, mapping reuse rate, confidence calibration and straight-through processing rate.

Build a gold-standard corpus with correct structural interpretations, mappings and expected outputs. Include missing information, ambiguous cases, difficult layouts and invalid data. Hold out entire source organisations and document families to test generalisation. Replay chronological sequences to test learning without leakage from future review decisions.

Compare performance with and without historical memory. Benchmark each standalone capability, incremental combinations and adaptive routing against fixed routing and always-LLM baselines. Measure marginal accuracy, review effort, inference cost, latency, abstention, case retrieval relevance, adaptation success and cross-schema concept reuse. Test learned retrieval and routing separately from simpler policies. Report results by mapping class and source novelty. Do not assume automation improves monotonically.

## 9. Candidate technologies

These are experimental options, not committed dependencies.

| Component | Candidates |
|---|---|
| Excel extraction | openpyxl |
| Profiling | pandas, Polars |
| Structural inference | Python heuristics plus LLM |
| Semantic retrieval | Qwen3-Embedding, BGE-M3 |
| Candidate ranking | Qwen3-Reranker |
| Mapping inference | Qwen3.5, GPT-OSS, frontier API baseline |
| Specialist model experiments | TableGPT2, TableLLM |
| Transformation execution | Polars expressions |
| Validation | Pydantic, Pandera |
| Memory | SQLite initially, PostgreSQL later |
| Vector retrieval | FAISS, pgvector |
| API | FastAPI |
| Review interface | Streamlit initially |
| Local inference | OpenVINO |
| CBR and orchestration | Lightweight Python implementations |
| Concept registry and case store | SQLite, versioned structured records |
| Symbolic composition | Python, NetworkX or constrained planning |
| Learned ranking and routing | scikit-learn, LightGBM, XGBoost |

Benchmark general-purpose models before assuming specialist table models are necessary. Model compatibility and performance remain unverified. Use synthetic or appropriately authorised data for external inference. Never commit confidential bordereaux, personal data, credentials or sensitive review records to a public repository.

## 10. Implementation roadmap

### First milestone: minimal end-to-end learning system

Establish the shared concept and state contracts and standalone capability interface first. Implement a small concept registry, deterministic matching, semantic matching and basic CBR with explicit orchestration. Add statistical evidence and optional generative inference as needed; benchmark without requiring an LLM. Defer sophisticated symbolic composition and trained routing until evidence and experience justify them.

Take five varied workbooks, map to a common target schema, allow human correction, persist those corrections and introduce a sixth workbook to test whether historical knowledge improves performance. Compare against a no-memory baseline. This is a feasibility demonstration, not statistical proof.

### Indicative 12-week prototype

| Workstream | Indicative weeks | Deliverable |
|---|---|---|
| Corpus and evaluation | 1–2 | Gold-standard examples and repeatable benchmark |
| Structural engine | 2–4 | Excel ingestion and intermediate representation |
| Semantic mapping | 4–6 | Configurable domain knowledge and mapping specification |
| Execution and validation | 5–7 | Deterministic transformations and reconciliation |
| Review application | 6–8 | End-to-end review and correction capture |
| Learning and retrieval | 8–10 | Historical mapping reuse and confidence evidence |
| Model benchmarking | 10–12 | Comparative evaluation and learning replay |

Expand the initial corpus toward 30–50 diverse workbooks as practical. Test a second domain such as sales, inventory or accounting relatively early. The timeline is illustrative and depends on capacity and data availability.

## 11. Research hypotheses

- H1: Arbitrary Excel structures can be reliably interpreted using deterministic software and AI.
- H2: Generic AI models supplied with domain knowledge can infer complex schema mappings.
- H3: Retrieving validated decisions improves accuracy and reduces human effort without retraining.
- H4: Historical outcomes can predict reliability sufficiently well to support selective automation.
- H5: The same engine can support another domain by replacing its schema and domain knowledge.

- H6: A shared semantic concept layer enables validated knowledge reuse across source and target schemas without requiring a canonical record format.
- H7: Adaptive orchestration of standalone intelligence capabilities achieves a better accuracy, review effort, latency and cost trade-off than fixed or always-generative approaches.
- H8: Learned case relevance and adaptation improve CBR beyond manually weighted retrieval and deterministic adaptation.

All hypotheses require empirical testing.

## 12. Open questions and decisions

### Established direction

- Project name: Bordereaux Rehab.
- Insurance is the initial use case; the intended engine is domain-agnostic.
- Structural variability, contextual mapping and learning from human validation are the three core problems.
- Semantic concepts are the central architectural foundation.
- Intelligence capabilities are standalone implementations operating over shared state and context.
- Flexible selection of the appropriate intelligence at the appropriate time is the intended core IP.

### Proposed design decisions

- Intermediate representation separating structural interpretation from mapping.
- Declarative mapping specification and deterministic execution.
- Application-level learning before fine-tuning.
- Model-independent interfaces and a benchmark-driven approach.
- Six initial capability categories, CBR with hybrid retrieval, abstract patterns, symbolic composition and learned retrieval/routing are proposed designs, not proven or mandatory technologies.

### Open questions

- What is the minimal shared state and capability contract, and how should conflicts and concurrent updates be managed?
- How much concept vocabulary should be seeded versus learned, and who approves generalisation?
- What routing policy and evidence thresholds should govern capability selection and escalation?
- Which initial bordereau type and target schema should be used?
- How should the intermediate representation preserve formulas, formatting and lineage?
- What transformation vocabulary is sufficient for the first milestone?
- How should source identity and document drift be detected?
- How should review corrections be scoped, versioned and reconciled when they conflict?
- What error tolerances and evidence are needed before selective automation?
- Which models offer the best accuracy, latency and cost trade-off?
- What data can be safely used in development and evaluation?

## 13. Maintaining this plan

Update this document as discussions progress. Distinguish agreed direction, proposed designs, open questions and experimentally validated findings. Use descriptive Git commits to retain the evolution of the architecture. Introduce separate architectural decision records or evaluation documents when the plan becomes unwieldy.
