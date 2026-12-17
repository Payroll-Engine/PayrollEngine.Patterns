---
status: classic
---

# Regulation Share

*Also known as:* Shared Regulation · *Category:* Structural · *Maturity:* Proto-pattern

## Intent

Let many tenants use one regulation by authorizing its use instead of copying it: the provider owns and updates the regulation once, consumers reference it as a layer of their payroll.

## Context

A payroll provider serves many client tenants with the same statutory or industry rules. Each tenant has its own data and its own payroll; the rules are the same.

## Problem

How can many tenants use the same rules without every update being applied once per tenant?

## Forces

- A copy per tenant multiplies every update; a missed copy calculates with outdated rules.
- Tenants are isolated from each other; sharing must not expose one tenant's data to another.
- Not every rule set may be used by everyone; use must be authorized, possibly per division.
- An update of shared rules affects every consumer at once and must be introduced carefully.

## Solution

The provider tenant owns the regulation and marks it as shareable. A share authorizes a consumer tenant — optionally a single division — to use it. When a consumer's payroll resolves a regulation, it finds its own regulations and those shared with it; the shared regulation is read from the provider, never copied. Updates are new versions with a new effective date, published once by the provider and seen by every consumer from that date.

## Structure

```mermaid
classDiagram
  class Registry {
    +Add(regulation)
    +Share(share)
    +Resolve(tenant, division, name) Regulation
  }
  class Regulation {
    +Name
    +Owner
    +Shared
    +Publish(value, validFrom)
  }
  class Share {
    +Provider
    +Regulation
    +Consumer
    +Division
  }
  Registry o-- "*" Regulation
  Registry o-- "*" Share
  Share ..> Regulation
```

## Participants

- **Regulation** (`Regulation`)
    - owned by the provider tenant and marked as shared
- **Share** (`RegulationShare`)
    - authorizes a consumer tenant, optionally one division, to use the regulation
- **Registry** (`Backend`)
    - resolves a regulation for a tenant and division: its own or a shared one; rejects shares of unmarked regulations

## Structural code

The structural code shares the regulation R of provider P with tenant T1 and with division D1 of tenant T2; tenant T3 holds a copy. One update of R reaches T1 and T2/D1; the copy keeps the old value. Division D2 of T2 is not authorized, and a regulation not marked as shared cannot be shared.

```csharp
--8<-- "Patterns.Examples/RegulationShare/Structural.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RegulationShare/Structural.output.txt"
```

## Real-world code

The real-world code has a payroll bureau share its regulation `XX.Insurance` with the tenant Acme and with the division Retail of the tenant Globex; the tenant Initech imported its own copy. The bureau publishes a new version with the rate 1.3% from January 2027 instead of 1.2% — both illustrative, not statutory. In January 2027, Acme and Globex/Retail calculate with the new rate, Globex/Logistics is not authorized, and the copy still calculates with the old rate.

```csharp
--8<-- "Patterns.Examples/RegulationShare/RealWorld.cs"
```

**Output**

```text
--8<-- "Patterns.Examples/RegulationShare/RealWorld.output.txt"
```

## Consequences

**Benefits**

- One update serves every consumer; no consumer runs on outdated rules.
- Use is explicit and auditable: a share names provider, consumer and division.
- Tenant data stays isolated; only the regulation is shared.

**Liabilities**

- A faulty update reaches every consumer at once; shared regulations need a new effective date per change and careful testing.
- Consumers depend on the provider's release cycle; a consumer that needs a deviation adds a layer on top instead of changing the shared regulation.
- Removing a share breaks the payrolls that use it.

## Known Uses

- **Payroll Engine** — a regulation share names the provider tenant, the provider regulation marked as `SharedRegulation`, the consumer tenant and optionally a consumer division; the consumer references the shared regulation as a layer in its payroll, and changes to shared regulations should be introduced with a new effective date ([Regulation Sharing](https://payrollengine.org/Roles/Regulator/Automation/#regulation-sharing)). One import serves all tenants, with no per-tenant reimport on annual updates ([Shared Regulations](https://payrollengine.org/Concepts/RegulationDeployment/#shared-regulations)).
- **SAP ERP HCM** (partial) — standard schemas are stored cross-client and are visible in every customer client until changed, so one SAP-owned definition serves all clients; there is no explicit share with tenant or division scope, and customer schemas are client-specific ([Copying Schemas](https://learning.sap.com/courses/payroll-configuration-in-sap-hcm-for-s-4hana/copying-schemas_e6579f29-f4f6-4274-bb93-c265abbbbe43)).

## Related Patterns

- **[Layered Regulation](LayeredRegulation.md)** — the shared regulation is a layer of the consumer's payroll.
- **[Rules/Data Separation](RulesDataSeparation.md)** — a shared data regulation updates the values of every consumer.
- **[Supplement, Never Edit](SupplementNeverEdit.md)** — updates are new versions with an effective date.
- DDD: Shared Kernel.
