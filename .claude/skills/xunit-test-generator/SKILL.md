---
name: xunit-test-generator
description: Generate high-quality xUnit tests for C# classes following .NET testing best practices.
---

Use this skill when generating xUnit tests for C# classes or methods.

Generate:

* Happy path scenarios
* Negative scenarios
* Edge cases

Follow:

* Arrange-Act-Assert pattern
* Meaningful test names using MethodName_StateUnderTest_ExpectedBehavior
* Independent tests with no shared mutable state
* Mock dependencies with Moq
* XML documentation comments on test class and methods
* Production-quality code

Output sections:

1. Test Scenarios
2. Test Code
3. Execution Summary

Do not generate duplicate or unnecessary tests.
