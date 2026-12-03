## Lesson 02 — Relational Data and Public Event Catalog

| Requirement | Implementation | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | EventsController.Index and Details; Razor Views | Browser verification | PARTIAL | Search, filtering, pagination and registration availability pending. |
| FR-SRH-001 / BR-EVT-005 | EventsController.Index | SQL Server catalog regression test | IMPLEMENTED—UNVERIFIED | Published upcoming events only. |
| FR-SRH-002 | EventsController.Index | Chronological ordering and ID tie-breaker test | IMPLEMENTED—UNVERIFIED | Deterministic ordering. |
| FR-SRH-003 | EventsController.Details | Details browser verification and automated 404 test | IMPLEMENTED—UNVERIFIED | Published event details and controlled 404. |
| FR-SRH-004 | Details.cshtml | Event fields and configured capacity | PARTIAL | Registration availability pending. |
| FR-SRH-008 | Published-only Details query | Cancelled event direct-link scenario | DEFERRED | Pending lifecycle implementation. |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | ApplicationDbContext and InitialCemsCatalog | SQL Server schema inspection | IMPLEMENTED—UNVERIFIED | Date, capacity and relational constraints. |
| BR-CAT-001 | Category model | Category-name uniqueness | DEFERRED | Case-insensitive uniqueness pending. |
| BR-CAT-002 | Restricted-delete relationship | Foreign key inspection | IMPLEMENTED—UNVERIFIED | Restricted Category deletion. |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration, Razor Views and CSS | Security, accessibility and responsive checks | PARTIAL | Environment-specific verification required. |
| NFR-PER-001–002 | EF Core public catalog query | Generated SQL and database command logs | PARTIAL | Pagination pending. |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Models, queries, migrations and tests | Build, tests and browser verification | PARTIAL | Remaining workflows pending. |

### Verification Evidence

- Date: 2026-12-03
- Operating system: macOS
- Framework: .NET 10
- Database: SQL Server 2022 Developer in Docker
- Migration: InitialCemsCatalog
- Database configuration: Development User Secrets
- Test database configuration: CEMS_TEST_SQLSERVER
- Build result: Record actual result
- Tests discovered: Record actual count
- Tests passed: Record actual count
- Tests failed: Record actual count
- Tests skipped: Record actual count
- Fixture cleanup: Record actual result
- Public catalog: Verified
- Event Details: Verified
- Event Not Found page: Verified
- Generated SQL: Verified using debugger