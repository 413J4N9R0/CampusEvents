
# Lesson 05 — Organizer Event Forms, Validation, and Ownership

## Execution Context

- Date: 2026-12-04
- Branch: lesson-05
- Framework: ASP.NET Core MVC / .NET 10
- Database: SQL Server 2022 Developer
- Environment: macOS / Docker
- Development database: CampusEventsDb

## SRS Traceability Matrix

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-005, FR-EVT-001–003 | EventsController.Create, EventInputModel, Create.cshtml | Create POST, Manage GET, persisted owner, Draft status and CreatedAt | PARTIAL | Draft creation and server-assigned ownership implemented. |
| FR-EVT-005, BR-AUT-002 | Manage, Manage.cshtml | Unauthorized requests denied and owned list excludes foreign Events | IMPLEMENTED—UNVERIFIED | Owner-scoped query and role restriction. |
| FR-EVT-004, BR-EVT-001, BR-EVT-003–004 | EventInputModel, Category lookup, Create/Edit POST | Required fields, chronology, capacity and Category validation | PARTIAL | Invalid submissions must leave database rows unchanged. |
| FR-EVT-006, BR-AUT-004 | Edit GET/POST | Owned Draft updates and foreign, Published and Cancelled rejection | PARTIAL | Wider lifecycle functionality remains pending. |
| NFR-SEC-003, NFR-REL-001–002 | Antiforgery, guarded assignments and SaveChangesAsync | Rejected unauthorized or invalid mutations and successful persistence | IMPLEMENTED—UNVERIFIED | Security and reliability remain continuing obligations. |
| NFR-USA-002, NFR-ACC-001–003, NFR-COM-002 | Organizer Razor Views and site.css | Responsive layout, keyboard focus, labels and validation feedback | IMPLEMENTED—UNVERIFIED | Accessible form recovery. |
| FR-SRH-009, FR-ACC-001–007, AC-010 | Public catalog, Identity and cumulative test suite | Search, pagination and authentication regression tests | PARTIAL | Existing catalog and account contracts retained. |

## Automated Verification

Test file: OrganizerEventHttpTests.cs

| Test Group | Expected Cases | Observed Result |
| --- | --- | --- |
| R1 - Manage role and ownership | 1 | Pending recording |
| R2 - Valid Create | 1 | Pending recording |
| R3 - Invalid Create | 5 | Pending recording |
| R4 - Disallowed Edit | 3 | Pending recording |
| R5 - Owned Draft Edit | 1 | Pending recording |

## Cumulative Test Results

- Expected new tests: 11
- Build result: [Record actual result]
- Total tests: [Record actual result]
- Passed: [Record actual result]
- Failed: [Record actual result]
- Skipped: [Record actual result]
- Isolated database cleanup: [Record actual result]

## Manual Verification

| Scenario | Observed Result |
| --- | --- |
| Anonymous access to Manage | Redirected to Login |
| Participant access to Manage | Access denied |
| Organizer access to Manage | Management page displayed |
| Valid Create | Draft created |
| Invalid chronology | Validation error displayed |
| Invalid capacity | Browser validation observed |
| Category validation | Pending recording |
| Correct OrganizerId | Confirmed |
| Owned Draft Edit | Record actual result |
| Foreign Event Edit | Record automated/manual result |
| Published Event Edit | Record automated/manual result |
| Cancelled Event Edit | Record automated/manual result |
| Public catalog regression | Record actual result |
| Responsive layout | Record actual result |
| Keyboard navigation | Record actual result |

## Implementation Artifacts

- Controllers/EventsController.cs
- ViewModels/EventInputModel.cs
- Views/Events/Manage.cshtml
- Views/Events/Create.cshtml
- Views/Events/Edit.cshtml
- Views/Shared/_Layout.cshtml
- wwwroot/css/site.css
- tests/CampusEvents.Tests/OrganizerEventHttpTests.cs
- tests/CampusEvents.Tests/EventsControllerTests.cs

## Database Changes

No new migrations required.

EventInputModel is a request-specific model and is not an Entity Framework entity.

## Security Boundaries

- Organizer-only management routes.
- Server-side ownership validation.
- Draft-only editing.
- Antiforgery protection.
- Allowlisted editable properties.
- Server-assigned OrganizerId, Status and CreatedAt.
- Rejected mutations must not alter persisted records.

## Conclusion

Lesson 05 implements protected Organizer management,
Draft creation, input validation and owned Draft editing.
Verification status is based on recorded automated
and manual test results.

