---
layout: home

hero:
  name: "MonadicSharp.Recovery"
  text: "Self-healing pipelines for .NET"
  tagline: "Intercept specific failures, attempt recovery, and merge back to the success track — without breaking Railway-Oriented Programming flow."
  actions:
    - theme: brand
      text: Get Started
      link: /getting-started
    - theme: alt
      text: The Three Lanes
      link: /three-lanes
    - theme: alt
      text: GitHub
      link: https://github.com/Danny4897/MonadicSharp.Recovery

features:
  - icon: 🔄
    title: RescueAsync
    details: One-shot recovery. When a specific error occurs, attempt a single corrective action and merge back to the green track. If recovery fails, stay on the red track.
    link: /api/rescue-async
    linkText: RescueAsync docs

  - icon: 🔁
    title: StartFixBranchAsync
    details: Multi-attempt recovery with configurable delay. Try up to N times before giving up — each attempt is logged, delayable, and can target specific error predicates.
    link: /api/start-fix-branch-async
    linkText: StartFixBranchAsync docs

  - icon: 🛣️
    title: The Three Lanes
    details: Green (success), Amber (recovery), Red (failure). Recovery.Amber is a first-class lane — not an exception handler bolted on top.
    link: /three-lanes
    linkText: Concept docs

  - icon: 📡
    title: Recovery Telemetry
    details: Implement IRecoveryTelemetry to receive structured events for every recovery attempt — start, success, failure, and exhaustion. Integrates with OpenTelemetry.
    link: /api/telemetry
    linkText: Telemetry docs

  - icon: 🎯
    title: Error Predicates
    details: Target only the errors that should trigger recovery. Predicates compose — match by type, code, severity, or any custom condition. Other errors pass through unchanged.

  - icon: 🔗
    title: Composable
    details: Recovery operators chain naturally with MonadicSharp Bind/Map. No wrapping, no unwrapping — the amber track is transparent to the rest of your pipeline.
---

<div class="vp-doc" style="max-width: 1152px; margin: 0 auto; padding: 0 clamp(24px, 5vw, 64px) 48px;">

## What's new in v1.1.0

- Adds .NET 10 and .NET 11 targets while retaining .NET 8 and updates MonadicSharp to 1.6.0.
- `ErrorPredicates.HasAnyCode` now takes a case-insensitive snapshot of the supplied codes. Mutating the original array after creating the predicate does not change what it matches.

[GitHub release](https://github.com/Danny4897/MonadicSharp.Recovery/releases/tag/v1.1.0) · [NuGet](https://www.nuget.org/packages/MonadicSharp.Recovery/1.1.0) · [MonadicSharp Core](https://danny4897.github.io/MonadicSharp/)

</div>
