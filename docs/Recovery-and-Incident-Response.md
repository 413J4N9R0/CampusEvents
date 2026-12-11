# CampusEvents — Recovery and Incident Response

## 1. Outage Runbook

### Possible Symptoms

- HTTP 500 responses.
- SQL Server connection failure.
- Database migration mismatch.
- Unavailable Event catalog.

### Initial Diagnosis

1. Confirm application availability.
2. Identify the deployed artifact and release commit.
3. Review restricted application and error logs.
4. Record relevant request or trace identifiers.
5. Verify SQL Server connectivity and database identity.
6. Review __EFMigrationsHistory.
7. Identify configuration or schema mismatches.

Use the minimum required database privileges.

Do not delete, reset or overwrite production data
during initial diagnosis.

### Escalation

The deployment operator coordinates application recovery.
The DBA authorizes database recovery operations.

## 2. Database Recovery

1. Obtain DBA or host operator approval.
2. Identify the approved backup and recovery point.
3. Restore the backup to a separate isolated database.
4. Verify sample Event records.
5. Verify current Registration records and capacity.
6. Verify Identity accounts and role memberships.
7. Verify Category relationships.
8. Verify __EFMigrationsHistory.
9. Record recovery results.
10. Obtain approval before production recovery.

Restored data must be treated as sensitive information.

## 3. Security Incident Playbook

### Scenario

An Administrator unexpectedly grants itself Organizer
membership and accesses a foreign Event registration roster.

### Detection

- Review OrganizerGrant security events.
- Review available roster-access evidence.
- Correlate actor IDs, target IDs and trace IDs.
- Identify suspicious privilege changes.

### Containment

- Notify the security and operations owner.
- Restrict the affected account.
- Remove unauthorized privileges when approved.
- Revoke affected authentication sessions.
- Prevent additional unauthorized access.

### Investigation

- Preserve limited security-event metadata.
- Determine which resources were accessed.
- Review role membership changes.
- Determine whether participant information was exposed.
- Escalate privacy concerns to the data/privacy owner.

### Recovery

- Restore approved role memberships.
- Review credential and key rotation requirements.
- Verify authentication and authorization.
- Restore account access only after approval.
- Confirm that unauthorized access has stopped.

### Post-Incident Review

- Document the incident and corrective actions.
- Review role governance and monitoring.
- Follow approved institutional notification
  and retention policies.

## 4. Recovery Objectives

- RPO: Recovery Point Objective.
- RTO: Recovery Time Objective.

Approved RPO: Pending institutional decision.
Approved RTO: Pending institutional decision.

Responsible owner: DBA and institutional operations owner.

Loss of Registration records may affect Event capacity
and participant expectations.

## 5. Tabletop Recovery Rehearsal

Environment: Local macOS development with Docker SQL Server.

Scenario: Loss of SQL Server connectivity.

Operator: Student application maintainer.

| Step | Responsible Owner | Evidence | Expected Result |
| --- | --- | --- | --- |
| Detect outage | Application maintainer | HTTP response | Failure identified |
| Review logs | Application maintainer | Restricted diagnostics | Cause investigated |
| Check SQL Server | DBA/operator | Container and connection status | Database availability identified |
| Recover connection | DBA/operator | Approved recovery action | Connection restored |
| Verify records | Application maintainer and DBA | Application and database checks | Data consistency confirmed |
| Escalate | Operations owner | Incident record | Further recovery authorized |

Rehearsal type: Tabletop simulation.

No production database was modified.
No physical backup or restore was executed.

Status: TABLETOP REVIEWED.

Pending: Authorized isolated backup/restore rehearsal,
approved RPO/RTO and production recovery verification.

## Lesson 10 - Recovery Update

The Azure application was successfully restarted.
Existing Events and Registrations remained available.

The recovery procedure consists of reviewing deployment
logs, verifying database connectivity and redeploying
a previously tested, schema-compatible Release artifact.

A physical database restore was not executed.
Redeploying the application does not reverse database
migrations.

Azure resources must remain available until grading
is completed.

