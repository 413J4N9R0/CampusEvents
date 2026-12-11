
# Lesson 08 — SRS Traceability Matrix

## Environment

- Date: December 6, 2026
- Branch: lesson-08
- Framework: ASP.NET Core MVC (.NET 10)
- Operating System: macOS
- Database: SQL Server 2022 Developer (Docker)
- Testing Framework: xUnit
- Testing Time Zone: UTC-04:00

## Implementation Summary

- Organizer registration oversight.
- Owner-based authorization.
- Dual-role registration access.
- Administrator Event oversight and pagination.
- Cross-owner Event cancellation.
- Organizer role assignment and removal.
- Category creation, editing, and deletion.
- Case-insensitive Category name uniqueness.
- Referential integrity protection.
- Administrative navigation and accessibility.
- Automated regression tests.

## Requirements Traceability

| Requirement | Implementation | Evidence | Status |
|---|---|---|---|
| UC-006, FR-REG-009, FR-REG-010 | Organizer registration oversight | Manual browser checks reported successful | PARTIAL |
| FR-ADM-001, BR-AUT-003, BR-AUT-004 | Administrator authorization | Manual access checks reported successful | PARTIAL |
| FR-ADM-002, UC-007 | Grant and remove Organizer access | Manual role checks reported successful | PARTIAL |
| FR-ADM-003, UC-008 | Administrator Event oversight | Event listing and pagination checked | PARTIAL |
| FR-ADM-004, FR-EVT-010, UC-008 | Administrator Event cancellation | Manual cancellation checked | PARTIAL |
| FR-ADM-005, FR-ADM-006, BR-CAT-001 | Category management and unique index | Category browser checks reported successful | PARTIAL |
| FR-ADM-007, BR-CAT-002 | Protected Category deletion | Manual deletion checks reported successful | PARTIAL |
| FR-ACC-006, AC-006, AC-007 | Role and ownership protection | Manual authorization checks | PARTIAL |
| AC-005, AC-009, AC-010 | Database integrity and regression tests | Final automated results pending confirmation | PARTIAL |

## Manual Verification

- Organizer registration oversight checked.
- Administrator navigation checked.
- Event oversight and pagination checked.
- Organizer role management checked.
- Category management checked.
- All 28 navigation links and buttons checked.
- Accessibility and inherited browser workflows checked.

## Automated Verification

- Inherited test cases: 69
- New implemented test cases: 15
- Expected implemented test total: 84
- Full lesson reference inventory: 90
- Additional reference cases not implemented: 6
- Final execution results: Pending confirmation.

## Database Changes

Migration: EnforceCategoryNameUniqueness

- Category Name maximum length: 100.
- Explicit case-insensitive SQL Server collation.
- Unique index: IX_Categories_Name.
- Existing Event-to-Category foreign key retained.
- Migration Up and Down methods reviewed.
- Unintended Registration self-reference corrected.

## Pending Evidence

- Final migration execution output.
- Final automated regression test results.
- Direct tokenless POST verification.
- Direct ineligible cancellation requests.
- Exact-start cancellation boundary.
- Direct referenced Category deletion POST.
- Before-and-after SQL Server row evidence.
- Additional six reference regression cases.

Unperformed scenarios are recorded as Not executed.

## Conclusion

Lesson 08 functionality has been implemented and
manually reviewed. Full verification remains subject
to the final automated test results and pending
evidence listed above.
