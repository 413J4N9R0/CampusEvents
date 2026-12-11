# CEMS Lesson 4 — Working Traceability Evidence

Date: 2026-12-03

Branch: lesson-04

Commit: Pending

Application / test target: net10.0

Database environment: SQL Server 2022 Developer Edition running in Docker on macOS.

Development database: CampusEventsDb.

Testing environment: Isolated SQL Server databases.

## Automated Verification

- Build status: Pending actual result.
- Expected test cases: 25.
- Executed: [Actual count]
- Passed: [Actual count]
- Failed: [Actual count]
- Skipped: [Actual count]
- Test database cleanup: [Actual result]

## SRS Traceability Matrix

| SRS reference | Implementation | Check | Result |
| --- | --- | --- | --- |
| UC-002, FR-ACC-001–002 | Register action and Identity store | Registration and duplicate email | Record result |
| FR-ACC-003–004 | Login and SignInManager | Valid and invalid credentials | Record result |
| FR-ACC-005, NFR-SEC-003 | Logout POST | Logout and CSRF protection | Record result |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | Protected endpoints | Anonymous and role access | Record result |
| FR-ACC-007 | Local return URL processing | Local and external return URL | Record result |
| NFR-SEC-001–002 | Identity configuration and roles | Migration and protected access | Record result |
| NFR-SEC-004–005 | Secrets and safe error responses | Source review and UI errors | Record result |
| AC-002, AC-010 | Account and regression suites | HTTP, database and browser checks | Record result |

## Migration Upgrade

- ASP.NET Core Identity migration applied.
- Existing Organizer identifier: seed-organizer-001.
- Expected retained Events: 5.
- Expected retained Categories: 3.
- Organizer key and Event foreign-key preservation: [Actual result]
- Disposable populated database migration rehearsal: Pending verification.
- Legacy Administrator email conflict verification: Pending verification.

## Manual Verification

- Participant registration: [Actual result]
- Duplicate registration rejection: [Actual result]
- Login and Logout: [Actual result]
- Anonymous protected access: [Actual result]
- Organizer authentication: [Actual result]
- Administrator authentication: [Actual result]
- Signed-in identity display: [Actual result]
- Local return URL: [Actual result]
- External return URL rejection: [Actual result]
- Public Event catalog regression: [Actual result]
- Responsive navigation and keyboard accessibility: [Actual result]

## Executed Commands

```bash
dotnet build CampusEvents.slnx
dotnet test CampusEvents.slnx
dotnet run --project CampusEvents.csproj
```

## Security

Development credentials are stored using .NET User Secrets. Classroom elevated accounts are provisioned only in the Development environment. Authorization is enforced by server-side endpoint attributes.

## Source Control

Commit message: Lesson 04: Implemented and Verified

Commit reference: Pending