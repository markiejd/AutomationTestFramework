---
layout: default
title: Phase 1 - Foundation
phase: 1
---

# Phase 1: Foundation 🏗️

**Duration:** 2-3 days | **Effort:** 20-30 hours/week

Master the fundamentals of ATF and prepare for advanced testing capabilities.

---

## 🎯 Learning Objectives

After completing Phase 1, you will be able to:

✅ Understand ATF architecture and when to use it  
✅ Set up and configure ATF for local development  
✅ Write test scenarios using Gherkin syntax (BDD)  
✅ Understand the Reqnroll framework  
✅ Execute your first test scenario  
✅ Navigate the solution structure confidently  

---

## 📚 Modules in This Phase

### **Module 1.1: Framework Overview**
*4-5 hours*

**What You'll Learn:**
- Architecture overview (layered design)
- Key projects and their purposes
- Comparison with other frameworks
- Real-world use cases
- When to choose ATF

**Topics:**
- Framework history and evolution
- Multi-layer testing capabilities
- BDD principles and benefits
- Enterprise use cases
- Project structure walkthrough

**Materials:**
- 📹 Video: "ATF Overview & Architecture" (15 min)
- 📊 Architecture diagram
- 📄 Comparison chart: ATF vs Cypress vs NUnit vs Others

**Hands-On:**
- Tour the solution in Visual Studio
- Identify key projects
- Run your first build

**Assessment:**
- 5 short-answer questions
- Architecture identification exercise

---

### **Module 1.2: Environment Setup & Installation**
*6-8 hours*

**What You'll Learn:**
- Prerequisites verification
- .NET SDK installation
- Repository cloning and setup
- Dependency management
- Configuration and environment variables

**Topics:**
- System requirements verification
- .NET 9 SDK installation steps
- Git configuration
- NuGet package restoration
- Building the solution
- Environment variable setup
- SQL Server connection configuration

**Materials:**
- 📹 Video: "Environment Setup Walkthrough" (20 min)
- 📋 Step-by-step installation checklist
- 🔧 Troubleshooting guide
- 📌 Environment variables reference

**Hands-On Labs:**
- Lab 1: Install and verify .NET SDK
- Lab 2: Clone and restore repository
- Lab 3: Build the solution successfully
- Lab 4: Configure environment variables
- Lab 5: Verify setup with smoke tests

**Assessment:**
- Setup completion verification
- Successful test build validation

---

### **Module 1.3: BDD & Reqnroll Fundamentals**
*8-10 hours*

**What You'll Learn:**
- BDD philosophy and benefits
- Gherkin syntax (Given/When/Then)
- Feature file structure
- Step definitions and mapping
- Reqnroll framework architecture
- Test execution flow

**Topics:**
- Behavior-Driven Development principles
- Stakeholder collaboration in testing
- Gherkin language (Feature, Scenario, Steps)
- Given/When/Then pattern
- Step definitions in C#
- Reqnroll vs SpecFlow differences
- Hooks (Before/After scenarios)
- Test execution and reporting

**Materials:**
- 📹 Video: "BDD & Gherkin Introduction" (15 min)
- 📋 Gherkin syntax quick reference
- 📚 Feature file examples from ATF
- 🎓 Reqnroll documentation links
- 📖 BDD best practices guide

**Hands-On Labs:**
- Lab 1: Write your first Gherkin scenario
- Lab 2: Create a simple feature file
- Lab 3: Implement step definitions
- Lab 4: Map scenarios to steps
- Lab 5: Execute test scenarios
- Lab 6: Implement Before/After hooks

**Assessment:**
- Write a 5-step test scenario
- Create corresponding step definitions
- Execute and verify test

---

## 📊 Phase 1 Structure

```
Phase 1: Foundation (2-3 days)
├── Module 1.1: Framework Overview (4-5 hrs)
│   ├── Videos: 15 min
│   ├── Reading: 1 hour
│   └── Hands-On: 2.5-3 hours
│
├── Module 1.2: Environment Setup (6-8 hrs)
│   ├── Videos: 20 min
│   ├── Setup: 4-5 hours
│   └── Troubleshooting: 1-2 hours
│
├── Module 1.3: BDD Fundamentals (8-10 hrs)
│   ├── Videos: 15 min
│   ├── Reading: 2 hours
│   ├── Labs: 5-7 hours
│   └── Practice: 1 hour
│
├── Assessment & Review (2-3 hrs)
│   ├── Quiz: 30 min
│   ├── Lab Completion Check: 1 hour
│   └── Review & Q&A: 1-1.5 hours
│
└── Total: ~20-30 hours
```

---

## 🧪 Hands-On Labs

### **Lab 1: Framework Tour**
*Duration: 1 hour*

**Objective:** Understand solution structure and key projects

**Tasks:**
1. Open TestAutomationSpecFlow.sln in Visual Studio
2. Explore Core project (key utilities)
3. Navigate AppSpecFlow project (test scenarios)
4. Identify AppTargets project (application definitions)
5. Examine AppXAPI project (API definitions)
6. Build solution successfully

**Expected Outcome:** Confident navigation of solution structure

---

### **Lab 2: Gherkin Scenario Writing**
*Duration: 1.5 hours*

**Objective:** Write a realistic test scenario in Gherkin

**Scenario:** Test user login functionality

```gherkin
Feature: User Authentication
  As a user
  I want to log in to the application
  So that I can access my account

  Scenario: Successful login with valid credentials
    Given I am on the login page
    When I enter username "user@example.com"
    And I enter password "SecurePassword123"
    And I click the login button
    Then I should see the dashboard
    And the welcome message should display "Welcome, User"
```

**Tasks:**
1. Create a feature file in Features/ directory
2. Write 3-5 scenarios for login workflow
3. Identify all step definitions needed
4. Review and refine scenarios

**Expected Outcome:** Polished feature file ready for step definition implementation

---

### **Lab 3: Step Definition Implementation**
*Duration: 1.5-2 hours*

**Objective:** Implement step definitions for lab scenarios

**Tasks:**
1. Create step definition class in AppSteps/
2. Implement Given steps for setup
3. Implement When steps for user actions
4. Implement Then steps for verification
5. Use appropriate assertions
6. Run tests and verify execution

**Example Implementation:**
```csharp
[Binding]
public class LoginSteps
{
    private readonly WebDriver _driver;

    [Given("I am on the login page")]
    public void GivenImOnLoginPage()
    {
        _driver.Navigate().GoToUrl("https://app.example.com/login");
    }

    [When("I enter username \"([^\"]*)\"")]
    public void WhenIEnterUsername(string username)
    {
        var emailField = _driver.FindElement(By.Id("email"));
        emailField.SendKeys(username);
    }

    [Then("I should see the dashboard")]
    public void ThenIShouldSeeDashboard()
    {
        Assert.That(_driver.FindElement(By.Id("dashboard")).Displayed);
    }
}
```

**Expected Outcome:** Working test scenarios that execute successfully

---

### **Lab 4: Configuration Setup**
*Duration: 1 hour*

**Objective:** Configure ATF for your local environment

**Tasks:**
1. Set environment variables (SQL Server, URLs, etc.)
2. Review pastea.json configuration file
3. Create environment-specific configs (Dev, Test)
4. Test configuration loading
5. Verify accessibility of configuration values

**Expected Outcome:** ATF configured for local testing

---

## 📋 Phase 1 Checklist

Before moving to Phase 2, ensure:

- [ ] .NET 9 SDK installed and verified
- [ ] Repository cloned and built successfully
- [ ] All environment variables configured
- [ ] Can run smoke tests successfully
- [ ] Understand ATF architecture
- [ ] Know BDD principles and Gherkin syntax
- [ ] Completed all 4 hands-on labs
- [ ] Written and executed test scenarios
- [ ] Passed Phase 1 assessment (≥70%)

---

## 🎓 Key Concepts to Remember

| Concept | Definition | Example |
|---------|-----------|---------|
| **Feature File** | File containing test scenarios in Gherkin | login.feature |
| **Scenario** | A specific test case with Given/When/Then | "Successful login with valid credentials" |
| **Given** | Preconditions or setup | "Given I am on the login page" |
| **When** | User actions or interactions | "When I click the login button" |
| **Then** | Expected outcomes or assertions | "Then I should see the dashboard" |
| **Step Definition** | C# method that implements a Gherkin step | `[Given("I am on the login page")]` |
| **Binding** | Attribute that connects step text to C# code | `[Binding]` class attribute |

---

## 📚 Additional Resources

- [Gherkin Language Reference](https://cucumber.io/docs/gherkin/reference/)
- [SpecFlow/Reqnroll Documentation](https://docs.specflow.org/)
- [BDD Best Practices](https://cucumber.io/docs/bdd/)
- [.NET Testing Fundamentals](https://learn.microsoft.com/en-us/dotnet/core/testing/)

---

## ❓ Common Questions

**Q: Do I need to know C# before starting?**  
A: Basic knowledge is helpful, but not required. We'll guide you through syntax as we go.

**Q: Can I use Notepad instead of Visual Studio?**  
A: Technically yes, but Visual Studio/VS Code is highly recommended for IntelliSense and debugging.

**Q: What if I can't install SQL Server locally?**  
A: You can skip database-related labs for now and return to them later.

**Q: How much time should I spend on each module?**  
A: Follow the recommended hours, but go at your own pace. Quality > speed.

---

## 🚀 Next Steps

After completing Phase 1:

1. **Review:** Take time to consolidate your learning
2. **Practice:** Write additional test scenarios for extra practice
3. **Connect:** Join the training community forum
4. **Advance:** Move to [Phase 2: Core Testing]({{ site.baseurl }}/courses/phase-2-core-testing)

---

**Last Updated:** December 2, 2026 | **Status:** Ready to Learn  
[← Back to Courses]({{ site.baseurl }}/courses) | [Next Phase →]({{ site.baseurl }}/courses/phase-2-core-testing)
