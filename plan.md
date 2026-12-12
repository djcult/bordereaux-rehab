# Bordereaux Rehab — Project plan

> Adaptive, context-aware data integration.
>
> Giving bad data — and good ideas — a second chance.

Status: living design document, initial draft, 2026-12-12.

## 1. Vision and scope

Build a domain-agnostic engine that interprets heterogeneous Excel documents, infers mappings to a target schema, executes transformations reliably and learns continuously from human validation. Insurance bordereaux are the first reference use case, not a constraint on the core engine.

Build for insurance. Architect for generalisation. Prove generalisation later.

### Core problem spaces

1. **Structural interpretation:** assume maximum input variety. Excel is a canvas, not necessarily a well-formed dataset. Inputs may originate from manual, automated or semi-automated processes.
2. **Semantic inference:** use business context to identify equivalent concepts, relationships and transformations, including many-to-one mappings such as X + Y = Z.
3. **Continuous learning and assurance:** capture human review, corrections and output validation; use these to improve future decisions and measure reliability.

## 2. Architectural principles

- Separate generic processing from configurable domain knowledge.
- AI proposes transformations; deterministic software executes them.
- Preserve source provenance, transformation lineage and version history.
- Treat missing or ambiguous information explicitly; never invent values.
- Keep models replaceable and benchmark alternatives.
- Make human review and application-level learning first-class capabilities.
- Treat confidence as evidence to be calibrated against observed outcomes, not an LLM's self-reported certainty.
- Validate both mapping rules and resulting data independently.

## 3. Conceptual architecture

```mermaid
flowchart TD
    A[Incoming Excel workbook] --> B[Structural interpretation]
    B --> C[Intermediate representation]
    C --> D[Semantic mapping engine]
    K[Target schema and domain knowledge] --> D
    D --> E[Executable mapping specification]
    E --> F[Deterministic execution and validation]
    F --> G[Human review and assurance]
    G --> H[Approved target dataset]
    G --> M[Learning and mapping memory]
    M -.-> B
    M -.-> D
    M -.-> G
```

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

The model should propose a declarative, validated specification rather than generate every output row.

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

Compare performance with and without historical memory. Report results by mapping class and source novelty. Do not assume automation improves monotonically.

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

Benchmark general-purpose models before assuming specialist table models are necessary. Model compatibility and performance remain unverified. Use synthetic or appropriately authorised data for external inference. Never commit confidential bordereaux, personal data, credentials or sensitive review records to a public repository.

## 10. Implementation roadmap

### First milestone: minimal end-to-end learning system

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

All five hypotheses require empirical testing.

## 12. Open questions and decisions

### Established direction

- Project name: Bordereaux Rehab.
- Insurance is the initial use case; the intended engine is domain-agnostic.
- Structural variability, contextual mapping and learning from human validation are the three core problems.

### Proposed design decisions

- Intermediate representation separating structural interpretation from mapping.
- Declarative mapping specification and deterministic execution.
- Application-level learning before fine-tuning.
- Model-independent interfaces and a benchmark-driven approach.

### Open questions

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
