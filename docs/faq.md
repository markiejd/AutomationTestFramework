---
layout: default
title: Frequently Asked Questions
---

# ❓ Frequently Asked Questions (FAQ)

Answers to common questions from ATF learners.

---

## 🎓 General Training Questions

### **Q: Do I need previous automation experience?**

**A:** No, but it helps! Our curriculum starts from fundamentals (Phase 1) and assumes no prior experience with ATF. If you're new to test automation entirely, we recommend reviewing the [pre-training resources]({{ site.baseurl }}/getting-started#-pre-training-knowledge) for 1-2 hours.

---

### **Q: How long does the complete training take?**

**A:** This depends on your pace:
- **Fast Track:** 4 weeks (full-time, 30+ hours/week)
- **Standard Track:** 8 weeks (part-time, 15-25 hours/week)
- **Self-Paced:** 12+ weeks (flexible, 5-10 hours/week)

You can also do individual phases without completing the entire curriculum.

---

### **Q: Can I skip phases?**

**A:** Each phase builds on previous ones, but you can skip based on your experience:
- **New to testing?** → Start with Phase 1
- **Automation experience?** → Consider starting Phase 2
- **Need only specific topics?** → Check the [course index]({{ site.baseurl }}/courses) for prerequisites

---

### **Q: Is there a certification at the end?**

**A:** Yes! Upon completing all 7 phases and the capstone project, you'll receive:
- ✅ Completion Certificate
- ✅ Professional Badge (shareable on LinkedIn)
- ✅ Competency Verification (if requested)

---

### **Q: Can I audit courses without completing labs?**

**A:** Yes, you can review all materials without submitting labs. However, hands-on practice is crucial for mastery. We strongly recommend completing at least the labs relevant to your role.

---

### **Q: Is this training vendor-specific?**

**A:** No, ATF uses industry-standard technologies:
- C# (.NET) - Microsoft open-source standard
- Selenium WebDriver - Industry standard for web automation
- Reqnroll/SpecFlow - Open-source BDD framework
- SQL Server - Enterprise standard (or any SQL-compatible database)

Skills learned transfer to other frameworks and tools.

---

## 💻 Technical Setup Questions

### **Q: What are the minimum system requirements?**

**A:** 
- Windows 10+ or compatible OS
- .NET 9 SDK
- 4GB RAM (8GB+ recommended)
- 5GB free disk space
- Internet connection

See [Getting Started]({{ site.baseurl }}/getting-started#-system-requirements-checklist) for complete details.

---

### **Q: I don't have SQL Server. Can I still take the training?**

**A:** Yes! You can:
1. Skip database-related labs initially
2. Use free SQL Server Express edition
3. Use a cloud-based SQL Server instance (Azure, etc.)
4. Complete database modules after setting up access

---

### **Q: Can I use Mac or Linux?**

**A:** Yes, with limitations:
- .NET SDK runs on Mac/Linux
- Selenium WebDriver is cross-platform
- Some tools (Windows-specific drivers) may need workarounds
- SQL Server is available on Linux via Docker

We primarily test on Windows, so support may be limited for other OSes.

---

### **Q: I'm having installation issues. Where do I get help?**

**A:** 
1. First, review [Common Setup Issues]({{ site.baseurl }}/getting-started#-common-setup-issues--solutions)
2. Check [Troubleshooting Guide]({{ site.baseurl }}/resources/troubleshooting-guide.md)
3. Post in [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)
4. Email support@example.com with error details

---

### **Q: Do I need Visual Studio or is VS Code enough?**

**A:** Either works! 
- **VS Code:** Lightweight, free, faster startup
- **Visual Studio 2022:** Full IDE, more features, larger download

For learning, VS Code is fine. For large projects, Visual Studio is recommended.

---

## 📚 Course Content Questions

### **Q: Can I download the training materials?**

**A:** Yes! 
- Video scripts and slides are available as Markdown/PDF
- Code examples are downloadable
- Labs can be downloaded as ZIP files
- [Download All Resources →]({{ site.baseurl }}/resources#-downloadable-assets)

**Note:** Videos are streaming-only to protect content.

---

### **Q: Are there written versions of the videos?**

**A:** Yes, we provide:
- 📄 Video transcripts (for all videos)
- 📝 Summary notes (key points from each video)
- 📚 Expanded written guides (deeper dives on topics)

Transcripts are linked on each video page.

---

### **Q: How often is the content updated?**

**A:** We update content:
- **Monthly:** Bug fixes and corrections
- **Quarterly:** New features and tools
- **Yearly:** Major curriculum reviews

You'll be notified of significant updates. Access to updated materials is included in your enrollment.

---

### **Q: Can I use this training for my team?**

**A:** Yes! Enterprise training options available:
- **Team Licenses:** Volume discounts
- **Customization:** Tailor to your applications
- **Instructor-Led:** Schedule live training
- **Onsite:** We can come to your location

Contact: team-training@example.com

---

## 🧪 Labs & Exercises Questions

### **Q: I'm stuck on a lab. What should I do?**

**A:** 
1. Review the lab guide (included with starter files)
2. Check the solution project
3. Post in [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)
4. Send specific error details for support

**Don't just copy the solution** — work through it to understand concepts.

---

### **Q: Can I see the solution before attempting the lab?**

**A:** Technically yes, but we recommend:
1. Try the lab first (even if you struggle)
2. Work through errors (this builds skills)
3. Only check the solution if stuck for >30 minutes
4. Study the solution to understand the approach

This approach leads to much better learning outcomes.

---

### **Q: How long should I spend on each lab?**

**A:** Suggested times are estimates. Spend as long as needed:
- Quick labs (1-2 hours): May take 30 min - 3 hours
- Complex labs (3+ hours): May take 2-6 hours

Quality learning > speed. It's okay to go slower.

---

### **Q: Do I need to submit labs to pass?**

**A:** 
- **For certification:** Yes, all labs must be completed
- **For learning:** Optional, but highly recommended
- **For feedback:** Submit if you want expert review

Incomplete labs won't prevent you from starting the next phase, but you'll miss valuable feedback.

---

## 🎯 Content-Specific Questions

### **Q: What if my application uses different technology (e.g., React instead of HTML/CSS)?**

**A:** No problem! ATF and training principles apply to any technology:
- Selenium works with modern web frameworks
- Locator strategies (XPath, CSS) are universal
- API testing is framework-agnostic
- BDD concepts apply everywhere

We use HTML/CSS examples for learning, but you can apply techniques to your tech stack.

---

### **Q: Can I use ATF for mobile app testing?**

**A:** Partially:
- **Web apps on mobile:** Yes, with responsive design considerations
- **Native mobile apps:** Requires Appium (not in core ATF)
- **Hybrid apps:** Yes, Selenium can test embedded browsers

Contact support for guidance on your specific use case.

---

### **Q: Does ATF support performance/load testing?**

**A:** Yes! Phase 3 includes Locust-based load testing:
- Simulate concurrent users
- Measure response times
- Identify bottlenecks
- Performance baseline establishment

See [Module 3.5: Load Testing →]({{ site.baseurl }}/courses/phase-3-advanced-features#module-35-load-testing-with-locust)

---

### **Q: How do I test complex workflows across multiple systems?**

**A:** This is covered in Phase 6 (Real-World Scenarios):
- Multi-system test design
- Service integration testing
- Data consistency checks
- End-to-end workflow validation

[Start Phase 6 →]({{ site.baseurl }}/courses/phase-6-real-world-scenarios)

---

## 🔧 Tool-Specific Questions

### **Q: Selenium is timing out. How do I fix this?**

**A:** This is usually a synchronization issue:
1. Review [Wait Strategies Guide]({{ site.baseurl }}/resources/wait-strategies.md)
2. Use explicit waits (not implicit)
3. Check [Flaky Tests Solutions]({{ site.baseurl }}/resources/flaky-tests-guide.md)
4. Verify element locators are correct
5. Post error details in [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)

[Lab 2.7: Wait Strategies →]({{ site.baseurl }}/labs/index.md#lab-27-wait-strategies) covers this in depth.

---

### **Q: I can't find the element I'm looking for. What XPath should I use?**

**A:** 
1. Use browser DevTools (F12) to inspect
2. Try multiple locator strategies (XPath, CSS, ID, Name)
3. Review [XPath Reference]({{ site.baseurl }}/resources/xpath-reference.md)
4. Check [CSS Selector Reference]({{ site.baseurl }}/resources/css-reference.md)
5. See [Locator Strategies →]({{ site.baseurl }}/resources/locator-strategies.md)

[Lab 2.2: Element Locators →]({{ site.baseurl }}/labs/index.md#lab-22-element-locators) has hands-on practice.

---

### **Q: How do I handle dynamic IDs or changing elements?**

**A:** Use robust locator strategies:
- Avoid exact IDs when they change
- Use `contains()` for partial matching
- Find parent elements that are stable
- Use text content if available
- Create flexible XPath expressions

See [Robust Locator Strategies →]({{ site.baseurl }}/resources/locator-strategies.md)

---

### **Q: GraphQL seems complex. How do I get started?**

**A:** 
1. Start with [GraphQL Quick Guide]({{ site.baseurl }}/resources/graphql-reference.md)
2. Try [Lab 2.5: GraphQL Queries →]({{ site.baseurl }}/labs/index.md#lab-25-graphql-queries)
3. Use GraphQL Playground to test queries interactively
4. Review examples in starter projects

GraphQL isn't harder than REST, just different!

---

## 📊 Assessment & Progress Questions

### **Q: What score do I need to pass?**

**A:** 
- **Phase assessments:** ≥70% to pass
- **Labs:** Completion and quality review
- **Final capstone:** ≥75% overall

Passing doesn't mean you got everything right — it means you demonstrated competency. You can retake assessments if needed.

---

### **Q: I failed an assessment. Can I retake it?**

**A:** Yes! 
1. Review the material again
2. Practice with additional labs
3. Request retake in [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)
4. Retake is available after 48 hours

There's no limit on retakes. Learning matters more than first-time passing.

---

### **Q: How is the capstone project evaluated?**

**A:** We evaluate on:
- ✅ Completeness (all requirements met)
- ✅ Code quality (clean, maintainable)
- ✅ Test coverage (edge cases included)
- ✅ Documentation (clear explanations)
- ✅ Best practices (follows patterns learned)

[Capstone Details →]({{ site.baseurl }}/labs/capstone-project)

---

### **Q: Can I see my progress/scores?**

**A:** Yes! Your progress dashboard shows:
- Phase completion status
- Lab submission history
- Assessment scores
- Time spent on each module
- Areas for improvement

Access at: https://academy.atf-training.example.com/dashboard (after enrollment)

---

## 🤝 Community & Support Questions

### **Q: Is there a community forum?**

**A:** Yes! We have:
- **Training Forum:** GitHub Discussions (for ATF)
- **Slack Community:** Live chat with instructors and peers
- **Office Hours:** Weekly Q&A sessions (async available)

[Join Community →](https://github.com/markiejd/AutomationTestFramework/discussions)

---

### **Q: Can I interact with instructors?**

**A:** 
- **Asynchronous:** Post in forum, get answers within 24 hours
- **Synchronous:** Weekly office hours (live Q&A)
- **Email:** support@example.com for direct questions
- **1-on-1:** Paid coaching available

Your enrollment includes async support. Live sessions are recorded if you can't attend.

---

### **Q: I want to contribute to ATF. How do I get started?**

**A:** Great! We welcome contributions:
1. Review [Contributing Guidelines](https://github.com/markiejd/AutomationTestFramework/blob/main/CONTRIBUTING.md)
2. Start with "good first issue" tags
3. Submit pull requests
4. Connect with maintainers in [Discussions](https://github.com/markiejd/AutomationTestFramework/discussions)

Training completion is appreciated but not required for contributions.

---

## 💰 Enrollment & Pricing Questions

### **Q: Is the training free?**

**A:** 
- **Self-Paced Online:** Free (access to all materials)
- **Instructor-Led:** Paid (live training with feedback)
- **Certifications:** Optional, small fee
- **Enterprise:** Custom pricing

Check enrollment page for current pricing.

---

### **Q: What's included in enrollment?**

**A:** Standard enrollment includes:
- ✅ Access to all 7 phases and modules
- ✅ Video tutorials and transcripts
- ✅ Downloadable resources and templates
- ✅ Hands-on labs with feedback
- ✅ Assessments and quizzes
- ✅ 30-day post-training support
- ✅ Community forum access

Instructor-led adds live sessions and 1-on-1 support.

---

### **Q: Is there a money-back guarantee?**

**A:** Yes! If you're not satisfied after 7 days:
- Full refund for self-paced
- 50% refund for instructor-led (after first session)
- No questions asked

We're confident you'll love the training!

---

## 🚀 Career & Job Questions

### **Q: Will this training help me get a job?**

**A:** Definitely! 
- Test automation skills are in high demand
- ATF is used in enterprise environments
- Completion certificate is portfolio-worthy
- We offer job board access (included)
- Resume review available (paid coaching)

Thousands of QA engineers have built careers with these skills.

---

### **Q: What's the job market like for test automation?**

**A:** Very positive!
- **Demand:** High and growing
- **Salaries:** $70K - $150K+ (US, varies by location)
- **Growth:** Automation becoming essential in every org
- **Skills:** These skills transfer across industries

See our [Career Resources →]({{ site.baseurl }}/resources/career-guide.md) for guidance.

---

### **Q: Can I get job placement after training?**

**A:** We don't guarantee placement, but we help:
- 📋 **Job Board:** Exclusive opportunities for graduates
- 📝 **Resume Review:** Professional feedback on your resume
- 🤝 **Networking:** Connect with hiring partners
- 💼 **Interview Prep:** Coaching on technical interviews

[View Career Services →]({{ site.baseurl }}/resources/career-services.md)

---

## ❓ Other Questions

### **Q: I have a question not answered here**

**A:** Please:
1. Post in [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)
2. Email: questions@example.com
3. Attend office hours for live Q&A

We read and respond to all questions!

---

### **Q: Can I suggest improvements to the training?**

**A:** Absolutely! We regularly update based on feedback:
1. Submit feedback via [Feedback Form](https://forms.example.com/training-feedback)
2. Post suggestions in [GitHub Discussions](https://github.com/markiejd/AutomationTestFramework/discussions)
3. Email: feedback@example.com

Your input directly shapes the training.

---

### **Q: I want to give a testimonial. How do I do that?**

**A:** Great! We'd love your feedback:
1. Email: testimonials@example.com
2. Or post in [Training Forum](https://github.com/markiejd/AutomationTestFramework/discussions)

With permission, we feature testimonials on our site.

---

## 📞 Still Have Questions?

**Can't find the answer?**

- 📧 **Email:** support@example.com
- 💬 **Forum:** [GitHub Discussions](https://github.com/markiejd/AutomationTestFramework/discussions)
- 🗓️ **Office Hours:** Every Thursday 2-3 PM EST
- 📅 **Schedule 1-on-1:** [Calendly Link](https://calendly.com/example)

---

**Last Updated:** December 2, 2026 | **Status:** Complete  
[← Resources]({{ site.baseurl }}/resources) | [Home →]({{ site.baseurl }})
