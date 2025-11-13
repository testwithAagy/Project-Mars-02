Project Mars Competition 

A .NET-based test automation framework for Project Mars Competition, using Reqnroll (Cucumber for .NET 8), Selenium WebDriver, and NUnit. This framework is designed to automate web application testing with clean, maintainable code structure.

##Overview

This framework provides automated functional testing for Project Mars web application with the following features:
•	Reqnroll: Implements Gherkin syntax for readable BDD-style tests
•	Selenium WebDriver: Handles browser interactions, navigation, and element manipulation
•	NUnit: Executes and manages tests, assertions, and test fixtures
•	ExtentReports: Generates HTML test reports with scenario status and logs
•	Page Object Model (POM): Encapsulates page elements and actions to separate test logic
•	JSON Data Handling: Uses Newtonsoft.Json to load structured test data for positive, negative, and edge cases

## Prerequisites

- **.NET SDK**: Version 8.0 or higher (install from [dotnet.microsoft.com] (https://dotnet.microsoft.com))
- **IDE**: Visual Studio Code or Visual Studio (recommended)
- **Chrome Browser**: Required for Selenium WebDriver (ChromeDriver version must match your browser version via
  WebDriverManager)


##Overview of My Implementation

This framework automates login, profile management, Education, and Certification features of Project Mars.
Key points:
•	Feature-driven testing: Multiple .feature files cover Education and Certification scenarios, including add, update, delete, duplicate, and invalid input cases.
•	Step Definitions: Implemented in StepDefinitions/ (EducationSteps.cs, CertificationSteps.cs) to map Gherkin steps to actions using POM.
•	Page Object Model (POM): EducationPage.cs and CertificationPage.cs encapsulate UI actions (Add, Update, Delete) and element locators.
•	Hooks: Handle scenario setup and teardown, capture screenshots on failure and data clean up.
•	JSON-driven test data:
o	Positive, negative, destructive, and edge cases stored in educationdata.json and certificationdata.json.
o	Data loaded dynamically via JsonDataReader.cs using Newtonsoft.Json.
•	ScenarioContext Tracking: Records added items per scenario to ensure proper cleanup after each test run.
•	Reporting: ExtentReports generates detailed HTML reports, including pass/fail status and logs for each step.

##Key Features Implemented

Education Module Automation
•	Navigate to Education tab and verify existing records.
•	Add, update, and delete education records with valid, invalid and destructive inputs for positive and negative scenarios.
•	ScenarioContext ensures only test-added records are cleaned up after each scenario.

Certification Module Automation
•	Navigate to Certification tab and verify existing records.
•	Add, update, and delete certification records with valid, invalid and destructive inputs for positive and negative scenarios.
•	Duplicate checks and scenario-specific cleanup implemented.

Login and Profile Automation
•	Login implemented via LoginHelper.cs using static test user credentials.
•	Waits and explicit element checks ensure stable login automation.
•	SignOut implemented for cleanup after scenarios.

Test Flow
•	Each scenario begins with Given I am on the Education/Certification tab.
•	Actions performed using Page Objects via step definitions.
•	Assertions verify UI elements, validation messages, success/error messages.
•	Screenshots captured on failure via Hooks for reporting.
•	NUnit test runner (Tests/CucumberRunner.cs) discovers and executes all feature files with Reqnroll.
•	Parallel execution supported.

JSON Data Handling
•	TestData/educationdata.json and TestData/certificationdata.json store structured test cases.
•	Loaded dynamically using JsonDataReader.cs and Newtonsoft.Json.
•	Supports positive, negative, destructive, edge cases, duplicates, and case-sensitivity tests.
•	ScenarioContext tracks added records to delete only scenario-specific data after execution.

Running the Tests
1.	Restore dependencies:
dotnet restore
2.	Build the solution:
dotnet build
3.	Execute tests:
dotnet test
4.	Open Reports/TestReport.html to view detailed execution results.

##Notes
•	WebDriver: Managed via BrowserManager.cs, default Chrome browser.
•	Hooks: Initialize driver, clean up scenario-specific data, and capture screenshots on failure.
•	Page Objects: Encapsulate element locators and actions, ensuring maintainable test code.
•	Scenario Independence: Tests do not rely on previous test data; all records are created, validated, and cleaned up per scenario.


##Known Bugs / Bugs identified during testing
The following issues were identified during testing of the Education and Certification features:

1. Certification – Duplicate (lowercase) accepted
•	Test Case: AddDuplicateCertificationRecordWithDifferentCaseShouldShowErrorMessage("LowerCaseCertification")
•	Actual Behavior: Duplicate certificate "aws solutions architect" is accepted.
•	Expected Behavior: System should prevent duplicate entries regardless of case.


2. Certification – Duplicate (uppercase) accepted
•	Test Case: AddDuplicateCertificationRecordWithDifferentCaseShouldShowErrorMessage("UpperCaseCertification")
•	Actual Behavior: Duplicate certificate "AWS SOLUTIONS ARCHITECT" is accepted.
•	Expected Behavior: System should prevent duplicate entries regardless of case.

 
3. Certification – Max length exceeded accepted
•	Test Case: AddInvalidCertificationRecords("MaxLengthFields")
•	Actual Behavior: Certificate name >100 chars accepted.
•	Expected Behavior: Reject and show: "Certificate/Certified From cannot exceed 100 chars".

4. Certification – Numeric certificate name accepted
•	Test Case: AddInvalidCertificationRecords("NumericCertificate")
•	Actual Behavior: Numeric certificate "12345" accepted.
•	Expected Behavior: Reject and show: "please enter a valid certificate name ".

5. Certification – Numeric CertifiedFrom accepted
•	Test Case: AddInvalidCertificationRecords("NumericCertifiedFrom")
•	Actual Behavior: Input with numbers accepted.
•	Expected Behavior: Reject and show: " please enter a valid certificate from".

6. Certification – Special characters in certificate name accepted
•	Test Case: AddInvalidCertificationRecords("SpecialCharCertificate")
•	Actual Behavior: Input !@#$%^ accepted.
•	Expected Behavior: Reject and show: " please enter a valid certificate name ".

7. Certification – Special characters in CertifiedFrom accepted
•	Test Case: AddInvalidCertificationRecords("SpecialCharCertifiedFrom")
•	Actual Behavior: Input accepted.
•	Expected Behavior: Reject and show: " please enter a valid certificate from ".

8. Education – Max length exceeded accepted
•	Test Case: AddInvalidEducationRecords("MaxLengthFields")
•	Actual Behavior: Input >500 characters accepted.
•	Expected Behavior: Reject and show: "University/Degree cannot exceed 500 characters".

9. Education – Numeric degree accepted
•	Test Case: AddInvalidEducationRecords("NumericDegree")
•	Actual Behavior: Degree name with numbers accepted.
•	Expected Behavior: Reject and show: "Please enter a valid Degree name ".

10. Education – Numeric university accepted
•	Test Case: AddInvalidEducationRecords("NumericUniversity")
•	Actual Behavior: University name with numbers accepted.
•	Expected Behavior: Reject and show: " Please enter a valid  University name ".

11. Education – Special characters in degree accepted
•	Test Case: AddInvalidEducationRecords("SpecialCharDegree")
•	Actual Behavior: Degree name with special characters accepted.
•	Expected Behavior: Reject and show: " Please enter a valid Degree name ".

12. Education – Special characters in university accepted
•	Test Case: AddInvalidEducationRecords("SpecialCharUniversity")
•	Actual Behavior: University name with special characters accepted.
•	Expected Behavior: Reject and show: " Please enter a valid University name ".

Destructive / Harmful Inputs

13. Certification – SQL-like input accepted
•	Test Case: AddDestructiveCertificationRecords("SQLCertifiedFrom")
•	Actual Behavior: SQL-like input (DROP TABLE Certification;--) is accepted. Message shown: "AWS Solutions Architect has been added to your certification".
•	Expected Behavior: System should reject SQL-like input and show: "Please enter a valid university name".

14. Certification – XSS input accepted
•	Test Case: AddDestructiveCertificationRecords("XSSCertificate")
•	Actual Behavior: Script input (<script>alert('XSS')</script>) is accepted. Message shown: "has been added to your certification".
•	Expected Behavior: System should reject XSS input and show: "Please enter a valid Degree name".

15. Education – SQL-like input accepted
•	Test Case: AddDestructiveEducationRecords("SQLUniversity")
•	Actual Behavior: Input DROP TABLE Education;-- causes invalid XPath error and is not validated.
•	Expected Behavior: Reject and show: "Please enter a valid university name".

16. Education – XSS input accepted
•	Test Case: AddDestructiveEducationRecords("XSSDegree")
•	Actual Behavior: XSS input accepted; message shown: "Education has been added".
•	Expected Behavior: Reject and show: "Please enter a valid Degree name".


