---
layout: default
title: Phase 2 - Core Testing
phase: 2
---

# Phase 2: Core Testing 🧪

**Duration:** 5-7 days | **Effort:** 20-30 hours/week | **Prerequisite:** Phase 1

Master the four essential testing capabilities of ATF: Web UI, API, Database, and Configuration.

---

## 🎯 Learning Objectives

After completing Phase 2, you will be able to:

✅ Automate web UI interactions with Selenium WebDriver  
✅ Test REST and GraphQL APIs with validation  
✅ Query and validate SQL Server databases  
✅ Manage multi-environment configurations  
✅ Combine all four capabilities in integrated tests  
✅ Handle waits and synchronization properly  

---

## 📚 Four Pillars of Testing

### **Pillar 1: Web UI Testing**
Learn Selenium WebDriver for browser automation.

**Skills:**
- Element identification (XPath, CSS, ID)
- User interactions (click, type, select)
- Navigation and page transitions
- Wait strategies
- Screenshot capture

**Key Labs:**
- Lab 2.1: Web UI Basics
- Lab 2.2: Element Locators
- Lab 2.3: Form Filling
- Lab 2.7: Wait Strategies

**Estimated Duration:** 6 hours

---

### **Pillar 2: API Testing**
Validate REST and GraphQL APIs.

**Skills:**
- HTTP request creation
- Request/response validation
- JSON and XML parsing
- Bearer token authentication
- Error scenario handling

**Key Labs:**
- Lab 2.4: REST API Testing
- Lab 2.5: GraphQL Queries

**Estimated Duration:** 4 hours

---

### **Pillar 3: Database Testing**
Query and validate SQL Server data.

**Skills:**
- SQL Server connection
- Query execution
- Result validation
- Data integrity checks
- Transaction handling

**Key Labs:**
- Lab 2.6: Database Testing

**Estimated Duration:** 2 hours

---

### **Pillar 4: Configuration Management**
Manage environments and settings.

**Skills:**
- Environment variables
- Configuration files
- Settings loading
- Multi-environment support
- Sensitive data handling

**Key Labs:**
- Lab 1.4: Configuration Setup (Phase 1)
- Advanced configuration in Phase 2

**Estimated Duration:** 1 hour

---

## 📊 Phase 2 Module Structure

```
Phase 2: Core Testing (5-7 days)
├── Module 2.1: Web UI Testing (6+ hrs)
│   ├── Selenium WebDriver Basics
│   ├── Element Locators & Selection
│   ├── User Interactions
│   ├── Navigation & Page Transitions
│   ├── Wait Strategies
│   └── Labs 2.1-2.3, 2.7
│
├── Module 2.2: API Testing (4+ hrs)
│   ├── REST API Fundamentals
│   ├── GraphQL Introduction
│   ├── Request Building & Sending
│   ├── Response Validation
│   ├── Authentication & Tokens
│   └── Labs 2.4-2.5
│
├── Module 2.3: Database Testing (2+ hrs)
│   ├── SQL Server Connection
│   ├── Query Execution
│   ├── Result Validation
│   ├── Data Integrity Checks
│   └── Lab 2.6
│
├── Module 2.4: Configuration (1+ hrs)
│   ├── Environment Variables
│   ├── Configuration Files
│   ├── Settings Loading
│   └── Multi-Environment Setup
│
├── Integrated Testing (2+ hrs)
│   └── Combining all four pillars
│
└── Assessment & Review (2+ hrs)
    ├── Quiz (30 min)
    ├── Lab Reviews (1 hr)
    └── Integration Exercise (1-1.5 hrs)
```

---

## 🧠 Key Concepts

### **Selenium WebDriver**
Industry-standard browser automation tool
- Controls browsers like a real user
- Cross-browser support (Chrome, Firefox, Edge)
- Finds and interacts with elements
- Can handle JavaScript-heavy sites

### **Wait Strategies**
Synchronization techniques for dynamic content
- **Explicit Waits:** Wait for specific conditions (preferred)
- **Implicit Waits:** Global timeout (avoid)
- **Expected Conditions:** Click, presence, visibility, etc.

### **REST vs GraphQL**
Two different API paradigms
- **REST:** Multiple endpoints, flexible queries
- **GraphQL:** Single endpoint, strongly-typed queries

### **Data Validation**
Ensuring data matches expectations
- Query databases for state verification
- Compare expected vs actual
- Handle edge cases and nulls

---

## 📖 Detailed Module Breakdown

### **Module 2.1: Web UI Testing with Selenium**

**Topics:**
- Selenium WebDriver architecture
- Browser initialization (Chrome, Firefox, Edge)
- WebDriver Manager for automatic driver management
- By strategies (ID, Name, XPath, CSS, etc.)
- Element interactions (sendKeys, click, clear, etc.)
- Navigation methods (get, back, forward, refresh)
- Window/frame handling
- Alert handling
- Cookie management
- JavaScript execution
- Screenshots and video recording
- Best practices for robust automation

**Materials:**
- 📹 Videos: 3 × 20-25 min
- 📚 Selenium WebDriver Tutorial
- 📋 XPath & CSS Selector references
- 💻 20+ code examples

**Labs:**
- Lab 2.1: Web UI Basics (1.5 hrs)
- Lab 2.2: Element Locators (2 hrs)
- Lab 2.3: Form Filling (1.5 hrs)
- Lab 2.7: Wait Strategies (1.5 hrs)

---

### **Module 2.2: API Testing (REST & GraphQL)**

**Topics:**
- HTTP fundamentals (methods, headers, status codes)
- REST API principles and design
- Request building and sending
- Response parsing and validation
- JSON and XML handling
- Authentication (Basic, Bearer, API keys)
- GraphQL query language
- Query variables and fragments
- Mutations and subscriptions
- Error handling and edge cases
- API versioning and compatibility
- Mock APIs for testing

**Materials:**
- 📹 Videos: 2 × 20-25 min
- 📚 REST API & GraphQL guides
- 🔗 API endpoint references
- 💻 30+ code examples

**Labs:**
- Lab 2.4: REST API Testing (2 hrs)
- Lab 2.5: GraphQL Queries (2 hrs)

---

### **Module 2.3: Database Testing with SQL Server**

**Topics:**
- SQL Server connection strings
- Query execution methods
- SELECT, INSERT, UPDATE, DELETE
- WHERE conditions and filtering
- JOIN operations
- Aggregate functions (SUM, COUNT, AVG, etc.)
- Stored procedures
- Transactions and rollback
- Data validation patterns
- Performance considerations
- Database cleanup strategies
- Using test fixtures

**Materials:**
- 📹 Video: 1 × 20 min
- 📚 SQL Server & T-SQL guides
- 📋 Sample queries and patterns
- 💾 Database setup scripts

**Labs:**
- Lab 2.6: Database Testing (2 hrs)

---

### **Module 2.4: Configuration & Environment Management**

**Topics:**
- Environment variables in Windows/Linux
- Configuration file formats (JSON, XML, YAML)
- Configuration hierarchy and precedence
- Sensitive data encryption
- Environment-specific configs
- Configuration builders and loaders
- Dependency injection for config
- Best practices and patterns

**Materials:**
- 📚 Configuration management guide
- 📋 pastea.json reference
- 💻 Configuration code examples

**Labs:**
- Lab 1.4 (from Phase 1) + advanced variations

---

## 🏆 Phase 2 Capstone Exercise

**Mini-Project:** Complete multi-layer test scenario

**Scenario:** Test an e-commerce user flow across all four pillars:

1. **UI Layer:** 
   - Navigate to product search page
   - Search for a product
   - Add item to cart
   - Proceed to checkout

2. **API Layer:**
   - Verify product data via REST API
   - Calculate order total using GraphQL query
   - Validate pricing calculations

3. **Database Layer:**
   - Verify user record in database
   - Check order was persisted correctly
   - Validate inventory was decremented

4. **Configuration:**
   - Use environment-specific URLs and credentials
   - Switch between Dev/Test/Staging without code changes

**Deliverables:**
- ✅ Feature file(s) with scenarios
- ✅ Step definitions for all interactions
- ✅ Page object models for UI pages
- ✅ API helper methods
- ✅ Database query methods
- ✅ Configuration management setup
- ✅ All tests passing
- ✅ Documentation of your approach

**Estimated Effort:** 4-6 hours

---

## 📋 Phase 2 Checklist

Before moving to Phase 3, ensure:

- [ ] Understand Selenium WebDriver architecture
- [ ] Can identify elements using XPath and CSS
- [ ] Can handle waits and synchronization
- [ ] Understand HTTP fundamentals
- [ ] Can test REST APIs with validation
- [ ] Can write and test GraphQL queries
- [ ] Can connect to SQL Server
- [ ] Can execute and validate queries
- [ ] Understand multi-environment configuration
- [ ] Completed all 7 hands-on labs
- [ ] Completed capstone exercise
- [ ] Passed Phase 2 assessment (≥70%)
- [ ] Can combine UI, API, Database in one test

---

## 🎓 Key Skills Summary

| Skill | Importance | Use Case |
|-------|-----------|----------|
| **XPath/CSS** | Critical | Finding elements reliably |
| **Wait Strategies** | Critical | Handling dynamic content |
| **REST API Testing** | High | Validating backend services |
| **SQL Queries** | High | Data verification |
| **Configuration Mgmt** | High | Multi-environment testing |
| **GraphQL** | Medium | Modern API testing |
| **JavaScript Exec** | Medium | Complex interactions |
| **Authentication** | High | Secured API testing |

---

## 📚 Additional Resources

### **External Documentation**
- [Selenium Official Docs](https://www.selenium.dev/documentation/)
- [REST API Best Practices](https://restfulapi.net/)
- [GraphQL Official Docs](https://graphql.org/learn/)
- [SQL Server Documentation](https://learn.microsoft.com/en-us/sql/)

### **Recommended Tools**
- **Selenium IDE:** Browser extension for recording
- **Postman:** REST API testing and documentation
- **GraphQL Playground:** Interactive GraphQL testing
- **SQL Server Management Studio:** Database queries and management
- **Browser DevTools (F12):** Element inspection

---

## ❓ Common Phase 2 Challenges

### **Challenge 1: Can't find elements reliably**
**Solution:** 
- Use more specific XPath/CSS selectors
- Avoid hardcoded waits
- Use explicit waits with proper conditions
- Read [XPath Reference]({{ site.baseurl }}/resources/xpath-reference.md)

### **Challenge 2: Tests are flaky**
**Solution:**
- Use explicit waits (not implicit)
- Wait for specific conditions
- Avoid Thread.Sleep()
- Review [Flaky Tests Guide]({{ site.baseurl }}/resources/flaky-tests-guide.md)

### **Challenge 3: API responses are inconsistent**
**Solution:**
- Validate status codes first
- Use JsonPath for flexible parsing
- Handle null values properly
- Review [API Testing Guide]({{ site.baseurl }}/resources/rest-api-guide.md)

### **Challenge 4: Database queries return unexpected data**
**Solution:**
- Run queries in SQL Management Studio first
- Verify test data setup
- Use transactions for isolation
- Review [Sample Queries]({{ site.baseurl }}/resources/sample-queries.sql)

---

## 🚀 Next Steps

After completing Phase 2:

1. **Consolidate:** Practice combined multi-layer tests
2. **Extend:** Try the challenges and variations
3. **Connect:** Share your capstone project in community
4. **Advance:** Move to [Phase 3: Advanced Features]({{ site.baseurl }}/courses/phase-3-advanced-features)

---

**Last Updated:** December 2, 2026 | **Status:** Ready to Learn  
[← Courses]({{ site.baseurl }}/courses) | [Next Phase →]({{ site.baseurl }}/courses/phase-3-advanced-features)
