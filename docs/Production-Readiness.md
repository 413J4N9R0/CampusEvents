
# CEMS — Production Readiness

## Environment

- Project: CampusEvents
- Branch: lesson-09
- Development: macOS
- Framework: .NET 10
- Local Database: SQL Server 2022 Developer (Docker)
- Production Host: Pending Lesson 10

## Operational Control Register

| Control ID | Owner | Environment and artifact | Check / observation | Status | Decision or next action |
| --- | --- | --- | --- | --- | --- |
| OPS-ACCOUNT | Application maintainer | Account endpoints and HTTP tests | Pending limiter test | NOT VERIFIED | Choose limiter budget and lockout policy |
| OPS-HTTP-LOG | Application/host operator | HTTP logging middleware and restricted diagnostic sink | Pending metadata and redaction check | NOT VERIFIED | Approve fields, access and retention |
| OPS-SQL | Deployment operator / DBA | Runtime and migration identities | Pending privilege review | NOT VERIFIED | Confirm approved principal separation |
| OPS-RECOVERY | Backup operator | Isolated SQL recovery | Pending rehearsal | NOT VERIFIED | Confirm restore access and target |

## Operational Status Legend

- VERIFIED
- NOT VERIFIED
- INCONCLUSIVE
- NOT APPLICABLE
- BLOCKED—HOST NOT SPECIFIED
- BLOCKED—POLICY UNDECIDED

## Release Readiness Decision

Status: NOT VERIFIED

Production deployment and live verification remain
pending until Lesson 10.


## Account Security Policy

- Policy name: account-post.
- Protected endpoints: POST /Account/Login and POST /Account/Register.
- Algorithm: Fixed Window.
- Permit limit: 5 requests.
- Window: 1 minute.
- Queue limit: 0.
- Partition: Request path and remote IP address.
- Rejection status: HTTP 429.
- Retry-After header supplied when available.
- Identity lockout on failure: Disabled for this exercise.
- Existing authentication behavior retained.
- Production rate limits and trusted proxy configuration
  require review before deployment.
- Verification: Pending execution.



## HTTP Request Logging Policy

- Logging category:
  Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware
- Logging level: Information.
- Request method: Enabled.
- Request path: Enabled.
- Response status code: Enabled.
- Request duration: Enabled.
- Combined logs: Enabled.
- Request and response bodies: Excluded.
- Headers, cookies and tokens: Excluded.
- Query strings: Excluded.
- Development sink: Local console.
- Development owner: Application maintainer.
- Production owner: Deployment operator.
- Production logging sink: Pending Lesson 10.
- Production access and retention policy: Pending.
- Production control status: NOT VERIFIED.
- Local verification results: Pending confirmation.


## Production Configuration Inventory

### Application Environment

- Target Framework: net10.0
- Development OS: macOS
- Database: SQL Server 2022
- Development database host: Docker
- Production host: Pending Lesson 10
- ORM: Entity Framework Core
- Authentication: ASP.NET Core Identity

### Configuration Inventory

| Configuration | Development Source | Production Owner or Source | Required Review |
|---|---|---|---|
| ConnectionStrings:DefaultConnection | User Secrets | Protected hosting configuration | Encryption and least privilege |
| SeedAccounts:* | Development User Secrets | Not deployed | Development-only seeding |
| ASPNETCORE_ENVIRONMENT | Local launch profile | Deployment operator | Production error handling |
| Application time zone | Local environment | Application maintainer | Consistent time interpretation |
| Identity cookie | Identity configuration | Application maintainer | Secure, HttpOnly, SameSite and expiration |
| Data Protection key ring | Local developer profile | Key custodian | Protected persistent storage |
| Proxy, TLS, ports and SQL access | Local Docker environment | Infrastructure operator | Trusted proxies and restricted access |

## Database Privilege Matrix

| Authority | Responsibility | Restricted Privileges |
|---|---|---|
| Application Runtime SQL Principal | Normal EF Core and Identity queries and writes | No sa, sysadmin, unrestricted db_owner or schema migrations |
| Migration/Deployment SQL Principal | Apply reviewed EF Core migrations | Not used for everyday requests |
| SQL Server Administrator / DBA | Database administration, backups and recovery | Not used as the normal application identity |
| Identity/Security Authority | Privileged account provisioning and role governance | Not automatically equivalent to application roles |
| Data/Privacy Owner | Registration data access, retention and disclosure | No authority based solely on database credentials |

### Database Security Policy

- Development currently uses a local SQL Server instance.
- Production runtime and migration identities must be separate.
- Runtime permissions must follow least privilege.
- Runtime permissions must be tested against actual application operations.
- Migration credentials must not be stored in runtime configuration.
- SQL Server administration is separate from the CEMS Administrator role.
- Production principal provisioning and testing: NOT VERIFIED.

## Cookie and Data Protection Policy

- Production cookies must use HTTPS-only transport.
- Authentication cookies must use HttpOnly.
- SameSite policy must be reviewed.
- Cookie expiration and renewal must be explicitly defined.
- Data Protection keys require protected persistent storage.
- Key encryption, access permissions, backup and rotation must be defined.
- Multiple application instances must share an approved key ring.
- Key custodian: Deployment operator, pending confirmation.
- Production key storage location: Pending.
- Production verification: NOT VERIFIED.

## Network and Host Security

- HTTPS and HSTS required in production.
- Forwarded headers accepted only from trusted proxies.
- SQL Server network access must be restricted.
- Application process must operate with minimum privileges.
- File, socket, key-ring and logging permissions must be restricted.
- Production network and TLS verification: Pending Lesson 10.

## Credential Lifecycle

- Runtime credential owner: Deployment operator.
- Migration credential owner: Deployment operator / DBA.
- Credentials must be stored outside source control.
- Credential rotation and revocation procedures must be defined.
- Configuration changes must not require committing secret values.
- Diagnostic logs and key backups require restricted access.
- Production credential lifecycle: NOT VERIFIED.

## Application Role Governance

- Organizer and Administrator remain independent roles.
- Registration oversight requires Organizer membership.
- Registration oversight rule:
  Organizer AND (owner OR Administrator).
- Administrator-only accounts cannot access participant rosters.
- Administrators can grant or revoke Organizer membership.
- Self-granting Organizer membership requires governance review.
- Application roles do not grant SQL Server administrative privileges.

## Production Configuration Decision

Status: BLOCKED — HOST NOT SPECIFIED

Production configuration, runtime permissions, migration
permissions, cookie settings, key persistence and network
controls require verification on the approved deployment host.


## Query and Pagination Review

### Public Event Catalog — FR-SRH-009

- Published and upcoming Events only.
- Search and Category filters applied before materialization.
- Filtered CountAsync query.
- Category eager loading.
- Supported page sizes: 10, 25 and 50.
- Stable ordering by StartDateTime and Id.
- Database-side Skip and Take.
- Invalid page-size handling.
- Page normalization and last-page clamping.
- Search, Category and page-size state retained.

### Administrator Event Oversight — FR-ADM-003

- All Event statuses and owners.
- Category and Organizer eager loading.
- Supported page sizes: 10, 25 and 50.
- Stable ordering and database-side pagination.
- Page state retained after cancellation.

### Role-Specific Query Boundaries

- Event Details: availability restrictions.
- My Registrations: authenticated user scope.
- Organizer Events: persisted owner scope.
- Registration Oversight: authorized Event-first query.
- Administrator Events: intentional cross-owner access.

### Performance Review

- Avoid premature query materialization.
- Avoid unnecessary per-row database requests.
- Preserve Event-row transaction boundaries.
- Large dataset and repeated roster load measurements:
  NOT VERIFIED.

Status: PARTIAL.

Final regression and performance evidence remain pending.


## Static Asset Delivery Review

- Configuration: Release.
- Environment: Local Development.
- MapStaticAssets and WithStaticAssets: Reviewed.
- CSS URL: /css/site.css?v=[fingerprint].
- Fingerprinting: Query-string versioning observed.
- HTTP status: 200 OK.
- Content-Type: text/css.
- Content-Length: 9585 bytes.
- ETag: Present.
- Last-Modified: Present.
- Response Cache-Control: Not present.
- Content-Encoding: Not present.
- Browser memory cache: Observed before disabling cache.
- Direct server response: Verified with cache disabled.
- JavaScript: Not observed on the Events page.
- Server: Kestrel.
- Local published artifact: bin/publish.
- Production host verification: Pending Lesson 10.

Status: PARTIAL.

## Application Time Policy

- Current implementation: TimeProvider.GetLocalNow().DateTime.
- Event date input: HTML datetime-local.
- Database date storage: SQL Server datetime2.
- Local development time zone: UTC-04:00 (Puerto Rico).
- Existing fixed-clock test convention: UTC-04:00.
- Approved institutional time zone: Pending approval.
- Daylight Saving Time policy: Pending approval.
- Proposed application time zone: America/Puerto_Rico,
  subject to approval.
- Security-event timestamps: UTC.

### Required verification

- Validate the approved time-zone configuration at startup.
- Convert the injected UTC clock to the approved application
  time zone.
- Verify eligibility immediately before, at, and after Event start.
- Verify behavior when the host time zone differs from
  the application time zone.
- Verify the approved DST policy.
- Verify the deployed cloud environment in Lesson 10.

Policy owner: Institutional application owner.

Status: BLOCKED—POLICY UNDECIDED.

The local development time zone and fixed-clock tests
do not establish an approved institutional deployment policy.

## Data Exposure and Retention Inventory

| Data | Purpose | Authorized Audience | Exposure Surfaces |
| --- | --- | --- | --- |
| DisplayName and Email | Account and participant identity | Account holder, authorized Organizer, Administrator | Browser, SQL, screenshots, backups |
| Identity roles | Authorization | Authorized Administrators | SQL, restricted security logs |
| OrganizerId | Event ownership | Authorized application components | SQL, management views, restricted logs |
| Registration records | Event participation and capacity | Participant and authorized Organizer | SQL, browser, backups |
| Role management actions | Privilege management | Administrators and security reviewers | Restricted security logs |
| Backups and diagnostics | Recovery and verification | Authorized operators | Protected storage |

### Data Protection Policy

- Display only information required by each workflow.
- Do not log participant names or email addresses.
- Do not log passwords, authentication cookies or tokens.
- Do not log database credentials.
- Use fictional accounts for testing.
- Redact sensitive information from screenshots.
- Restrict access to security logs.
- Data retention period: Pending institutional approval.
- Responsible owner: Institutional data/privacy owner.

Status: BLOCKED—POLICY UNDECIDED.

## Security Event Logging

Required structured fields:

- OccurredAtUtc
- ActorId
- Action
- TargetType
- TargetId
- Outcome
- TraceId

Security events:

- Organizer role granted.
- Organizer role removed.
- Administrator Event cancellation.
- Unauthorized foreign-roster access.
- Rejected login attempts.

Log retention, tamper resistance, export, alerts and
incident access require operator approval.

### Security Logging Verification

Environment: Local Development.

- Organizer role grant: Reviewed.
- Organizer role removal: Reviewed.
- Administrator cancellation: Reviewed.
- Foreign-roster denial: Reviewed.
- Rejected login: Reviewed.
- Structured security event fields: Reviewed.
- Sensitive data exclusion: Reviewed.

Pending:

- Controlled unexpected-error disclosure test.
- Complete negative-disclosure verification.
- Production log access and retention approval.

Status: PARTIAL.

## Operational Readiness Decision

| Control | Responsible Owner | Evidence | Outstanding Action |
| --- | --- | --- | --- |
| HTTP/account abuse | Application maintainer | Rate limiter and HTTP tests | Approve production limits |
| Application and SQL privileges | Deployment operator / DBA | Configuration inventory | Approve principal separation |
| Authentication sessions | Host security owner | Cookie and key-ring policy | Verify production persistence |
| Participant information | Data/privacy owner | Data exposure inventory | Approve access and retention |
| Database recovery | DBA / backup operator | Recovery tabletop | Approve RPO/RTO and verify restore |
| Incident response | Security/operations owner | Incident playbook | Approve escalation procedures |

### Operational Documents

- [Operations SOP](Operations-SOP.md)
- [Recovery and Incident Response](Recovery-and-Incident-Response.md)

### Readiness Status

Operational procedures documented.

Production deployment approval, institutional policies,
physical database recovery and cloud verification remain
pending.

Status: PARTIAL.

## Lesson 10 - Production Readiness Update

| Control | Status |
| --- | --- |
| Azure hosting | VERIFIED |
| OIDC authentication | VERIFIED |
| CI/CD pipeline | VERIFIED |
| Live functional workflows | VERIFIED |
| Data persistence | VERIFIED |
| Separate SQL runtime account | PARTIAL |
| Production time-zone policy | PENDING |
| Authentication key policy | PARTIAL |
| Logging and retention | PARTIAL |
| Formal performance testing | NOT EXECUTED |
| Isolated database restore | NOT EXECUTED |
| Administrator bootstrap approval | PENDING |