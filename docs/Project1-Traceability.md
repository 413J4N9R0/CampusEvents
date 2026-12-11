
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

## Continuous Integration Verification

Workflow: CEMS CI
Runner: windows-2025
SDK: .NET 10
Database provider: SQL Server LocalDB
Workflow file: .github/workflows/cems-ci.yml

### Initial CI Execution

- Workflow run: CEMS CI #1
- Pull Request: #1
- Branch: lesson-09
- Duration: 8 minutes 19 seconds
- Result: Passed
- Workflow URL: https://github.com/413J4N9R0/CampusEvents/actions/runs/48485886539/job/148944525554
- Build commit: 1cab27a615c7bec950b5f64edc85c44c5efcd184
- Passed tests: 84
- Failed tests: 0
- Release ZIP SHA-256: 5BE8B2C74994A61050C666E592E071851FA620C2E3AAAA8E227982B22898DAC8

### Failure Gate Verification

- Temporary branch: ci-failure-test
- Intentional assertion failure: Verified.
- Release publication prevented: Verified.
- Test evidence retained: Verified.
- Temporary failing test removed: Verified.
- Restored CI execution: Passed.

### Branch Protection

Status: Passed

Production deployment remains pending Lesson 10.

## Final-Seat Concurrency Regression

Automated test:
CompetingRequests_ForLastSeat_OnlyOnePersists

Database provider: SQL Server
Local environment: macOS / Docker
CI environment: Windows / SQL Server LocalDB

Expected outcome:
- Only one competing registration succeeds.
- The second request receives a controlled refusal.
- Persisted registrations do not exceed Event capacity.

Automated regression result: REPLACE_WITH_ACTUAL_RESULT.

Separate controlled SQL Server lock-gate exercise:
NOT EXECUTED.

The automated regression covers selected concurrent
registration outcomes but does not establish every
possible transaction interleaving.

## Cross-Workflow Concurrency Verification

Implementation:
- Services/EventWriteLock.cs
- Services/RegistrationService.cs
- Controllers/EventsController.cs
- Controllers/AdminController.cs
- Controllers/RegistrationsController.cs

Concurrency mechanism:
SQL Server UPDLOCK and HOLDLOCK within transactions.

Required controlled scenarios:
- Edit vs Publish
- Edit vs Organizer Cancel
- Edit vs Administrator Cancel
- Edit vs Registration Cancel
- Register vs Event Cancel

Both operation orders require verification.

Implementation status: IMPLEMENTED.
Controlled interleaving tests: NOT EXECUTED.
Overall verification status: PARTIAL.

## Account Request Limit Verification

Policy: account-post
Permit limit: 5 requests
Window: 1 minute
Queue limit: 0
Partition: Request path and remote IP address

Protected endpoints:
- Account/Login POST
- Account/Register POST

Identity lockoutOnFailure: false.

Manual login throttling: Passed
Window replenishment: Passed

Automated HTTP integration tests: NOT EXECUTED.
Rejected registration database verification: NOT EXECUTED.
Independent IP partition verification: NOT EXECUTED.

Overall verification status: PARTIAL.

## HTTP Request Diagnostics Verification

Control: OPS-HTTP-LOG

Implementation: Program.cs
Environment: Local Development
Evidence sink: Application console

Enabled logging fields:
- RequestMethod
- RequestPath
- ResponseStatusCode
- Duration

Manual observations:
- Normal GET: HTTP 200.
- Rate-limited POST: HTTP 429.
- Direct error endpoint: HTTP 500.

Request and response bodies, headers, cookies,
and query strings are excluded by configuration.

Automated sensitive-data disclosure tests:
NOT EXECUTED.

Controlled non-Development exception test:
NOT EXECUTED.

Production logging access and retention:
PENDING HOST APPROVAL.

Overall verification status: PARTIAL.

## Security Event Verification

Implementation:
- AdminUsersController.cs
- AdminController.cs
- EventsController.cs
- AccountController.cs

Structured security event fields:
- Action
- ActorId
- TargetType
- TargetId
- Outcome
- TraceId
- OccurredAtUtc

Foreign Organizer roster access:
Manual verification PASSED.

Unauthorized participant data disclosure:
Not observed during the manual roster denial check.

Organizer grant and removal logging:
IMPLEMENTED.

Administrator cancellation logging:
IMPLEMENTED.

Server-resolved actor identification:
IMPLEMENTED.

Automated sensitive-data disclosure assertions:
NOT EXECUTED.

Successful and rejected privileged-action
log assertions: NOT EXECUTED.

Controlled unexpected application fault:
NOT EXECUTED.

Production log access and retention:
PENDING APPROVAL.

Overall verification status: PARTIAL.

## Dependency and Release Input Verification

SDK: .NET 10.0.202
Target framework: net10.0
Environment: macOS

Reviewed projects:
- CampusEvents.csproj
- tests/CampusEvents.Tests/CampusEvents.Tests.csproj

Direct and transitive dependencies: REVIEWED.
Vulnerability audit: REPLACE_WITH_ACTUAL_RESULT.
Advisory IDs and severities: REPLACE_WITH_ACTUAL_RESULT.

Release artifact: cems-release.zip
Artifact source: GitHub Actions CEMS CI
Build commit: REPLACE_WITH_CI_COMMIT.
SHA-256: REPLACE_WITH_CI_SHA256.
Workflow URL: REPLACE_WITH_WORKFLOW_URL.

Production deployment: PENDING LESSON 10.

## Local Hardening and Regression

Environment: macOS / SQL Server Docker

### Visitor
- Public catalog eligibility: PASSED.
- Search, Category filters and pagination: PASSED.
- Invalid page numbers and empty results: PASSED.
- Published and Cancelled Details: PASSED.

### Participant
- Login and Logout: PASSED.
- Registration and duplicate prevention: PASSED.
- Registration cancellation: PASSED.
- Last-seat and capacity guard: PASSED.

### Organizer
- Create, Edit, Publish, Cancel and Delete: PASSED.
- Foreign Event access denied: PASSED.
- Registration roster and dual-role access: PASSED.

### Administrator
- Administrator route protection: PASSED.
- Cross-owner Event cancellation: PASSED.
- Organizer role grant and removal: PASSED.
- Category uniqueness and deletion: PASSED.

### Security and Hardening
- Form validation and feedback: PASSED.
- Account rate limiting: PASSED.
- HTTP metadata logging: PASSED.
- Generic invalid-login feedback: PASSED.
- Dependency audit: PASSED.
- Foreign roster denial logging: PASSED.

Additional pending verification:
- Controlled non-Development exception.
- Isolated database outage.
- Complete sensitive-data redaction assertions.
- Direct negative POST and persisted-state checks not separately executed.
- Production deployment and persistence.

Overall verification status: PARTIAL.

## Accessibility, Compatibility and Performance

Environment: macOS / Local Development

- Keyboard navigation funciona.: PASSED.
- Visible focus en los controles.: PASSED.
- Formularios y paginación accesibles.: PASSED.
- Safari verificado.: PASSED.
- Chrome verificado.: PASSED.
- Laptop viewport verificado.: PASSED.
- Mobile viewport verificado.: PASSED.
- Contenido utilizable sin horizontal scrolling.: PASSED.

Browser versions: RECORD ACTUAL VERSIONS.
Tested viewport dimensions: RECORD ACTUAL DIMENSIONS.

NFR-PER-001: NOT VERIFIED.
Formal performance dataset and repeated timing measurements pending.

Overall verification status: PARTIAL.

## Deployment and Persistence Handoff

### Local Environment
- Operating System: macOS.
- Framework: .NET 10.
- Database: SQL Server 2022 (Docker).
- Database name: CampusEventsDb.
- Local persistence: VERIFIED FOR LESSON SLICE.

### Release Artifact
- Build configuration: Release.
- Artifact format: ZIP.
- CI workflow: CEMS CI.
- Final patched release artifact: PENDING CI REBUILD.

### Required Production Configuration
- ASPNETCORE_ENVIRONMENT=Production.
- Protected database connection string.
- Approved SQL runtime and migration identities.
- HTTPS configuration.
- Persistent Data Protection keys.
- Restricted diagnostic logging.

### Deployment Verification
- Live application URL: PENDING LESSON 10.
- Production database schema: PENDING LESSON 10.
- Deployed smoke tests: PENDING LESSON 10.
- Production persistence: PENDING LESSON 10.

AC-012 Status: PARTIAL.
Production deployment has not been verified.

## Production Security and Operational Readiness Review

| Control | Status |
| --- | --- |
| HTTPS, cookie and proxy settings | PENDING - LESSON 10 |
| Authentication ticket after restart | NOT EXECUTED |
| Browser security response headers | PENDING - LESSON 10 |
| HTTP request diagnostics | PARTIAL - Local verification |
| SQL Server runtime privilege | PENDING - LESSON 10 |
| Deployment migration authority | PENDING - LESSON 10 |
| Isolated SQL outage handling | NOT EXECUTED |
| Database backup and recovery | TABLETOP REVIEWED |
| Privileged identity incident | PARTIAL - Playbook documented |
| Vulnerability and sensitive-data review | PARTIAL |

### Operational References

- Operations-SOP.md
- Recovery-and-Incident-Response.md
- Project1-Traceability.md

### Outstanding Decisions

- Production hosting configuration.
- Runtime and migration database identities.
- Data Protection key storage.
- Log access and retention policy.
- Backup and recovery responsibilities.
- Final patched release artifact.

Physical database restore: NOT EXECUTED.

Production readiness status: PARTIAL.
Release decision: NO-GO pending Lesson 10 verification.

## Production-Safe Unexpected-Error Boundary

- Generic error view: IMPLEMENTED.
- Direct /Home/Error HTTP 500: VERIFIED.
- Generic error message: VERIFIED.
- Recovery navigation: VERIFIED.
- Production exception handler: IMPLEMENTED.
- Controlled non-Development exception: NOT EXECUTED.
- Isolated disposable database test: NOT EXECUTED.
- Temporary fault injection: NOT EXECUTED.

No temporary fault was introduced during this step.

Verification status: PARTIAL.
Controlled production-safe error verification remains pending.

## Usability and Browser Compatibility Review

- Navigation links según el rol del usuario.: VERIFIED.
- Page headings y form labels.: VERIFIED.
- Validation messages visibles.: VERIFIED.
- Confirmation forms accesibles mediante teclado.: VERIFIED.
- Destructive actions mediante POST, no GET.: VERIFIED.
- Pagination conserva los filtros y page size.: VERIFIED.
- Administration tables utilizables en pantallas pequeñas.: VERIFIED.

NFR-COM-001: Refer to browser versions and results recorded in Section 19.9.
NFR-COM-002: Refer to viewport dimensions and results recorded in Section 19.9.

Evidence: Local browser verification.
Formal accessibility certification: NOT EXECUTED.

## Performance Contract Verification

### NFR-PER-001

- Target response time: approximately 2 seconds.
- Dataset: up to 500 Events and 2,000 Registrations.
- Approved performance environment: PENDING.
- Browse measurements: NOT EXECUTED.
- Details measurements: NOT EXECUTED.

Status: PARTIAL.

### NFR-PER-002

- Database-side filtering: IMPLEMENTED.
- Database-side pagination: IMPLEMENTED.
- AsNoTracking queries: REVIEWED.
- Stable ordering: REVIEWED.
- Page sizes 10, 25 and 50: VERIFIED.
- Query composition: REVIEWED.

Status: PARTIAL.

Formal performance measurements remain pending.

## Final Release Handoff

- Branch: lesson-09.
- Build configuration: Release.
- Identity security remediation: Applied.
- CI result: Passed
- Workflow URL: https://github.com/413J4N9R0/CampusEvents/actions/runs/48701394220/job/149701606355
- Build commit SHA: 3a431a359fee9297f21fad29282ce6355325d16f
- Release ZIP SHA-256: 8707CBF4E968D7D29BFF4F37265016B470DA49C86801FAAC4E96F3FEB37C334A
- Tests passed: 84
- Tests failed: 0
- Total tests: 84
- Production deployment: PENDING LESSON 10.
- Release decision: NO-GO pending production verification.

## Final SRS Traceability Matrix — Lesson 09

### Verification Context

- Environment: macOS, .NET 10, SQL Server 2022 Docker.
- Branch: lesson-09.
- Previous evidence: Lessons 01–08 traceability records.
- Current evidence: Lesson 09 hardening, local regression, security review and CI Release handoff.
- Production verification: Pending Lesson 10.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
|---|---|---|---|---|
| UC-001, FR-SRH-001–009, AC-001 | EventsController, EventSearchViewModel, Index and Details | Local catalog, search, filtering and pagination reviewed | PARTIAL | Live deployment verification pending |
| UC-002, FR-ACC-001–007, AC-002 | ASP.NET Core Identity, AccountController | Local registration, login, logout and rate-limiting checks | PARTIAL | Production authentication pending |
| UC-005, FR-EVT-001–011, BR-EVT-001–010, AC-003 | Organizer event lifecycle | Local Create, Edit, Publish, Cancel and Draft Delete checks | PARTIAL | Deployed workflows pending |
| UC-003, UC-004, FR-REG-001–008, AC-004 | RegistrationService, RegistrationsController | Registration, duplicate prevention and cancellation checks | PARTIAL | Live verification pending |
| BR-REG-002–004, BR-EVT-009, BR-CAT-001–002, AC-005 | SQL constraints, EventWriteLock and EF migrations | Relational implementation and regression evidence | PARTIAL | Independent controlled contention verification pending |
| UC-006, FR-REG-009–010, AC-006 | Organizer Registration oversight | Owner, foreign-owner and dual-role boundaries reviewed | PARTIAL | Production verification pending |
| UC-007, UC-008, FR-ADM-001–007, AC-007 | Administrator modules | Local administration and role management checks | PARTIAL | Live administration pending |
| NFR-REL-001, AC-008 | EF Core and SQL Server persistence | Local persistence verification | PARTIAL | Production persistence pending |
| SRS §11, NFR-SEC-005, AC-009 | Error handler and controlled responses | Generic HTTP 500 response and validation reviewed | PARTIAL | Controlled Production exception test not executed |
| AC-010 | tests/CampusEvents.Tests | Refer to recorded regression and CI results | PARTIAL | Confirm final test counts and commit evidence |
| NFR-SEC-001 | Role and ownership authorization | Controller and local authorization review | PARTIAL | Additional negative HTTP tests pending |
| NFR-SEC-002 | ASP.NET Core Identity | Authentication and dependency security review | PARTIAL | Production configuration pending |
| NFR-SEC-003 | Anti-forgery validation | State-changing controller actions reviewed | PARTIAL | Complete missing-token tests pending |
| NFR-SEC-004 | User secrets and protected configuration | Local repository and configuration review | PARTIAL | Production secret custody pending |
| NFR-PER-001 | Browse and Details | Formal performance measurements not executed | PARTIAL | Approved dataset and timing evidence pending |
| NFR-PER-002 | Database filtering and pagination | Query composition and page sizes reviewed | PARTIAL | Final performance evidence pending |
| NFR-USA-001–004 | Navigation, validation and confirmation forms | Local usability review | PARTIAL | Deployed usability verification pending |
| NFR-ACC-001–003 | Semantic Razor markup and keyboard navigation | Local accessibility review | PARTIAL | Additional verification pending |
| NFR-REL-002–003 | Transactional registration and validation | Shared locking and regression review | PARTIAL | Controlled concurrency evidence pending |
| NFR-COM-001–002 | Responsive Razor views and CSS | Chrome, Safari and viewport review | PARTIAL | Refer to recorded browser versions and dimensions |
| AC-011 | Combined non-functional requirements | Lesson 09 hardening and quality review | PARTIAL | Outstanding quality checks remain |
| AC-012 | CI Release artifact and deployment | Refer to final Release handoff record | PARTIAL | Production deployment pending Lesson 10 |
| AC-013 | Root README.md | Deferred until final deployment | DEFERRED | Complete in Lesson 10 |

### Outstanding Verification

- Production deployment and live URL.
- Production SQL runtime and migration identities.
- Approved application time-zone policy.
- Controlled unexpected-error verification.
- Formal performance measurements.
- Independent controlled concurrency verification.
- Backup and recovery verification.
- Final README and repository handoff.

### Overall Status

PARTIAL — Local implementation, hardening and regression activities have been performed. Final acceptance remains subject to outstanding verification and Lesson 10 deployment evidence.

### Final Regression Test Results

- Date: December 10, 2026.
- Environment: macOS, .NET 10.0.202, SQL Server 2022 Docker.
- Configuration: Release.
- Total tests: 84.
- Passed: 84.
- Failed: 0.
- Skipped: 0.
- Duration: 310.6 seconds.
- Warnings: 1 — Blame diagnostic collector; all tests completed successfully.
- Initial execution: Interrupted due to suspected hang.
- Diagnostic rerun: Completed successfully.
- Result: PASSED.
- AC-010: VERIFIED FOR LESSON SLICE.

## Lesson 10 - Deployment and Final Acceptance

Date: December 11, 2026

| Verification | Observed result | Status |
| --- | --- | --- |
| Local regression tests | 84 passed, 0 failed, 0 skipped | VERIFIED |
| Azure App Service | Windows F1, .NET 10 | VERIFIED |
| Azure SQL Database | Basic tier | VERIFIED |
| Database migrations | Applied to Azure SQL | VERIFIED |
| SQL runtime identity | Separate read/write account | PARTIAL |
| Manual deployment | Public Events catalog accessible | VERIFIED |
| OIDC configuration | Managed identity with app-scoped Website Contributor | PARTIAL |
| Continuous Integration | Final workflow execution pending | PENDING |
| Continuous Deployment | Automated deployment pending | PENDING |
| Production Administrator | Live verification pending | PENDING |
| Production time policy | Final configuration pending | PENDING |
| UC-001 through UC-008 | Final live acceptance pending | PARTIAL |
| Production persistence | Restart verification pending | PENDING |
| README.MD | Installation and deployment instructions prepared | PARTIAL |

## Lesson 10 - Final Deployment and Acceptance

Date: December 11, 2026
Environment: Azure App Service and Azure SQL Database
Deployment approach: Hybrid

Deployment commit: 786f6afbcd6b9002ab97cfc9b90bbc563f468923
Workflow URL: [WORKFLOW URL](https://github.com/413J4N9R0/CampusEvents/actions/runs/48840462012)
Release SHA-256: 99471C82B07EE643AEAF395BA6ED15880FD26D3608F69AB405049F9DCA3B926D
Live URL: [AZURE URL](https://cems-413j4n9r0-asd0bxbte0grf0hy.chilecentral-01.azurewebsites.net/)

| Requirement | Verification | Status |
| --- | --- | --- |
| UC-001 | Public catalog, search, filters and paging | VERIFIED |
| UC-002 | Account registration, login and logout | VERIFIED |
| UC-003 | Participant event registration | VERIFIED |
| UC-004 | Registration cancellation | VERIFIED |
| UC-005 | Organizer event management | VERIFIED |
| UC-006 | Registration roster and ownership restrictions | VERIFIED |
| UC-007 | Administrator role and category management | VERIFIED |
| UC-008 | Administrator event management | VERIFIED |
| AC-008 | Data persisted after Azure restart | VERIFIED |
| AC-010 | Automated regression tests and successful CI | VERIFIED |
| AC-012 | Azure deployment and live use cases | PARTIAL |
| AC-013 | README and setup documentation | PARTIAL |
| CI | Successful build and automated tests | VERIFIED |
| CD | Successful OIDC deployment to Azure | VERIFIED |

Outstanding verification:

- Production time-zone policy.
- Runtime SQL privilege boundary.
- Production logging and authentication key policy.
- Formal performance measurements.
- Isolated database recovery rehearsal.
- Instructor approval of SQL Basic tier and Administrator bootstrap procedure.

The application was successfully deployed using GitHub
Actions. An initial OIDC authentication failure was
resolved through identity configuration. The application
was restarted and previously stored Events and
Registrations remained available.

## Production Identity Bootstrap

- Production Administrator initialized using ASP.NET Core Identity.
- Administrator and Organizer roles created successfully.
- Existing user accounts preserved.
- Organizer membership assigned through the application.
- Categories and events created in Azure SQL.
- Data persistence verified after App Service restart.
- Course approval for the bootstrap procedure remains pending.
- Isolated bootstrap testing was not performed.
- Final hosted use-case verification will be recorded during the demo.

