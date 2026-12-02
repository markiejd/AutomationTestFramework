---
layout: default
title: Getting Started
---

# Getting Started with ATF Training 🚀

Welcome! This guide will help you prepare for the ATF training academy and ensure your environment is ready.

---

## 📋 System Requirements Checklist

Before starting the training, verify you have the following:

### **Required**
- [ ] Windows OS (Windows 10 or newer) or compatible Linux/Mac with .NET support
- [ ] .NET 9 SDK or higher
- [ ] Visual Studio Code or Visual Studio 2022
- [ ] Git installed and configured
- [ ] At least 4GB free disk space
- [ ] Internet connection

### **For Database Testing**
- [ ] SQL Server (Local or remote access)
- [ ] SQL Server Management Studio (optional but recommended)
- [ ] Database connection credentials

### **For Azure Integration** (optional for initial phases)
- [ ] Azure CLI installed
- [ ] Azure subscription (or access to one)
- [ ] Service Principal or account credentials

### **For Load Testing** (Phase 3+)
- [ ] Python 3.8+ installed
- [ ] pip package manager

---

## 🔧 Installation & Setup

### **Step 1: Install .NET 9 SDK**

**Windows:**
1. Visit https://dotnet.microsoft.com/download/dotnet/9.0
2. Download the .NET 9 SDK installer
3. Run the installer and follow the prompts
4. Restart your computer

**Verify Installation:**
```bash
dotnet --version
```

You should see version 9.x.x or higher.

---

### **Step 2: Install Git**

If not already installed:
1. Visit https://git-scm.com/download/win
2. Download and run the installer
3. Use default settings or customize as needed

**Verify Installation:**
```bash
git --version
```

---

### **Step 3: Clone the ATF Repository**

```bash
# Navigate to your workspace
cd C:\Repos

# Clone the repository
git clone https://github.com/markiejd/AutomationTestFramework.git

# Navigate to ATF folder
cd AutomationTestFramework\ATF
```

---

### **Step 4: Restore Dependencies**

```bash
# From the ATF directory
dotnet restore
```

This downloads all required NuGet packages.

---

### **Step 5: Build the Solution**

```bash
dotnet build
```

You should see "Build succeeded" at the end.

---

### **Step 6: Configure Environment Variables**

**Windows Command Prompt (Run as Administrator):**

```cmd
:: Database Configuration
setx SQLSERVER "your-sql-server-name"
setx SQLDATABASE "your-database-name"
setx SQLUSER "your-username"
setx SQLSERVER_PASSWORD "your-password"

:: ATF Configuration
setx ATFENVIRONMENT "Development"

:: Azure Configuration (optional)
setx AZURE_STORAGE_ACCOUNT_NAME "your-storage-account"
setx AZURE_STORAGE_ACCOUNT_KEY "your-storage-key"
setx AZURE_STORAGE_FILESYSTEM "your-filesystem"
```

**Or in PowerShell:**

```powershell
[System.Environment]::SetEnvironmentVariable("SQLSERVER","your-server",[System.EnvironmentVariableTarget]::User)
[System.Environment]::SetEnvironmentVariable("SQLDATABASE","your-db",[System.EnvironmentVariableTarget]::User)
# ... etc
```

---

### **Step 7: Verify Setup**

Run a quick smoke test:

```bash
# Navigate to AppSpecFlow project
cd AppSpecFlow

# Run database smoke tests
dotnet test --filter "Category=Smoke&Category=Database"

# Run UI smoke tests
dotnet test --filter "Category=Smoke&Category=UI"
```

✅ If tests pass, your setup is complete!

---

## 📚 Pre-Training Knowledge

### **Recommended Reading** (1-2 hours)
- [.NET Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [C# Basics](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp) (if new to C#)
- [Git Basics](https://git-scm.com/book/en/v2)
- [SQL Fundamentals](https://learn.microsoft.com/en-us/sql/t-sql/tutorial-writing-transact-sql-statements)

### **Optional Video Preview** (30 min)
- Watch our 15-minute ATF overview video
- Skim the [GitHub README](https://github.com/markiejd/AutomationTestFramework)
- Explore the solution structure in Visual Studio

---

## 🎯 Pre-Training Assessment

Take 5 minutes to assess your current level:

### **C# Programming**
- [ ] Can read and understand basic C# code
- [ ] Familiar with classes, methods, and properties
- [ ] Understand async/await patterns
- [ ] Know how to use NuGet packages

### **Testing Knowledge**
- [ ] Understand unit testing concepts
- [ ] Familiar with test categories/naming
- [ ] Know test assertions and validation
- [ ] Understand BDD principles (optional but helpful)

### **SQL & Databases**
- [ ] Can write basic SELECT queries
- [ ] Understand JOIN operations
- [ ] Know INSERT/UPDATE/DELETE operations
- [ ] Familiar with stored procedures (optional)

### **Command Line**
- [ ] Comfortable with PowerShell or CMD
- [ ] Can navigate directories
- [ ] Can run commands and read output
- [ ] Understand PATH and environment variables

**Result:** If you checked most boxes, you're ready! If not, review the recommended reading above.

---

## 🚫 Common Setup Issues & Solutions

### **Issue: "dotnet: command not found"**
**Solution:** .NET SDK is not installed or PATH not updated. 
1. Reinstall .NET 9 SDK
2. Restart PowerShell/CMD
3. Verify with `dotnet --version`

---

### **Issue: "Build failed" or NuGet restore errors**
**Solution:** Dependency issues or internet connection problem.
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Try restore again
dotnet restore

# Try build again
dotnet build
```

---

### **Issue: SQL Server connection fails**
**Solution:** Check connection string and credentials.
```bash
# Test your connection string
# Verify SQLSERVER, SQLDATABASE, SQLUSER, SQLSERVER_PASSWORD environment variables
# Use SQL Server Management Studio to verify credentials
```

---

### **Issue: Chrome WebDriver version mismatch**
**Solution:** WebDriver Manager handles this automatically.
```bash
# If issues persist, manually clear cached drivers:
# Windows: %USERPROFILE%\.wdm\
# Delete the entire .wdm folder
# WebDriver will re-download on next test run
```

---

## ✅ Pre-Training Checklist

Before attending/starting Phase 1, confirm:

- [ ] .NET 9 SDK installed and verified
- [ ] Git installed and repository cloned
- [ ] Solution builds successfully (`dotnet build`)
- [ ] Environment variables configured
- [ ] Can access SQL Server (if needed)
- [ ] All smoke tests pass
- [ ] Visual Studio Code or Visual Studio open
- [ ] Have reviewed C# and testing basics

---

## 🎓 Learning Resources

### **C# & .NET**
- [Microsoft Learn: C# Fundamentals](https://learn.microsoft.com/en-us/training/paths/csharp-first-steps/)
- [C# Player's Guide](https://csharpplayersguide.com/) (Book)
- [Tutorialspoint: C#](https://www.tutorialspoint.com/csharp/)

### **Testing & BDD**
- [Cucumber: Writing User Scenarios](https://cucumber.io/docs/gherkin/)
- [BDD in Action](https://www.manning.com/books/bdd-in-action) (Book)
- [SpecFlow Documentation](https://docs.specflow.org/)

### **Selenium WebDriver**
- [Selenium Official Documentation](https://www.selenium.dev/documentation/)
- [Selenium WebDriver Tutorial](https://www.selenium.dev/documentation/webdriver/)

### **SQL Server & T-SQL**
- [Microsoft SQL Server Documentation](https://learn.microsoft.com/en-us/sql/sql-server/)
- [T-SQL Tutorial](https://learn.microsoft.com/en-us/t-sql/tutorial-writing-transact-sql-statements)

---

## 📞 Getting Help

Stuck on setup? We're here to help!

### **Before Reaching Out, Try:**
1. Review the [Common Setup Issues](#-common-setup-issues--solutions) section above
2. Check the [ATF GitHub README](https://github.com/markiejd/AutomationTestFramework)
3. Search GitHub Issues for similar problems
4. Post in our [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)

### **Then Contact Support:**
- **Email:** Mark.Duffy@example.com
- **GitHub Issues:** Create an issue with "Training Setup" label
- **Discord/Slack:** Join our community channel (link in repo)

---

## 🎉 Ready to Start?

Once you've completed the setup and checklist above, you're ready to begin!

**Next Step:** [Start Phase 1: Foundation]({{ site.baseurl }}/courses/phase-1-foundation)

---

**Last Updated:** December 2, 2026
