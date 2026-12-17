# Experiment 01 - SOLID Principles and Design Patterns

## Aim
Develop an Employee Payroll System using C# and .NET 10
that demonstrates SOLID principles and design patterns.

## SOLID Principles

| Principle | Violation | Refactored Fix |
|---|---|---|
| SRP | Multiple responsibilities | Separate classes |
| OCP | Conditional salary calculation | Polymorphism |
| LSP | Subclass breaks expected behaviour | Valid subclass implementation |
| ISP | Unnecessary interface methods | Smaller interfaces |
| DIP | Concrete dependencies | Interface-based dependency injection |

## Design Patterns
- Factory: Creates different employee types.
- Singleton: Maintains a single logger instance.
- Repository: Separates employee data access.

## Execution
Run dotnet build and dotnet run.

## Observed Output
- Full-Time Employee: Rs. 50000
- Part-Time Employee: Rs. 40000
- Contract Employee: Rs. 35000
- Total Payroll: Rs. 125000
- Singleton Verified: True
- Build Status: Successful

## Limitations
The repository uses in-memory storage.
Violation examples are compiled but not executed.

## Result
The Employee Payroll System was successfully implemented,
compiled and executed. All five SOLID principles and
three design patterns are demonstrated with source code.
