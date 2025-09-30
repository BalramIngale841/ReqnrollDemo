### Reqnroll C# BDD Test Automation Framework (NUnit) Documentation

# 1\. Introduction

Automation testing is a critical component of modern software development. **Reqnroll** is a robust framework designed for automating end-to-end testing of web applications using C# with **BDD (Behavior-Driven Development)** approach and **NUnit** as the test runner.

This project demonstrates two real-world scenarios: 1. E-commerce web application automation. 2. Web-based Excel file processing automation.

Due to the scarcity of content on Reqnroll automation, this project serves as a valuable reference for developers and testers.

# 2\. Importance of Reqnroll

- Enables **rapid creation of automated tests** with minimal setup.
- Supports **BDD approach**, making tests readable and understandable by non-technical stakeholders.
- Integrates seamlessly with **NUnit** for structured test execution and reporting.
- Provides **reusable components** and scalable automation framework.
- Facilitates **maintainable test scripts** for regression testing.

# 3\. Advantages of This Framework

| Advantage | Description |
| --- | --- |
| **Readability** | BDD approach allows test cases to be written in human-readable format. |
| **Scalability** | Can easily scale to handle multiple web applications and complex scenarios. |
| **Integration** | Works with NUnit and can be integrated with CI/CD pipelines. |
| **Reusability** | Common methods and utilities can be reused across different test projects. |
| **Maintainability** | Easy to update test scripts with minimal changes to framework structure. |

# 4\. Prerequisites

Before running the automation framework, ensure the following:

- **Software & Tools**:
  - Visual Studio 2022 or later
  - .NET 8 SDK
  - NUnit Test Adapter
  - Selenium WebDriver for browser automation
  - Excel libraries (e.g., EPPlus) for file handling
  - Reqnroll NuGet packages
- **Knowledge Requirements**:
  - Basic C# programming
  - Understanding of BDD and Gherkin syntax
  - Knowledge of Selenium WebDriver
  - Familiarity with Excel file operations

# 5\. Test Scenarios

## Project 1 - E-commerce Web Application

| Scenario | Steps | Expected Result |
| --- | --- | --- |
| **Login and Place Order** | 1\. Navigate to login page<br><br>2\. Login<br><br>with valid credentials<br><br>3\. Add specific product to cart<br><br>4\. Proceed to checkout<br><br>5\. Enter customer details<br><br>6\. Complete order | User should be able to successfully place an order and see order confirmation |
| **Product Sorting** | 1\. Sort by Name (A to Z)<br><br>2\. Sort by Name (Z to A)<br><br>3\. Sort by Price (low to high)<br><br>4\. Sort by Price (high to low) | Products should appear in correct sorted order for each criterion |

##

## Project 2 - Excel File Automation

| Scenario | Steps | Expected Result |
| --- | --- | --- |
| **Modify Excel File** | 1\. Navigate to webpage<br><br>2\. Download Excel file<br><br>3\. Update price of "Banana"<br><br>4\. Upload modified file<br><br>5\. Verify updated price on webpage<br><br>6\. Delete downloaded file | Price of "Banana" should be updated on the webpage, and the file should be deleted after verification |

# 6\. Challenges Faced

| Challenge | Solution / Approach |
| --- | --- |
| Lack of reference content for Reqnroll | Built framework from scratch with custom reusable utilities and proper documentation |

# 7\. Conclusion

This Reqnroll-based C# BDD automation framework demonstrates end-to-end testing for real-world web applications and file automation. The framework provides maintainable, reusable, and scalable automation solutions. By combining BDD with NUnit, it ensures readability for all stakeholders and enhances efficiency in testing processes.
