# Experiment 17 – GitHub Copilot Chat

## Aim

To use GitHub Copilot Chat for code explanation, debugging, refactoring and documentation of a legacy C# application.

## Technologies Used

- C#
- .NET 10
- GitHub Copilot Chat
- Visual Studio Code
- PowerShell

## Implementation

1. Created a legacy employee payroll application containing intentional bugs.
2. Used GitHub Copilot Chat to explain the existing code.
3. Identified and corrected logical errors.
4. Introduced input validation and decimal calculations.
5. Refactored the application using object-oriented programming principles.
6. Generated XML documentation.
7. Compared the original and improved implementations.

## Salary Calculation

- HRA = 20% of basic salary
- DA = 10% of basic salary
- PF = 12% of basic salary
- Gross Salary = Basic Salary + HRA + DA
- Net Salary = Gross Salary - PF

## Verified Debugging Output

- Basic Salary: 25000
- HRA: 5000
- DA: 2500
- PF: 3000
- Gross Salary: 32500
- Net Salary: 29500

## Execution

`dotnet run --project LegacyPayroll/LegacyPayroll.csproj`

## Conclusion

GitHub Copilot Chat was used to understand, debug, refactor and document a legacy C# payroll application, improving its correctness, readability and maintainability.