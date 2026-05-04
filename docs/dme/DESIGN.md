# DESIGN: ORION MES (Manufacturing Execution System)

**Status:** Proposed  
**Author:** Antigravity (Engineering AI)  
**Last Updated:** 2024-05-04

---

## 1. Context & Problem Statement

### 1.1 Context
In modern industrial environments, the "Data Drift" (discrepancy between physical production and digital records) is a critical failure point. Traditional MES systems rely on manual data entry, late batch synchronizations, and mutable state models that lose the causal chain of events.

### 1.2 Problem Statement
- **High Operational Cost**: Existing solutions require heavy infrastructure (Kafka clusters, Redis, high-end managed DBs).
- **Inconsistency**: Lack of atomic guarantees between state changes and event notifications.
- **Complexity**: Rigid architectures that are hard to scale or refactor.

---

## 2. Goals & Non-Goals

### 2.1 Goals
- **Atomic Integrity**: Guarantee that every state change is accompanied by its corresponding event (Outbox Pattern).
- **Zero-Cost Foundation**: Operationalize the system with minimal infrastructure (Modular Monolith + SQL Express).
- **Multi-tenancy by Design**: Native isolation for multiple plants/tenants from day 1.
- **Deterministic Analytics**: OEE calculations based on an immutable event stream.

### 2.2 Non-Goals
- **Phase 1 Distributed Scaling**: We are not building microservices initially (to avoid the "Distributed Monolith" trap).
- **Real-time Streaming (SignalR)**: Postponed for Phase 1 to reduce operational complexity; replaced by Smart Polling.

---

## 3. Design Principles

- **Event-Driven First**: The system is a log of things that happened, not just a snapshot of the current state.
- **Domain-Driven Design (DDD)**: Business logic is encapsulated in the Aggregate Root (`Order`), protecting invariants.
- **Modular Monolith**: High cohesion, low coupling. Ready to be split into services when scale requires it.
- **Clean Architecture / VSA**: Implementation follows Vertical Slice Architecture for better maintainability.

---

## 4. Technical Architecture

### 4.1 High-Level Diagram
```mermaid
graph TD
    Client[Angular Dashboard] -- REST / RFC 7807 --> API[Orion.Api]
    API -- Command --> VSA[Vertical Slice Handler]
    VSA -- Atomic Transaction --> DB[(SQL Server)]
    DB -- Save --> State[Entity State]
    DB -- Save --> Outbox[Outbox Table]
    
    Worker[BackgroundProcessor] -- Polling 1s --> Outbox
    Worker -- Internal Dispatch --> Handler[Projection Handler]
    Handler -- Update --> ReadDB[(Read Models / OEE Snapshots)]
```

### 4.2 Tech Stack
- **Backend**: .NET 8, EF Core, MediatR, Serilog.
- **Database**: SQL Server (Express in Phase 1).
- **Frontend**: Angular 16+, Signals, Kendo UI.
- **Observability**: Structured Logging with CorrelationId.

---

## 5. Data Model & Consistency

### 5.1 Atomic Integrity (The Outbox)
To ensure that we never lose an industrial event, we implement the **Outbox Pattern**. Every command executes a single transaction:
1. Update Aggregate State.
2. Insert Domain Event into `OutboxEvents` table.

### 5.2 Multi-tenancy
A **Global Query Filter** is applied to all entities based on `TenantId`. Security is enforced at the framework level, not left to the developer's choice.

---

## 6. API Design

The API follows **RESTful** principles with **RFC 7807** (Problem Details) for error reporting. 
- Commands return `200 OK` (Monolith execution).
- Idempotency is enforced via `ClientKey`.

---

## 7. Security & Compliance

- **Authentication**: JWT-based (HS256) with embedded `tenant_id` and `permissions`.
- **Authorization**: RBAC (Role-Based Access Control) with granular permissions.
- **Audit**: Every mutation is logged with `CorrelationId` and `CausationId`.

---

## 8. Alternative Considered: Microservices
**Why Rejected?**
While scalable, microservices introduce distributed transaction complexity (Sagas, 2PC) and high operational costs for a first edition. The Modular Monolith provides the same logical boundaries with 90% less complexity.

---

## 9. Success Metrics (SLOs)
- **Data Drift**: < 0.1%
- **Actionable Latency**: < 5s
- **OEE Precision**: ±0.5%
