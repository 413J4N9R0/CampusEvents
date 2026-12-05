
# Lesson 07 — SRS Traceability Matrix

## Verification Environment

- Date: December 4, 2026
- Branch: lesson-07
- Framework: ASP.NET Core MVC / .NET 10
- Operating System: macOS
- Database: SQL Server 2022 Developer (Docker)
- Testing Framework: xUnit
- Test Database: Isolated SQL Server databases
- Fixed Test Clock: April 15, 2026, 12:00 PM UTC-04

## Automated Verification

| Verification | Result |
|---|---|
| Restore | Passed |
| Build | Passed |
| Inherited regression cases | 56 Passed |
| Registration service cases | 3 Passed |
| Details controller regression | 1 Passed |
| HTTP regression cases | 9 Passed |
| Total executed cases | 69 |
| Passed | 69 |
| Failed | 0 |
| Skipped | 0 |

## SRS Traceability Matrix

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
|---|---|---|---|---|
| UC-003; FR-REG-001–FR-REG-005; BR-REG-001–BR-REG-004 | Registration model, RegistrationService, protected Register POST, SQL Server indexes and transaction | Successful registration, duplicate rejection, Draft rejection, final-seat competition, authentication and antiforgery tests passed | PARTIAL | Additional manual eligibility and SQL evidence pending |
| UC-004; FR-REG-006–FR-REG-008; BR-REG-005–BR-REG-006 | Mine, owner-scoped Cancel, derived availability | Cancellation ownership test passed; successful browser cancellation and ownership checks | PARTIAL | Exact-start and Cancelled Event cancellation checks pending |
| FR-SRH-004; FR-SRH-008 | EventDetailsViewModel, persisted counts and Cancelled visibility | Details regression and manual availability checks passed | VERIFIED FOR LESSON SLICE | Public catalog and pagination retained |
| FR-EVT-011; BR-EVT-008 | Transactional Draft deletion and Registration existence check | DraftDelete_WithRegistration_IsRefused passed | PARTIAL | Additional manual anomalous Draft verification pending |
| FR-EVT-004; FR-EVT-006; BR-EVT-009 | Owned Edit transaction and capacity floor | Capacity floor, ordered writes and competing POST tests passed; browser capacity checks passed | PARTIAL | Additional manual persisted-state inspection pending |
| NFR-REL-001–NFR-REL-003; AC-005; AC-009 | SQL Server persistence, constraints and coordinated transactions | Relational and concurrent automated tests passed | PARTIAL | Two-session SQL Server lock observation pending |
| AC-004 | Participant Register, Mine and Cancel | Successful browser registration and cancellation; automated persistence checks passed | PARTIAL | Additional manual SQL evidence pending |
| AC-010 | Cumulative regression suite | 69 executed cases passed | PARTIAL | Final capstone acceptance and discovery evidence pending |
| FR-ACC-006 | Participant and Organizer authorization | Inherited authentication, authorization and ownership tests passed | PARTIAL | Administrator scope remains for subsequent lessons |

## Manual Verification

The following browser checks were completed:

- Successful Participant registration.
- Registration confirmation message.
- Current registration count increased.
- Remaining capacity decreased.
- Registration controls updated after enrollment.
- Full capacity displayed.
- Organizer capacity reduction below registration count rejected.
- Valid capacity increase accepted.
- My Registrations displayed current enrollment.
- Participant cancellation completed successfully.
- Cancellation confirmation displayed.
- Cancelled registration removed from the participant list.
- Remaining capacity increased after cancellation.
- Another participant's registration remained intact.
- Search and Category filtering remained functional.
- Page sizes 10, 25 and 50 remained functional.
- Cancelled Event Details remained accessible.
- Organizer navigation remained functional.
- Logout remained functional.
- Keyboard navigation and visible focus verified.

## Pending Verification

The following additional evidence remains pending:

- Independent SQL Server lock observation using two sessions.
- Manual direct POST duplicate registration rejection.
- Manual full-capacity POST rejection.
- Manual Draft, Cancelled and started Event registration rejection.
- Manual anonymous and tokenless POST verification.
- Manual foreign Registration ID cancellation attempt.
- Cancellation at or after the scheduled Event start.
- Cancellation of a Cancelled Event before its scheduled start.
- Manual anomalous Draft deletion verification.
- Manual simultaneous final-seat registration.
- Manual concurrent Register versus Capacity Edit.
- Additional SQL inspection of persisted Event and Registration rows.
- Independent test discovery output and detailed scenario evidence.

Automated coverage exists for several of these scenarios.
Pending manual evidence is not represented as completed.

## Conclusion

Lesson 07 implementation is complete.

The project builds successfully, and all 69 cumulative
automated test cases passed according to the recorded
verification results.

The core Participant registration, availability,
cancellation and Organizer capacity workflows were
verified through browser checks.

Additional manual verification remains pending before
full SRS acceptance can be claimed.
