
# Lesson 06 – SRS Traceability Matrix

## Project Information

- Project: Campus Events Management System (CEMS)
- Lesson: 06 – Event Lifecycle, Business Rules, and Protected Mutations
- Date: December 4, 2026
- Branch: lesson-06
- Framework: .NET 10.0
- Database: SQL Server 2022 (Docker)
- Development Environment: macOS / Visual Studio Code

## Implementation Summary

- Implemented protected Publish and Cancel operations.
- Implemented Draft deletion confirmation and permanent deletion.
- Enabled editing of owned Draft and Published Events.
- Prevented editing of Cancelled Events.
- Preserved direct Details access for Cancelled Events.
- Updated the Organizer management interface.
- Implemented lifecycle feedback using TempData.
- Enforced authentication, authorization, ownership, and antiforgery validation.
- Updated inherited tests and added lifecycle regression tests.

## SRS Traceability Matrix

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-005, FR-EVT-007, BR-EVT-002 | EventsController.Publish, Manage POST form, injected clock | Manual publication and automated lifecycle tests | IMPLEMENTED—UNVERIFIED | Advanced manual rejection checks pending |
| FR-EVT-008, BR-EVT-005, FR-SRH-001–002, FR-SRH-009 | Public Index search, filtering and pagination | Manual catalog visibility and page-size checks; automated tests | IMPLEMENTED—UNVERIFIED | Manual 26-event pagination scenario pending |
| FR-EVT-009, BR-EVT-006 | EventsController.Cancel, Manage POST form | Manual cancellation and automated lifecycle tests | IMPLEMENTED—UNVERIFIED | Advanced manual rejection checks pending |
| FR-EVT-010, FR-SRH-008, BR-EVT-007 | Cancelled status and public Details | Cancellation notice and catalog exclusion verified manually | VERIFIED FOR LESSON SLICE | Cancelled Events remain persisted |
| FR-EVT-011, BR-EVT-008 | Delete confirmation GET and DeleteConfirmed POST | Manual confirmation and deletion checks | PARTIAL | Registration count validation pending Lesson 7 |
| FR-EVT-004, FR-EVT-006, BR-EVT-009–010 | Draft and Published Edit actions | Manual valid and invalid edits; automated field validation | PARTIAL | Registration capacity floor pending Lesson 7 |
| FR-EVT-005, FR-ACC-006, BR-AUT-001–002, BR-AUT-004 | Organizer Manage, role and ownership guards | Manual anonymous and Participant access checks; automated ownership tests | PARTIAL | Additional Participant and Administrator workflows pending |
| NFR-SEC-001, NFR-SEC-003 | Authorization, ownership and antiforgery protection | Automated HTTP security tests | IMPLEMENTED—UNVERIFIED | Advanced manual HTTP probes pending |
| NFR-USA-003–004, NFR-ACC-001–003 | Confirmation View, feedback messages, semantic controls and CSS | Manual keyboard navigation, visible focus and responsive layout checks | IMPLEMENTED—UNVERIFIED | Screen-reader behavior not evaluated |
| NFR-REL-001–002, AC-003, AC-005, AC-009–010 | Guarded mutations and persisted Event state | Automated tests and manual browser observations | PARTIAL | Registration and capacity reliability pending |

## Automated Verification

- Build: Successful
- Initial test execution: 56 cases
- Initially passed: 55
- Initially failed: 1
- Skipped: 0
- Initial execution time: 203.3 seconds

The initial failure was caused by an incorrect expected HTTP status
for a GET request to the POST-only DeleteConfirmed action.

The expected status was corrected from MethodNotAllowed (405)
to NotFound (404), matching the original Lesson 06 test code.

### Final Test Results

- Total tests: 56
- Passed: PENDING FINAL RUN
- Failed: PENDING FINAL RUN
- Skipped: PENDING FINAL RUN

## Manual Verification Completed

- Future Draft publication.
- Published Event visibility in the public catalog.
- Published Event cancellation.
- Cancelled Event Details access.
- Cancelled Event exclusion from the public catalog.
- Safe deletion confirmation and Keep Event.
- Permanent Draft deletion.
- Published Event editing.
- Invalid date validation.
- Cancelled Event Edit rejection.
- Cancelled Event Delete rejection.
- Anonymous access restriction.
- Participant access restriction.
- Invalid login rejection.
- Successful login.
- Page sizes 10, 25 and 50.
- Draft Details rejection.
- Responsive layout.
- Keyboard navigation and visible focus.

## Pending Manual Verification

- Pagination with at least 26 matching Published Events.
- Direct HTTP requests for invalid lifecycle transitions.
- Foreign ownership probes using a second Organizer.
- Manual antiforgery rejection probes.
- Forged OrganizerId and Status fields.
- Complete SQL before-and-after snapshots.
- Screen-reader behavior evaluation.

Exact-start time boundaries are covered by automated tests
using FakeTimeProvider.

## Known Limitations

- Draft deletion does not yet validate current Registration counts.
- Published Event capacity does not yet enforce a Registration count floor.
- Concurrent lifecycle mutations require additional reliability protection.
- Additional Participant and Administrator workflows remain pending.

These limitations will be addressed in subsequent lessons.
