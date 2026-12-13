# Bordereaux Rehab — Solution design

> How the pieces fit together.

Status: candidate technical architecture, 2026-12-12. Companion to [plan.md](plan.md). This document records design discussion and experiments to undertake, not committed dependencies or validated findings.

## 1. Architectural intent

The core IP is the adaptive framework that applies the right intelligence at the right time. The semantic concept layer is its foundation. Intelligence capabilities are independently implemented, testable, replaceable and invocable, working from shared state and context rather than depending directly on one another.

The leading candidate implementation is a C#/.NET core, Python capabilities integrated through Python.NET, and MongoDB as the authoritative document-oriented knowledge store. C# is the developer's most familiar language; Python offers a rich ecosystem for numerical computation, machine learning and model experimentation.

## 2. Candidate architecture

```mermaid
flowchart TD
    subgraph NET["C# / .NET application"]
        O[Adaptive orchestrator]
        C[Typed capability contracts]
        N[Native C# capabilities]
        B[Python.NET adapter]
        S[Shared context and semantic knowledge services]
        O --> C
        C --> N
        C --> B
        O <--> S
    end
    B <--> P[Embedded CPython capabilities]
    N <--> S
    B <--> S
    S <--> M[(MongoDB authoritative documents)]
    S <--> I[Derived graph and vector indexes]
    P -.-> L[Optional model inference endpoints]
```

Start with a modular application, not distributed microservices. MongoDB runs separately from the application; embedded CPython runs within the .NET process. Logical independence does not require a separate deployment for each capability.

## 3. Language allocation

| Responsibility | Leading candidate |
|---|---|
| Orchestration, policy and routing | C# |
| Shared context, typed contracts and semantic registry | C# |
| Governance, provenance and persistence | C# |
| Deterministic inference | C# |
| Statistical inference and profiling | Python / Polars, NumPy, SciPy |
| Semantic matching | Python / embeddings and rerankers |
| Experiential inference | C# CBR engine, with optional Python ranking models |
| Symbolic reasoning | C# or Python / NetworkX, SymPy |
| Generative reasoning | Language-neutral inference API, or Python adapter |
| Learned case ranking and routing | Python / scikit-learn, LightGBM, XGBoost |
| Transformation execution | Python / Polars, behind an engine-independent specification |

These allocations are hypotheses, not requirements. Excel extraction candidates include ClosedXML, Open XML SDK and openpyxl. Native .NET inference through ONNX Runtime is worth testing where model compatibility permits.

## 4. Python.NET integration

Python.NET embeds CPython and permits .NET to call native Python libraries without an HTTP boundary. Prefer self-contained Python modules with explicit entry points, wrapped in strongly typed C# adapters, rather than scattering dynamic Python calls throughout the core.

Use versioned, serialisable contracts for capability requests and responses, concept definitions, shared inference state and executable transformation specifications. JSON Schema is a candidate cross-language contract format. Pass data in batches; avoid per-cell interop calls. Evaluate Arrow-compatible exchange or file-backed data for large tables rather than serialising entire datasets to JSON.

The core must not depend on Python.NET types. Keep runtime lifecycle, environment configuration, GIL handling, exception translation and resource ownership inside the adapter. Test threading and concurrency, cancellation limitations, native dependency compatibility, memory consumption, debugging and deployment. An embedded native library failure may terminate the host.

Alternatives: Python subprocess workers for isolation, HTTP/gRPC services for deployment independence, or a Python-first modular application with Pydantic, Pyright, pytest, Ruff and uv. IronPython is less attractive for CPython-native scientific libraries. None is ruled out.

### Preferred integration pattern: Scenario B — standalone Python modules

Develop intelligence capabilities as ordinary, self-contained Python packages or modules, with explicit entry points. C# invokes those entry points through a strongly typed Python.NET adapter implementing the same capability interface as native C# implementations. Python capability code should not require Python.NET, CLR objects, or a running .NET host. Direct dynamic calls to third-party Python libraries from C# are useful for experiments but are not the preferred production pattern.

The C# framework owns orchestration, shared state, persistence and governance. A Python capability receives a context snapshot and task and returns structured candidates, evidence, provenance and errors. Use versioned JSON contracts for small structured messages and evaluate Parquet or Arrow for bulk tabular interchange. Keep transport and runtime-specific objects out of the capability contract so the same Python entry point can later run in a subprocess or service.

### Development and debugging in VS Code

Use one repository and VS Code workspace for both languages, with C# Dev Kit, Python, Pylance and Python Debugger extensions. Maintain a .NET solution and a Python project with its own pyproject.toml and locked dependencies (uv is the candidate environment manager).

Each Python capability should have a standalone debug entry point or test harness and automated pytest tests. For example:

```text
python/
    profiling/
        __init__.py
        capability.py
        debug_capability.py
        test_capability.py
```

Develop and debug Python directly in VS Code using the standard Python debugger: breakpoints, stepping, variable inspection and representative fixtures, without launching C# or embedding Python. The C# adapter must invoke the same implementation tested in standalone mode. Likewise, develop and debug the C# orchestrator independently using mock capability implementations and ordinary .NET tests.

Configure VS Code and the embedded CPython runtime to use the same compatible Python installation and project virtual environment (.venv), including its package paths. Python.NET runtime configuration must be tested rather than assuming that selecting the VS Code interpreter configures the embedded runtime automatically.

For integrated debugging, investigate attaching VS Code's Python debugger via debugpy inside the embedded interpreter while debugging the .NET host separately. Seamless stepping across the C#/Python boundary is not assumed. Test embedded debugger attachment, GIL handling and exception propagation on Windows early. Keep debug listeners local and disabled in normal execution.

Scenario B is the preferred integration pattern, while Python.NET itself remains a candidate pending the integration proof of concept.

## 5. Document-oriented persistence

The authoritative knowledge representation should be structured documents rather than requiring every evolving concept or case to be decomposed into relational tables.

MongoDB is the leading candidate because of its document model, indexing and C# and Python drivers. Keep persistence access behind the framework's knowledge services initially; Python capabilities receive context through contracts rather than independently mutating the knowledge base.

Candidate collections:

| Collection | Contents |
|---|---|
| Concepts | Stable identifiers, definitions, representations, scope, versions |
| Relationships | Typed inputs and outputs, expressions, applicability constraints |
| Cases | Source context, bindings, approved solutions, rejected alternatives |
| Source interpretations | Workbook structure, profiles, lineage and fingerprints |
| Inference runs | Working state, candidates, evidence and capability invocations |
| Review events | Approvals, corrections, rejections and provenance |
| Reuse outcomes | Retrieved cases, adaptations, success and feedback |

Keep large workbook payloads and bulk tabular data outside knowledge documents where appropriate, using references and content hashes. Avoid unbounded embedded arrays and respect MongoDB document size limits. Separate mutable working state from validated knowledge and append-only audit events.

Use application-level schema discipline despite flexible persistence: typed models, schema versions, stable IDs, contextual constraints, validation and controlled promotion of knowledge. MongoDB does not automatically enforce cross-document referential integrity; define consistency checks, optimistic concurrency and transaction requirements explicitly.

### One logical knowledge layer, multiple access representations

- Documents: authoritative concepts, cases, relationships and evidence.
- Graph: derived representation for dependencies, relationship traversal and symbolic composition. Multi-input transformations require explicit prerequisite handling, not just ordinary pairwise edges.
- Vectors: derived embeddings for semantic and experiential retrieval, with metadata filters and model/version provenance.

Keep graph and vector indexes rebuildable from authoritative records. Evaluate in-memory graph traversal and local vector indexes first; investigate MongoDB vector search availability for the chosen deployment or a separate vector engine such as FAISS or Qdrant. Do not assume vector search is available in every MongoDB configuration. No dedicated graph database is required initially.

Alternatives include LiteDB for an embedded .NET prototype, RavenDB, PostgreSQL JSONB with pgvector, SQLite JSON and ArangoDB. Evaluate operational complexity, query needs, integrity, backup and portability rather than assuming document storage is always superior.

## 6. Orchestration is not synonymous with agents

Expose a common orchestration strategy interface. Begin with explicit rules, then evaluate learned routing and bounded agentic orchestration against the same standalone capabilities and corpus. An agent may invoke capabilities as tools when novel problems justify investigation, but no capability needs to be an agent. Validation, approval, permissions and resource budgets remain enforced outside agent reasoning.

The principle of appropriate intelligence applies to orchestration itself: known cases may need only deterministic routing; ambiguous cases may benefit from learned selection; novel cases may justify an LLM-driven investigation.

## 7. Integration proof of concept

Build a small vertical slice before committing to the stack:

1. Define C# records and versioned capability contracts, with test fixtures.
2. Persist a semantic concept, a contextual relationship and a validated case in MongoDB; retrieve and version them.
3. Implement a native C# deterministic capability and basic case retrieval.
4. Invoke a Python Polars profiling capability via Python.NET and return typed evidence.
5. Invoke an embedding capability and retrieve relevant concepts or cases using a small derived vector index.
6. Route capabilities using an explicit policy, produce a declarative mapping, execute it and record human feedback.
7. Run the same Python entry point through a subprocess adapter to compare integration approaches.
8. Verify standalone Python debugging and tests in VS Code, native C# debugging with mock capabilities, and integrated debugpy attachment using the same project dependencies.

Measure correctness and reproducibility, cold and warm startup, interop overhead, memory, batch throughput, concurrent calls, error isolation, dependency setup, debugging effort, persistence integrity and index rebuildability. Use synthetic data and representative workbook sizes. Verify that capabilities can run independently and that replacing an adapter does not change orchestration or domain contracts.

## 8. Decision status

Established direction: shared semantic foundation, standalone intelligence capabilities and adaptive orchestration.

Leading candidates: C#/.NET core, Python.NET bridge, native Python intelligence libraries and MongoDB authoritative documents with derived graph and vector access.

Open: runtime and package versions, embedding models, process isolation, bulk data interchange, MongoDB deployment and vector indexing, consistency strategy, exact capability allocation and whether the hybrid is worth its complexity relative to Python-first.

No compatibility, performance or commercial novelty claims have yet been validated. Keep confidential data, credentials and sensitive review records out of the public repository. Update this document after the proof of concept and record decisions with supporting evidence.
