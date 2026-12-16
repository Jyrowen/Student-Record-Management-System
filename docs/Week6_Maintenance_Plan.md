# Week 6 Maintenance and Patching Plan

## 1. Release History
- December 16, 2026 — v1.1.0: Secure authentication, settings, CSV reporting, versioning, logging and ClickOnce deployment.
- December 16, 2026 — v1.1.1: Visible version in the window title and verified automatic update.

## 2. How Users Get Updates
The application uses framework-dependent ClickOnce deployment in Release configuration. Updates are checked before startup using the configured local update folder. The update from 1.1.0 to 1.1.1 was verified.

## 3. Reporting a Problem
Users may report issues through GitHub Issues, including the application version, reproduction steps, expected result and actual result. Passwords and private student information must not be included.

## 4. Priority
Security vulnerabilities and data loss are urgent and should be investigated within 24 hours. Major functional problems should be investigated within three days. Minor improvements may be scheduled for the next release.

## 5. Patch Procedure
Reproduce the problem, identify the cause, make the smallest necessary change, perform regression tests, increment the version, preserve backups, publish and monitor the release.

## 6. Rollback
Preserve the current database and user settings. Recover the previous verified deployment archive if necessary, or publish the previous working code under a newer ClickOnce version. Restore database backups only when required and after protecting current records.

## 7. Monitoring
The application log is stored under AppData\Roaming\StudentRecordManagementSystem\application.log. It records time, severity, version and message. The maintainer reviews failed saves and failed logins. Passwords are never logged.

## 8. Known Risks
- Separate-account or second-computer installation remains unverified.
- ClickOnce manifests are unsigned.
- The update source is local to the development laptop.
- The machine-wide .NET runtime security update remains pending.
- LocalDB is intended for local academic use.

The project maintainer is responsible for reviewing these risks and coordinating authorized corrective actions.
