# CEMS Lesson 2 — Working Traceability Evidence

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | EventsController.Index, Details; Events Razor Views | Catalog and Details browser scenarios | PARTIAL | Public catalog and Details retrieval are implemented. Search, filtering, pagination, and registration availability remain pending. |
| FR-SRH-001 / BR-EVT-005 | EventsController.Index; Views/Events/Index.cshtml | SQL Server catalog test and public-list browser observation | IMPLEMENTED—UNVERIFIED | Published/upcoming predicate implemented. |
| FR-SRH-002 | EventsController.Index | Ordering assertion and generated SQL inspection | IMPLEMENTED—UNVERIFIED | Chronological order and ID tie-breaker implemented. |
| FR-SRH-003 | EventsController.Details; Views/Events/Details.cshtml | Published Details browser scenario and automated Draft/missing-ID 404 test | IMPLEMENTED—UNVERIFIED | Details and controlled missing-resource response implemented. |
| FR-SRH-004 | Views/Events/Details.cshtml | Displayed Event fields and configured capacity | PARTIAL | Current availability requires the active-registration count. |
| FR-SRH-008 | Published-only Details query | Direct-link Cancelled Event scenario | DEFERRED | Previously Published Cancelled Event Details visibility remains pending. |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | ApplicationDbContext; InitialCemsCatalog migration | Applied-schema check-constraint and foreign-key inspection | IMPLEMENTED—UNVERIFIED | Date, capacity, and Category constraints mapped. |
| BR-CAT-001 | Category relational mapping | Category-name uniqueness scenario | DEFERRED | Case-insensitive Category-name uniqueness remains pending. |
| BR-CAT-002 | Event–Category restricted-delete mapping | Migration foreign-key inspection | IMPLEMENTED—UNVERIFIED | Restricted Category deletion configured. |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration, 404 handling, Views/Events, wwwroot/css/site.css | Safe configuration, keyboard navigation, error page, and viewport checks | PARTIAL | Environment-specific verification required. |
| NFR-PER-001–002 | EventsController.Index | Generated SQL and database-command logs | PARTIAL | Eligibility evaluated in SQL; result count remains unbounded in Lesson 2. |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Relational models, queries, migrations, tests, and setup workflow | Migration, restart, test output, browser checks, and repository references | PARTIAL | Final acceptance remains pending. |

## Evidence Context

- Date: 2026-12-03
- Operating System: macOS
- Framework: .NET 10
- Database: SQL Server 2022 Developer
- Database Environment: Docker
- Docker Container: cems-sql
- Migration: InitialCemsCatalog
- Configuration: Development User Secrets
- Test Connection: CEMS_TEST_SQLSERVER
- Test Isolation: GUID-named SQL Server databases
- Test Clock: Fixed UTC-04
- Expected Automated Tests: 2
- Actual Passed:
- Actual Failed:
- Actual Skipped:
- Test Database Cleanup:
- Commit Reference:

## Manual Verification

- Public event catalog
- Published and upcoming event filtering
- Chronological ordering
- Event Details navigation
- Controlled HTTP 404 response
- Generated SQL inspection
- Database persistence
- Keyboard accessibility
- Responsive layout
- Empty public catalog

## Remaining Work

- Search and Category filtering
- Pagination
- Authentication and authorization
- Registration availability
- Cancelled Event Details visibility
- Category-name uniqueness
