---
layout: default
title: Resources & References
---

# 📚 Resources & References

Comprehensive collection of guides, cheat sheets, and reference materials.

---

## 🔗 Quick Links by Category

### **ATF Framework**
- [ATF GitHub Repository](https://github.com/markiejd/AutomationTestFramework)
- [ATF README](https://github.com/markiejd/AutomationTestFramework/blob/main/README.md)
- [Architecture Overview]({{ site.baseurl }}/resources/architecture.md)
- [Configuration Reference]({{ site.baseurl }}/resources/configuration-reference.md)

### **BDD & Testing**
- [Gherkin Quick Reference]({{ site.baseurl }}/resources/gherkin-reference.md)
- [Reqnroll Documentation](https://docs.specflow.org/)
- [BDD Best Practices]({{ site.baseurl }}/resources/bdd-best-practices.md)
- [Testing Terminology]({{ site.baseurl }}/resources/testing-glossary.md)

### **Selenium WebDriver**
- [XPath Cheat Sheet]({{ site.baseurl }}/resources/xpath-reference.md)
- [CSS Selector Cheat Sheet]({{ site.baseurl }}/resources/css-reference.md)
- [Selenium Documentation](https://www.selenium.dev/documentation/)
- [Element Locator Strategy]({{ site.baseurl }}/resources/locator-strategies.md)

### **API Testing**
- [REST API Quick Guide]({{ site.baseurl }}/resources/rest-api-guide.md)
- [GraphQL Query Reference]({{ site.baseurl }}/resources/graphql-reference.md)
- [HTTP Status Codes]({{ site.baseurl }}/resources/http-status-codes.md)
- [JSON & XML Parsing]({{ site.baseurl }}/resources/json-xml-guide.md)

### **Database Testing**
- [SQL Server Quick Start]({{ site.baseurl }}/resources/sql-server-setup.md)
- [Common SQL Queries]({{ site.baseurl }}/resources/sample-queries.sql)
- [T-SQL Reference](https://learn.microsoft.com/en-us/t-sql/language-reference)
- [Data Validation Patterns]({{ site.baseurl }}/resources/data-validation.md)

### **Azure Integration**
- [Azure CLI Quick Reference]({{ site.baseurl }}/resources/azure-cli-reference.md)
- [Azure Data Factory Guide]({{ site.baseurl }}/resources/adf-guide.md)
- [Azure Storage Setup]({{ site.baseurl }}/resources/azure-storage-setup.md)
- [Azure Authentication]({{ site.baseurl }}/resources/azure-auth.md)

### **Troubleshooting**
- [Common Errors & Solutions]({{ site.baseurl }}/resources/troubleshooting-guide.md)
- [Debugging Tips]({{ site.baseurl }}/resources/debugging-guide.md)
- [Flaky Test Solutions]({{ site.baseurl }}/resources/flaky-tests-guide.md)
- [Performance Issues]({{ site.baseurl }}/resources/performance-troubleshooting.md)

---

## 📖 Cheat Sheets

### **Gherkin Syntax**

```gherkin
Feature: Feature Title
  Description of the feature
  
  Scenario: Scenario title
    Given precondition
    When action is performed
    Then expected outcome
    
  Scenario Outline: Parameterized scenario
    Given I have <item>
    When I <action>
    Then I see <result>
    
    Examples:
      | item   | action | result |
      | apple  | eat    | full   |
      | bread  | eat    | full   |
```

**[Full Gherkin Reference →]({{ site.baseurl }}/resources/gherkin-reference.md)**

---

### **XPath Quick Reference**

```xpath
# By ID
//button[@id='submit']

# By class
//div[@class='container']

# By text
//*[text()='Login']

# By attribute
//input[@type='email']

# By position
//button[1]

# By contains
//*[contains(text(), 'Welcome')]

# Multiple conditions
//button[@type='submit' and @class='primary']
```

**[Full XPath Reference →]({{ site.baseurl }}/resources/xpath-reference.md)**

---

### **CSS Selectors Quick Reference**

```css
/* By class */
.container

/* By ID */
#submit-button

/* By attribute */
input[type="email"]

/* By tag */
div button

/* Combining selectors */
form.login-form input[type="password"]

/* Pseudo-classes */
button:hover
input:focus

/* Child selector */
.form > button
```

**[Full CSS Reference →]({{ site.baseurl }}/resources/css-reference.md)**

---

### **REST API Verbs**

```
GET     - Retrieve data
POST    - Create new resource
PUT     - Update entire resource
PATCH   - Partial update
DELETE  - Remove resource
HEAD    - Like GET but no body
OPTIONS - Describe communication options
```

**[Full REST Guide →]({{ site.baseurl }}/resources/rest-api-guide.md)**

---

### **HTTP Status Codes**

```
2xx - Success
  200 OK
  201 Created
  204 No Content

3xx - Redirection
  301 Moved Permanently
  302 Found
  304 Not Modified

4xx - Client Error
  400 Bad Request
  401 Unauthorized
  403 Forbidden
  404 Not Found

5xx - Server Error
  500 Internal Server Error
  502 Bad Gateway
  503 Service Unavailable
```

**[Full Status Codes →]({{ site.baseurl }}/resources/http-status-codes.md)**

---

## 🎓 Code Templates

### **Feature File Template**

**[Feature_Template.feature]({{ site.baseurl }}/resources/templates/Feature_Template.feature)**

```gherkin
Feature: [Feature Name]
  As a [user type]
  I want to [action]
  So that [benefit]

  Background:
    # Common setup for all scenarios

  Scenario: [Scenario name]
    Given [precondition]
    When [action]
    Then [expected result]
```

---

### **Step Definition Template**

**[StepDefinitions_Template.cs]({{ site.baseurl }}/resources/templates/StepDefinitions_Template.cs)**

```csharp
[Binding]
public class LoginSteps
{
    private readonly WebDriver _driver;

    [Given(@"I am on the login page")]
    public void GivenImOnLoginPage()
    {
        // Implementation
    }

    [When(@"I enter username ""([^""]*)""")]
    public void WhenIEnterUsername(string username)
    {
        // Implementation
    }

    [Then(@"I should see the dashboard")]
    public void ThenIShouldSeeDashboard()
    {
        // Implementation
    }
}
```

---

### **Page Object Model Template**

**[PageObject_Template.cs]({{ site.baseurl }}/resources/templates/PageObject_Template.cs)**

```csharp
public class LoginPage
{
    private readonly WebDriver _driver;

    // Locators
    private By EmailInput = By.Id("email");
    private By PasswordInput = By.Id("password");
    private By LoginButton = By.Id("login-btn");

    public LoginPage(WebDriver driver)
    {
        _driver = driver;
    }

    public void EnterEmail(string email)
    {
        _driver.FindElement(EmailInput).SendKeys(email);
    }

    public void EnterPassword(string password)
    {
        _driver.FindElement(PasswordInput).SendKeys(password);
    }

    public void ClickLogin()
    {
        _driver.FindElement(LoginButton).Click();
    }
}
```

---

### **API Test Template**

**[ApiTest_Template.cs]({{ site.baseurl }}/resources/templates/ApiTest_Template.cs)**

```csharp
[Binding]
public class ApiSteps
{
    private HttpClient _httpClient;
    private HttpResponseMessage _response;

    [Given(@"I have a valid API endpoint")]
    public void GivenValidEndpoint()
    {
        _httpClient = new HttpClient();
    }

    [When(@"I send a GET request to ""([^""]*)""")]
    public async Task WhenISendGetRequest(string url)
    {
        _response = await _httpClient.GetAsync(url);
    }

    [Then(@"the response status should be (.*)")]
    public void ThenResponseStatusIs(int expectedStatus)
    {
        Assert.That((int)_response.StatusCode, Is.EqualTo(expectedStatus));
    }
}
```

---

## 📊 Diagrams & Visuals

### **ATF Architecture**
[Architecture Diagram (PNG)]({{ site.baseurl }}/resources/diagrams/atf-architecture.png)

### **Test Execution Flow**
[Test Flow Diagram (PNG)]({{ site.baseurl }}/resources/diagrams/test-execution-flow.png)

### **BDD Workflow**
[BDD Workflow Diagram (PNG)]({{ site.baseurl }}/resources/diagrams/bdd-workflow.png)

### **Selenium WebDriver Layers**
[WebDriver Architecture (PNG)]({{ site.baseurl }}/resources/diagrams/webdriver-architecture.png)

---

## 🎥 Video Tutorials

### **Getting Started**
- [ATF Overview (15 min)](https://www.youtube.com/example)
- [Environment Setup (20 min)](https://www.youtube.com/example)
- [Your First Test (10 min)](https://www.youtube.com/example)

### **Web Testing**
- [Selenium Basics (15 min)](https://www.youtube.com/example)
- [Element Locators (20 min)](https://www.youtube.com/example)
- [Wait Strategies (12 min)](https://www.youtube.com/example)

### **API Testing**
- [REST Fundamentals (15 min)](https://www.youtube.com/example)
- [GraphQL Queries (18 min)](https://www.youtube.com/example)
- [Error Handling (10 min)](https://www.youtube.com/example)

### **Advanced Topics**
- [Azure Integration (25 min)](https://www.youtube.com/example)
- [CI/CD Pipeline Setup (20 min)](https://www.youtube.com/example)
- [Performance Testing (22 min)](https://www.youtube.com/example)

---

## 📱 Mobile & Cross-Browser Testing

### **Browser Compatibility**
- [Chrome/Chromium Setup]({{ site.baseurl }}/resources/chrome-setup.md)
- [Firefox Setup]({{ site.baseurl }}/resources/firefox-setup.md)
- [Edge Setup]({{ site.baseurl }}/resources/edge-setup.md)

### **Multi-Browser Testing**
- [Cross-Browser Strategy]({{ site.baseurl }}/resources/cross-browser-testing.md)
- [Parallel Execution]({{ site.baseurl }}/resources/parallel-execution.md)

---

## 🔐 Security & Best Practices

### **Security**
- [Secrets Management]({{ site.baseurl }}/resources/secrets-management.md)
- [Encryption Guide]({{ site.baseurl }}/resources/encryption-guide.md)
- [Secure Credential Handling]({{ site.baseurl }}/resources/secure-credentials.md)

### **Code Quality**
- [Naming Conventions]({{ site.baseurl }}/resources/naming-conventions.md)
- [Code Style Guide]({{ site.baseurl }}/resources/code-style.md)
- [Testing Best Practices]({{ site.baseurl }}/resources/testing-best-practices.md)

### **Performance**
- [Optimization Tips]({{ site.baseurl }}/resources/performance-tips.md)
- [Load Testing Guide]({{ site.baseurl }}/resources/load-testing.md)

---

## 🛠️ Tools & Extensions

### **Recommended Tools**
- **IDE:** Visual Studio Code or Visual Studio 2022
- **Version Control:** Git
- **API Testing:** Postman
- **Database:** SQL Server Management Studio
- **Locator Tools:** 
  - Browser DevTools (F12)
  - Selenium IDE (Browser Extension)
- **Monitoring:**
  - Fiddler (Network debugging)
  - Application Insights (Azure monitoring)

### **Browser Extensions**
- [Selenium IDE](https://www.selenium.dev/selenium-ide/) - Record/playback
- [Inspector Tools](https://addons.mozilla.org/firefox/addon/inspector/) - Element inspection
- [XPath Helper](https://addons.mozilla.org/firefox/addon/xpath-checker/) - XPath testing

---

## 📚 External Resources

### **Documentation**
- [.NET Documentation](https://learn.microsoft.com/dotnet/)
- [C# Language Reference](https://learn.microsoft.com/dotnet/csharp/)
- [Selenium WebDriver](https://www.selenium.dev/documentation/)
- [SpecFlow/Reqnroll](https://docs.specflow.org/)

### **Courses & Certifications**
- [Microsoft Learn: Testing](https://learn.microsoft.com/)
- [Udemy: Test Automation](https://www.udemy.com/)
- [Pluralsight: QA Engineering](https://www.pluralsight.com/)

### **Communities**
- [Stack Overflow: Selenium](https://stackoverflow.com/questions/tagged/selenium)
- [GitHub: Automation Forums](https://github.com/markiejd/AutomationTestFramework/discussions)
- [Testing Community Slack](https://invite.slack.com/example)

---

## 📋 Downloadable Assets

### **All Resources Bundle**
[Download All Resources (ZIP)]({{ site.baseurl }}/resources/all-resources.zip) - 50 MB

Includes:
- ✅ All cheat sheets (PDF & Markdown)
- ✅ Code templates
- ✅ Diagrams and flowcharts
- ✅ Sample code and configurations
- ✅ Database scripts
- ✅ Documentation

### **Individual Downloads**
- [Gherkin Reference (PDF)]({{ site.baseurl }}/resources/pdfs/gherkin-reference.pdf)
- [XPath Cheat Sheet (PDF)]({{ site.baseurl }}/resources/pdfs/xpath-cheatsheet.pdf)
- [CSS Selectors (PDF)]({{ site.baseurl }}/resources/pdfs/css-selectors.pdf)
- [HTTP Status Codes (PDF)]({{ site.baseurl }}/resources/pdfs/http-status-codes.pdf)

---

## 🎯 Resource by Use Case

### **I'm stuck on element location**
1. [XPath Reference]({{ site.baseurl }}/resources/xpath-reference.md)
2. [CSS Reference]({{ site.baseurl }}/resources/css-reference.md)
3. [Locator Strategies]({{ site.baseurl }}/resources/locator-strategies.md)
4. [Browser DevTools Guide]({{ site.baseurl }}/resources/devtools-guide.md)

### **I need to test APIs**
1. [REST API Guide]({{ site.baseurl }}/resources/rest-api-guide.md)
2. [GraphQL Reference]({{ site.baseurl }}/resources/graphql-reference.md)
3. [JSON Parsing]({{ site.baseurl }}/resources/json-xml-guide.md)
4. [API Test Template]({{ site.baseurl }}/resources/templates/ApiTest_Template.cs)

### **My tests are flaky**
1. [Flaky Tests Guide]({{ site.baseurl }}/resources/flaky-tests-guide.md)
2. [Wait Strategies]({{ site.baseurl }}/resources/wait-strategies.md)
3. [Synchronization Techniques]({{ site.baseurl }}/resources/synchronization.md)
4. [Debugging Tips]({{ site.baseurl }}/resources/debugging-guide.md)

### **I need to integrate with Azure**
1. [Azure Overview]({{ site.baseurl }}/resources/azure-overview.md)
2. [Azure Data Factory Guide]({{ site.baseurl }}/resources/adf-guide.md)
3. [Azure Storage Setup]({{ site.baseurl }}/resources/azure-storage-setup.md)
4. [Azure CLI Reference]({{ site.baseurl }}/resources/azure-cli-reference.md)

### **I want to improve code quality**
1. [Naming Conventions]({{ site.baseurl }}/resources/naming-conventions.md)
2. [Code Style Guide]({{ site.baseurl }}/resources/code-style.md)
3. [Design Patterns]({{ site.baseurl }}/resources/design-patterns.md)
4. [Testing Best Practices]({{ site.baseurl }}/resources/testing-best-practices.md)

---

## 🔄 Resources Index

**[View Full Resources Index →]({{ site.baseurl }}/resources/index.md)**

---

## 💬 Contributing & Feedback

**Found an error or have a suggestion?**
- [Submit an issue on GitHub](https://github.com/markiejd/AutomationTestFramework/issues)
- [Create a discussion](https://github.com/markiejd/AutomationTestFramework/discussions)
- Email: feedback@example.com

---

**Last Updated:** December 2, 2026 | **Status:** Complete  
[← Labs]({{ site.baseurl }}/labs) | [FAQ →]({{ site.baseurl }}/faq)
