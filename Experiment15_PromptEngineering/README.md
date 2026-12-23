
# Experiment 15 – Prompt Engineering

## Aim

To implement and compare different prompt engineering
techniques for AI-assisted software development.

## Technologies Used

- ChatGPT
- C#
- .NET
- Visual Studio Code
- PowerShell

## Prompt Engineering Techniques

1. Zero-Shot Prompting
2. Few-Shot Prompting
3. Role-Based Prompting
4. Chain-of-Thought Style Prompting

## Problem Statement

Develop an employee payroll console application that
calculates HRA, DA, PF deduction, gross salary and
net salary with appropriate input validation.

## Implementation

1. Define a common employee payroll problem.
2. Prepare four different prompts.
3. Generate C# code using each prompting technique.
4. Store prompts and generated outputs separately.
5. Execute generated programs using a console project.
6. Evaluate salary calculations and input validation.
7. Compare prompting techniques.

## Folder Structure

- Prompts - Input prompts
- Outputs - AI-generated C# code
- PayrollTest - Console application for testing
- Screenshots - Implementation evidence
- Comparison.md - Comparative analysis

## Execution

Copy the required generated code into PayrollTest/Program.cs.

Run:

    dotnet run --project PayrollTest/PayrollTest.csproj

## Expected Output

For a basic salary of INR 25000:

- HRA: INR 5000
- DA: INR 2500
- PF: INR 3000
- Gross Salary: INR 32500
- Net Salary: INR 29500

## Conclusion

Implemented four prompt engineering techniques for
AI-assisted C# code generation and compared their
approaches, instructions and intended code quality.
