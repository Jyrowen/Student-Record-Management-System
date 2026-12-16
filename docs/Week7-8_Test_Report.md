# Week 7-8 Integration and Regression Test Report

Project: Student Record Management System
Developer: Bumatay, Jay-Roween B.
Date: December 16, 2026
Application Version: 1.1.1
Testing Method: Manual developer testing
Environment: Windows 11, .NET 10, SQL Server LocalDB
Test Data: Synthetic student records

## 1. Actual Test Results

| ID | Test | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| TC01 | Release build | Build succeeds | Build completed successfully | Pass |
| TC02 | Invalid login | Access denied | Incorrect password rejected | Pass |
| TC03 | Valid login | Main form opens | Login successful | Pass |
| TC04 | Read records | Existing records displayed | Four records displayed | Pass |
| TC05 | Invalid year level | Year level 5 rejected | Invalid input rejected | Pass |
| TC06 | Add student | New record saved | Temporary student added | Pass |
| TC07 | Update student | Changes saved | Year level changed to 3 | Pass |
| TC08 | Delete student | Temporary record removed | Original four records preserved | Pass |
| TC09 | CSV reporting | Correct records exported | Four records verified in Excel | Pass |
| TC10 | Settings persistence | Course restored after restart | BSIT automatically restored | Pass |
| TC11 | Login access protection | Main form remains inaccessible | Closing login prevented access | Pass |

## 2. Test Summary

- Total executed: 11
- Passed: 11
- Failed: 0
- Pass rate: 100%
- New defects reported during testing: None
- Original database records preserved: 4

The pass rate applies only to the executed developer test cases.

## 3. User Acceptance Testing Plan

Objective: Determine whether a representative user can complete common
student record management tasks successfully.

Participation must be voluntary. Use synthetic data and anonymous feedback.

| Scenario | User Goal | Acceptance Criterion |
|---|---|---|
| UAT01 | Access the system | User can sign in successfully |
| UAT02 | Register a student | User can save a valid student record |
| UAT03 | Maintain student information | User can locate and update a record |
| UAT04 | Correct an invalid entry | User understands validation feedback |
| UAT05 | Generate a report | User can export and open a CSV report |

## 4. UAT Findings and Limitations

Independent UAT was not conducted because no participant was available.
The scenarios above are prepared but remain unexecuted by an independent user.

Developer regression testing was completed separately. Its results are
not presented as independent user feedback.

No participant responses, satisfaction ratings or independent findings
are claimed.

## 5. Defect Tracking and Retesting

No new defects were reported during the executed developer tests.
No corrective code changes were required for these test cases.

Future UAT findings should record the scenario, anonymous feedback,
severity, corrective action and retest result.

## 6. Remaining Verification

- Independent UAT
- Independent pull request review
- Independent clean-start verification

These limitations remain open and are not represented as completed work.
