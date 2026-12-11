# CampusEvents — Operations SOP

## Purpose

Define a repeatable procedure for approving, deploying,
verifying and recovering CampusEvents releases.

## 1. Approve

- Identify the change owner and reviewer.
- Confirm the deployment target and maintenance window.
- Record the approved release commit.
- Record the release artifact SHA-256.
- Obtain deployment approval.

## 2. Preflight

- Confirm the target SQL Server and database identity.
- Review the current migration history.
- Verify protected application configuration.
- Confirm runtime and migration principal separation.
- Confirm the recovery point and backup owner.
- Verify that the release artifact matches its SHA-256.

## 3. Change

- Apply approved database migrations using the
  authorized migration principal.
- Deploy the approved Release artifact.
- Configure the required protected settings.
- Start or restart the application.
- Record the deployment environment and changes.

## 4. Verify

- Confirm successful application startup.
- Verify the public Event catalog.
- Verify authentication and authorization.
- Verify Organizer Event management.
- Verify Participant registration and cancellation.
- Verify Administrator workflows.
- Confirm persisted database records.
- Record smoke-test results and correlation IDs.

## 5. Respond

If deployment fails:

- Stop further deployment changes.
- Preserve relevant restricted diagnostic evidence.
- Notify the responsible deployment operator.
- Evaluate database schema compatibility.
- Redeploy the previous approved artifact when compatible.
- Escalate database recovery decisions to the DBA.

Application rollback does not automatically restore
deleted or modified database records.

## Responsible Owners

- Application maintainer.
- Deployment operator.
- Database administrator.
- Security and operations owner.

Named institutional owners and deployment approval
remain pending.

## Release Artifact Handoff

- Application: CampusEvents
- Target Framework: net10.0
- Configuration: Release
- Build Environment: macOS
- Artifact: artifacts/CampusEvents-Release.tar
- Source HEAD: b320848702c897c23d96c806d1b1acc0b08ab1b2
- Artifact SHA-256: b42914dfece5378e61ee4795de67570d7ae78ac354c1ca2293ebbb62caa5c271
- Source State: Working tree with Lesson 09 changes.
- Artifact Classification: Preliminary Release.

### Production Configuration

- ASPNETCORE_ENVIRONMENT=Production
- ConnectionStrings__DefaultConnection

Connection-string values must be supplied through
protected host configuration.

### Deployment Gate

Before production deployment:

- Confirm the approved hosting environment.
- Verify the target database identity.
- Review database migration history.
- Confirm runtime and migration principal separation.
- Verify protected secrets.
- Verify HTTPS and proxy configuration.
- Confirm Data Protection key custody.
- Confirm backup and recovery readiness.
- Identify the authorized deployment operator.
- Verify final regression test results.
- Verify the approved artifact checksum.

### Startup Procedure

Deploy the approved Release artifact using the hosting
provider's supported deployment mechanism.

Configure protected settings, apply approved schema
changes and start the application.

Verify application availability, authentication,
authorization, Event workflows and persisted data.

### Go/No-Go Decision

Decision: NO-GO for production promotion.

Approved hosting, institutional policies, final regression
evidence and deployment verification remain pending.

Production deployment is deferred to Lesson 10.

## Lesson 10 - Cloud Deployment

- Subscription: Azure for Students.
- Resource group: CEMS-RG.
- App Service: cems-413j4n9r0.
- Hosting plan: Windows F1.
- Runtime: .NET 10.
- Database: CampusEventsDb.
- SQL tier: Basic.
- Estimated SQL cost: $6.86/month.
- Deployment: GitHub Actions using OIDC.
- CI/CD: Successful.
- Live functional testing: UC-001 through UC-008 passed.
- Restart persistence: Verified.
- SQL migrations: Applied manually.
- Live application: Retain until grading is completed.

Instructor approval of the paid SQL fallback remains
unconfirmed.