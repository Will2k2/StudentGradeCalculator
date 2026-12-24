# Testing

This document contains the test cases used to verify input validation and calculation results.

Test Cases

| ID | Test | Expected Result | Status |
|---|---|---|---|
| TC-001 | Enter valid student information and marks | Correct total, average, and grade | Passed |
| TC-002 | Enter letters, zero, or negative student ID | Invalid ID is rejected | Passed |
| TC-003 | Enter an empty name or spaces only | User is asked to enter a valid name | Passed |
| TC-004 | Enter letters, negative marks, or marks above 100 | Invalid marks are rejected | Passed |
| TC-005 | Check grade boundaries | Correct grade is displayed | Passed |

Test Environment

- OS: Windows
- IDE: Visual Studio 2022
- Language: C#
- Framework: .NET 9

Test Summary

- Total test cases: 5
- Passed: 5
- Failed: 0

All test cases passed successfully.