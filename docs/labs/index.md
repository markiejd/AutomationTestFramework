---
layout: default
title: Hands-On Labs
---

# 🧪 Hands-On Labs

Learn by doing! Each lab is designed to reinforce concepts and build practical skills.

---

## 📚 Lab Categories

### **Foundation Labs** (Phase 1)
Get ATF up and running.

| Lab | Duration | Difficulty | Topic |
|-----|----------|-----------|-------|
| [Lab 1.1: Framework Tour](#lab-11-framework-tour) | 1 hr | Beginner | Solution Navigation |
| [Lab 1.2: Gherkin Writing](#lab-12-gherkin-scenario-writing) | 1.5 hrs | Beginner | Feature Files |
| [Lab 1.3: Step Definitions](#lab-13-step-definition-implementation) | 2 hrs | Beginner | Step Mapping |
| [Lab 1.4: Configuration](#lab-14-configuration-setup) | 1 hr | Beginner | Environment Config |

---

### **Core Testing Labs** (Phase 2)
Build real test scenarios.

| Lab | Duration | Difficulty | Topic |
|-----|----------|-----------|-------|
| [Lab 2.1: Web UI Basics](#lab-21-web-ui-basics) | 1.5 hrs | Beginner | Selenium Fundamentals |
| [Lab 2.2: Element Locators](#lab-22-element-locators) | 2 hrs | Beginner | XPath & CSS Selectors |
| [Lab 2.3: Form Filling](#lab-23-form-filling-automation) | 1.5 hrs | Beginner | User Interactions |
| [Lab 2.4: REST API Testing](#lab-24-rest-api-testing) | 2 hrs | Intermediate | API Validation |
| [Lab 2.5: GraphQL Queries](#lab-25-graphql-queries) | 2 hrs | Intermediate | GraphQL Testing |
| [Lab 2.6: Database Testing](#lab-26-database-testing) | 2 hrs | Intermediate | SQL Validation |
| [Lab 2.7: Wait Strategies](#lab-27-wait-strategies) | 1.5 hrs | Intermediate | Synchronization |

---

### **Advanced Labs** (Phase 3)
Master enterprise features.

| Lab | Duration | Difficulty | Topic |
|-----|----------|-----------|-------|
| [Lab 3.1: Azure Integration](#lab-31-azure-integration) | 2 hrs | Advanced | ADF & Storage |
| [Lab 3.2: Accessibility Testing](#lab-32-accessibility-testing) | 1.5 hrs | Intermediate | WCAG Compliance |
| [Lab 3.3: Image Comparison](#lab-33-image-comparison) | 1 hr | Intermediate | Visual Regression |
| [Lab 3.4: Report Generation](#lab-34-report-generation) | 1.5 hrs | Intermediate | HTML Reports |
| [Lab 3.5: Load Testing](#lab-35-load-testing) | 2 hrs | Advanced | Performance Testing |

---

### **Best Practices Labs** (Phase 4)
Professional standards and patterns.

| Lab | Duration | Difficulty | Topic |
|-----|----------|-----------|-------|
| [Lab 4.1: Page Object Model](#lab-41-page-object-model) | 2 hrs | Intermediate | POM Implementation |
| [Lab 4.2: Test Data Management](#lab-42-test-data-management) | 1.5 hrs | Intermediate | Setup/Teardown |
| [Lab 4.3: Debugging Failures](#lab-43-debugging-failures) | 1.5 hrs | Intermediate | Troubleshooting |
| [Lab 4.4: CI/CD Pipeline](#lab-44-cicd-integration) | 2 hrs | Advanced | Pipeline Setup |

---

### **Extension Labs** (Phase 5)
Build custom utilities.

| Lab | Duration | Difficulty | Topic |
|-----|----------|-----------|-------|
| [Lab 5.1: Custom Utility](#lab-51-custom-utility-development) | 2 hrs | Advanced | Utility Architecture |
| [Lab 5.2: Reusable Steps](#lab-52-reusable-step-definitions) | 1.5 hrs | Intermediate | Step Libraries |
| [Lab 5.3: Custom Hooks](#lab-53-custom-hooks) | 1 hr | Intermediate | Hook Implementation |

---

### **Real-World Labs** (Phase 6)
Complete test scenarios.

| Lab | Duration | Difficulty | Topic |
|-----|----------|-----------|-------|
| [Lab 6.1: E-Commerce Suite](#lab-61-ecommerce-test-suite) | 4 hrs | Intermediate | Full Application |
| [Lab 6.2: Enterprise Workflow](#lab-62-enterprise-workflow) | 3 hrs | Advanced | Complex Scenarios |
| [Lab 6.3: Microservices](#lab-63-microservices-testing) | 3 hrs | Advanced | API Integration |

---

### **Capstone Project**
*Duration: 8-12 hours | Difficulty: Advanced*

Design and implement a comprehensive test suite for a real or mock application.

[View Capstone Details →]({{ site.baseurl }}/labs/capstone-project)

---

## 🔍 Detailed Lab Descriptions

### **Lab 1.1: Framework Tour**
*Duration: 1 hour | Beginner*

**Objective:** Understand solution structure

**What You'll Do:**
- Open solution in Visual Studio
- Navigate each project
- Identify key files and folders
- Build solution successfully

**Skills Gained:**
- Project navigation
- Solution understanding
- Build process knowledge

**Starter File:** None (use repository code)

---

### **Lab 1.2: Gherkin Scenario Writing**
*Duration: 1.5 hours | Beginner*

**Objective:** Write realistic test scenarios

**What You'll Do:**
- Create a feature file (login.feature)
- Write 3-5 login scenarios
- Use proper Gherkin syntax
- Review and refine

**Skills Gained:**
- Gherkin syntax
- Scenario design
- Requirements translation

**Starter File:** [Lab_1.2_starter.feature]({{ site.baseurl }}/labs/starters/Lab_1.2_starter.feature)

**Solution:** [Lab_1.2_solution.feature]({{ site.baseurl }}/labs/solutions/Lab_1.2_solution.feature)

---

### **Lab 1.3: Step Definition Implementation**
*Duration: 2 hours | Beginner*

**Objective:** Implement step definitions

**What You'll Do:**
- Create step definition class
- Implement Given steps
- Implement When steps
- Implement Then steps
- Run tests

**Skills Gained:**
- C# to Gherkin mapping
- Step implementation patterns
- Test execution

**Starter Project:** [Lab_1.3_starter.zip]({{ site.baseurl }}/labs/starters/Lab_1.3_starter.zip)

**Solution Project:** [Lab_1.3_solution.zip]({{ site.baseurl }}/labs/solutions/Lab_1.3_solution.zip)

---

### **Lab 1.4: Configuration Setup**
*Duration: 1 hour | Beginner*

**Objective:** Configure ATF for local environment

**What You'll Do:**
- Set environment variables
- Create configuration file
- Load configuration in tests
- Verify setup

**Skills Gained:**
- Configuration management
- Environment variables
- Settings loading

**Starter File:** [pastea_template.json]({{ site.baseurl }}/labs/starters/pastea_template.json)

**Guide:** [Configuration Setup Guide]({{ site.baseurl }}/labs/guides/configuration-setup.md)

---

### **Lab 2.1: Web UI Basics**
*Duration: 1.5 hours | Beginner*

**Objective:** Get Selenium working

**What You'll Do:**
- Initialize WebDriver
- Navigate to URL
- Interact with elements
- Take screenshots

**Skills Gained:**
- WebDriver basics
- Browser navigation
- Basic interactions

**Topics:**
- WebDriver initialization
- Browser launch
- URL navigation
- Element interaction
- Screenshot capture

**Starter Project:** [Lab_2.1_starter.zip]({{ site.baseurl }}/labs/starters/Lab_2.1_starter.zip)

---

### **Lab 2.2: Element Locators**
*Duration: 2 hours | Beginner*

**Objective:** Master element identification

**What You'll Do:**
- Use XPath for element location
- Use CSS selectors
- Handle dynamic elements
- Create robust locators
- Find elements reliably

**Skills Gained:**
- XPath expertise
- CSS selector knowledge
- Locator strategy
- Robust element finding

**Topics:**
- XPath basics and advanced
- CSS selector patterns
- Element identification
- Handling dynamic IDs
- Best practices

**Starter Project:** [Lab_2.2_starter.zip]({{ site.baseurl }}/labs/starters/Lab_2.2_starter.zip)

**XPath Cheat Sheet:** [XPath_Reference.md]({{ site.baseurl }}/resources/xpath-reference.md)

**CSS Selector Cheat Sheet:** [CSS_Reference.md]({{ site.baseurl }}/resources/css-reference.md)

---

### **Lab 2.3: Form Filling Automation**
*Duration: 1.5 hours | Beginner*

**Objective:** Automate form interactions

**What You'll Do:**
- Locate form elements
- Fill text inputs
- Select dropdowns
- Handle checkboxes/radio buttons
- Submit forms

**Skills Gained:**
- Form automation
- Input handling
- Dropdown selection
- Checkbox/radio management

**Topics:**
- Text input filling
- Dropdown selection
- Checkbox interaction
- Radio button selection
- Form submission
- Validation

**Starter Project:** [Lab_2.3_starter.zip]({{ site.baseurl }}/labs/starters/Lab_2.3_starter.zip)

**Demo Application:** http://atf-training-demo.example.com/forms

---

### **Lab 2.4: REST API Testing**
*Duration: 2 hours | Intermediate*

**Objective:** Test REST endpoints

**What You'll Do:**
- Create HTTP requests
- Handle authentication
- Validate responses
- Parse JSON
- Verify status codes

**Skills Gained:**
- HTTP fundamentals
- Request building
- Response validation
- JSON parsing
- Error handling

**Topics:**
- HTTP methods (GET, POST, PUT, DELETE)
- Request headers
- Request bodies
- Authentication (Bearer tokens)
- Response validation
- JSON parsing
- Error scenarios

**Starter Project:** [Lab_2.4_starter.zip]({{ site.baseurl }}/labs/starters/Lab_2.4_starter.zip)

**API Documentation:** [API_Reference.md]({{ site.baseurl }}/resources/api-reference.md)

**Mock API:** http://atf-mock-api.example.com (runs locally)

---

### **Lab 2.5: GraphQL Queries**
*Duration: 2 hours | Intermediate*

**Objective:** Test GraphQL endpoints

**What You'll Do:**
- Write GraphQL queries
- Handle mutations
- Validate responses
- Parse results
- Handle errors

**Skills Gained:**
- GraphQL syntax
- Query building
- Mutation handling
- Result parsing

**Topics:**
- GraphQL vs REST
- Query syntax
- Mutation syntax
- Variables and fragments
- Error handling
- Response validation

**Starter Project:** [Lab_2.5_starter.zip]({{ site.baseurl }}/labs/starters/Lab_2.5_starter.zip)

**GraphQL Playground:** http://atf-graphql.example.com (interactive)

---

### **Lab 2.6: Database Testing**
*Duration: 2 hours | Intermediate*

**Objective:** Validate data with SQL

**What You'll Do:**
- Connect to SQL Server
- Execute queries
- Validate results
- Compare expected vs actual
- Handle transactions

**Skills Gained:**
- Database connectivity
- SQL query execution
- Result validation
- Data verification

**Topics:**
- SQL Server connection
- Query execution
- Result validation
- Transaction handling
- Stored procedures
- Cleanup strategies

**Starter Project:** [Lab_2.6_starter.zip]({{ site.baseurl }}/labs/starters/Lab_2.6_starter.zip)

**Database Setup:** [Database_Setup.md]({{ site.baseurl }}/labs/guides/database-setup.md)

**Sample Queries:** [Sample_Queries.sql]({{ site.baseurl }}/resources/sample-queries.sql)

---

### **Lab 2.7: Wait Strategies**
*Duration: 1.5 hours | Intermediate*

**Objective:** Handle timing and synchronization

**What You'll Do:**
- Implement explicit waits
- Handle dynamic content
- Wait for elements
- Handle timeouts
- Best practices

**Skills Gained:**
- Wait strategy selection
- Synchronization techniques
- Flaky test elimination

**Topics:**
- Implicit waits (avoid)
- Explicit waits (preferred)
- Expected conditions
- Custom waits
- Timeout handling
- Best practices

**Starter Project:** [Lab_2.7_starter.zip]({{ site.baseurl }}/labs/starters/Lab_2.7_starter.zip)

---

## 📥 Getting Lab Materials

### **Download All Labs**
[All Labs Bundle (ZIP)]({{ site.baseurl }}/labs/all-labs-bundle.zip) - 150 MB

### **Individual Lab Downloads**
Each lab page has starter and solution files.

### **Online Access**
Access starter code directly in GitHub:
```
https://github.com/markiejd/AutomationTestFramework/tree/main/Training/Labs
```

---

## 📋 Lab Submission & Evaluation

### **How to Submit**
1. Complete all tasks in the lab
2. Test your solution thoroughly
3. Document any challenges or observations
4. Submit via [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)

### **Evaluation Criteria**
- ✅ All requirements met
- ✅ Code quality and readability
- ✅ Test execution passes
- ✅ Best practices followed
- ✅ Documentation complete

### **Feedback Timeline**
Expect feedback within 2-3 business days.

---

## 🏆 Lab Completion Status

Track your progress:

- [ ] Lab 1.1: Framework Tour
- [ ] Lab 1.2: Gherkin Writing
- [ ] Lab 1.3: Step Definitions
- [ ] Lab 1.4: Configuration
- [ ] Lab 2.1: Web UI Basics
- [ ] Lab 2.2: Element Locators
- [ ] Lab 2.3: Form Filling
- [ ] Lab 2.4: REST API
- [ ] Lab 2.5: GraphQL
- [ ] Lab 2.6: Database
- [ ] Lab 2.7: Wait Strategies
- [ ] ... (continue for all labs)

---

## 📞 Lab Support

**Stuck on a lab?**
1. Check the lab guide (included with starter files)
2. Review the solution project
3. Post in [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)
4. Email support: training@example.com

---

## 🚀 Next Steps

After completing labs for each phase:
1. Review the solution if you got stuck
2. Try variations and edge cases
3. Move to the next phase
4. Apply concepts to your own projects

---

**Last Updated:** December 2, 2026 | **Status:** Labs Available  
[← Courses]({{ site.baseurl }}/courses) | [Resources →]({{ site.baseurl }}/resources)
