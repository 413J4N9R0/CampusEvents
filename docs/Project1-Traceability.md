
# Project 1 — CEMS traceability and acceptance evidence

## Environment

- Date: December 6, 2026
- Branch: lesson-09
- Framework: ASP.NET Core MVC (.NET 10)
- Operating System: macOS
- Database: SQL Server 2022 Developer (Docker)
- Testing Framework: xUnit
- Testing Time Zone: UTC-04:00

## Requirement status legend

- PLANNED: requirement-related implementation is scheduled.
- DEFERRED: requirement-related work has an explicit approved deferral.
- PARTIAL: only part of the required scope is complete or supported by observed results.
- IMPLEMENTED—UNVERIFIED: implementation exists; the relevant observed check is outstanding.
- VERIFIED FOR LESSON SLICE: a bounded behavior has been observed successfully.
- FAILED: an executed check did not meet its expected result.

## Requirement and acceptance records

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| AC-010 | tests/CampusEvents.Tests/ | Lesson 08 completion reported; detailed runner results pending | PARTIAL | Record actual test counts and Lesson 09 execution date. |
| AC-012 | Release publication; approved host | NOT EXECUTED | PARTIAL | Host, URL, migration, and live smoke evidence pending Lesson 10. |

## Inherited evidence

Previous lesson records retain their original dates,
environments, results, and limitations.

- [Lesson 05](lesson-05-traceability.md)
- [Lesson 06](lesson-06-traceability.md)
- [Lesson 07](lesson-07-traceability.md)
- [Lesson 08](lesson-08-traceability.md)

## Evidence context

Date: Pending |
Environment / dataset: Pending |
Procedure / command or scenario: Pending |
Observed outcome: Not executed |
Commit / repository reference: Pending


## Lesson 09 — Authorization and Secret Boundary Review

Requirements:
BR-AUT-001 through BR-AUT-004,
NFR-SEC-001 through NFR-SEC-004.

Review scope:

- Controller authorization attributes.
- Organizer ownership restrictions.
- Independent Administrator and Organizer roles.
- Dual-role registration oversight.
- POST and anti-forgery protection.
- Read-only GET operations.
- Development-only account seeding.
- Protected connection strings and account credentials.
- Direct route authorization.

Status: PARTIAL

Final automated regression and negative HTTP
verification remain pending.

## AC-012 — Release and Deployment Handoff

- Release configuration: Prepared.
- Release artifact: Generated.
- SHA-256 checksum: Recorded.
- Deployment SOP: Documented.
- Production host: Pending Lesson 10.
- Production migration: Not executed.
- Production deployment: Not executed.
- Live verification: Pending.

Operational references:

- [Operations SOP](Operations-SOP.md)
- [Production Readiness](Production-Readiness.md)
- [Recovery and Incident Response](Recovery-and-Incident-Response.md)

Status: PARTIAL.


