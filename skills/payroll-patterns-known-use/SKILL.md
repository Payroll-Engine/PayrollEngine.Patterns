---
name: payroll-patterns-known-use
description: Check from public sources whether a named system applies a pattern of the Payroll Patterns pattern language, and draft a known-use report for the issue form of the pattern repository. Use when the user asks whether a payroll product, an open-source project or another system with periodic, regulated calculation applies a pattern, wants to report a known use, or looks for known uses that would raise a Proto-pattern to a Pattern.
license: MIT
compatibility: Requires web access to the pattern pages on patterns.payrollengine.org, to the public sources of the system under review and to github.com for the issue form.
metadata:
  version: "1.0.0"
---

# Payroll Patterns Known Use

A pattern of the [Payroll Patterns](https://patterns.payrollengine.org/) reaches the maturity *Pattern* with at least three independent known uses; below three it is a *Proto-pattern*. A known use is a system that applies the pattern, documented by a public source. This skill checks a candidate against the pattern page and drafts the report; the maintainers decide whether it is added to the page. It applies the use case [Report a Known Use](https://patterns.payrollengine.org/usecases/ReportKnownUse/).

The pages are the source. Page index: https://patterns.payrollengine.org/llms.txt — all pages in one file: https://patterns.payrollengine.org/llms-full.txt

## Workflow

1. **Read the pattern page** — *Intent*, *Solution*, *Participants* and the existing *Known Uses*. A system that is already listed needs no report.
2. **Find the public source** — documentation, source code, an article or a talk that describes the mechanism. A feature list or a marketing claim that names the result without the mechanism is not enough.
3. **Map the participants** — for each participant of the page, find its counterpart in the source and note where the source shows it (section, quote of at most a sentence, file and line).
4. **Classify** the candidate (table below).
5. **Check independence** (below).
6. **Draft the report** for the issue form and hand it to the user (below). Do not submit it, and do not change the pattern page or its maturity.

## Classification

| Result | When | Report |
|:---|:---|:---|
| Known use | the source shows the solution of the page with its essential participants | yes |
| Partial | the source shows part of the solution; name what is missing (for example transaction time without valid time) | yes, marked as partial |
| Same goal, other solution | the system solves the problem differently | no — explain the difference to the user |
| No evidence | the source does not show the mechanism | no — name the source that would be needed |

A system outside payroll is reported the same way; the maintainers decide whether it becomes a known use or an example of transfer to another domain. A system that shows an **anti-pattern** may be reported too: only with a public source that shows the behaviour, preferably the vendor's own documentation, described as facts without judgement.

## Independence

- Count systems, not products: several products on one code base, or several versions of one product, are one known use.
- A system built on a system that is already listed — an application or a fork of it — is not independent of it.
- The same author describing the same system in several sources is one known use.
- State the relation of the reporter to the system in the report; it does not exclude a known use, but the maintainers weigh it.

## Report

The issue form is `https://github.com/Payroll-Engine/PayrollEngine.Patterns/issues/new?template=known-use.yml`. Draft its fields:

| Field | Content |
|:---|:---|
| Title | `Known use: <pattern> in <system>` |
| Pattern or anti-pattern | the name exactly as on the page |
| System | product or project name, or the kind of in-house system and its domain |
| How the system applies it | the participant mapping of step 3, and where the system deviates from the page; for a partial known use, what is missing |
| Public source | the URLs, each with the section that shows the mechanism |
| Your relation to the system | ask the user: developer or maintainer, user or consultant, no direct relation |
| License | the user confirms that the description may be used under CC BY 4.0 — never confirm it for the user |

The form accepts its fields as URL parameters by their ids (`title`, `pattern`, `system`, `application`, `source`), URL-encoded: `…/issues/new?template=known-use.yml&title=…&pattern=…`. Offer the prefilled link when the text is short enough for a URL; otherwise hand over the fields as text.

## Rules

- **Public facts only.** No confidential details of employers, customers or contracts, nothing from a login-only area, nothing the user knows only from a project.
- **Evidence or no report.** Every claim of the mapping points to a place in the source; check that each URL resolves and shows the cited passage.
- **State what the source states.** Do not infer a mechanism from a result, and do not call a pattern established or count its maturity — that is the maintainers' decision.
- **Link, do not copy.** Quote at most a sentence of the source or the page.
