# WinFrost – Architecture Notes

This file contains the technical details behind the application.

## Technical Stack

### Runtime & Languages

* .NET (can be built for x86 or x64 via the solution)
* C# (primary language)
* Managed Extensibility Framework (MEF) for extensibility

### Infrastructure

* **WebView2** – Windows built‑in Chromium engine (currently used)
* **CEFSharp** – Chromium‑based engine (former choice)
* **GeckFX** – Gecko engine fallback (former choice)
* NuGet for dependency management

### Architectural Patterns

* **Facade** – Simplifies the UI into a unified launch mechanism.
* **Adapter** – Abstracts the underlying browser engine (currently WebView2).
* **Configuration Management** – Persists settings and global parameters.

## Architecture & Decisions

**Goal:** sandboxing and specialized UX for web content viewing.

**Trade‑offs:**

* **Engine dependency:** WebView2 is a mature Chromium engine but still evolving; zero‑day exposure is a known risk requiring user acceptance.
* **Internal complexity vs. stability:** The use of MEF and multiple underlying engine abstractions adds internal complexity, but is accepted to ensure a stable, high‑level API regardless of the engine.
* **Execution model:** The dual‑mode execution (Settings Form vs. Direct Browser Launch) requires environment introspection, adding branching logic complexity.

## Impact & ROI

* **Risk Mitigation Blueprint:** Provides a tangible architectural blueprint for isolating potentially insecure web code execution into a manageable process boundary.
* **Time Savings:** Eliminates the overhead of launching a full, general‑purpose browser for single‑site viewing needs.
* **Modularity:** The reliance on MEF suggests a pathway for incorporating custom, site‑specific plugins without modifying the core executable logic.
