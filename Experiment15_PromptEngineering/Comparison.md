
# Comparative Analysis of Prompt Engineering Techniques

## Common Problem Statement

Develop a C# employee payroll application with HRA (20%),
DA (10%), PF deduction (12%), gross salary, net salary
and input validation.

## Comparison

| Parameter | Zero-Shot | Few-Shot | Role-Based | Chain-of-Thought Style |
|---|---|---|---|---|
| Prompt approach | Direct instruction | Example-based | Professional role | Structured steps |
| Examples provided | No | Yes | No | Sample calculation requested |
| Code structure requested | Basic | Example-oriented | Modular | Step-by-step |
| Readability focus | General | Consistent output | Maintainability | Clear explanation |
| Input validation | Required | Example-based | Professional validation | Explicit validation rules |
| Best suited for | Simple tasks | Consistent outputs | Professional development | Complex problem-solving |


## Actual Execution Results

| Technique | Basic Salary | Expected Net Salary | Actual Net Salary | Status |
|---|---:|---:|---:|---|
| Zero-Shot | 25000 | 29500 | 29500 | Passed |
| Few-Shot | 28500 | 33630 | 33630 | Passed |
| Role-Based | 29500 | 34810 | 34810 | Passed |
| Chain-of-Thought Style | 300000 | 354000 | 354000 | Passed |

All four generated programs executed successfully
and produced accurate payroll calculations for
the tested positive salary inputs.

Different salary inputs were used to demonstrate
calculation correctness across different values.


## Analysis

- Zero-shot prompting provides a direct solution with
  minimal prompt preparation.
- Few-shot prompting guides the AI using sample inputs
  and expected outputs.
- Role-based prompting encourages professional coding
  standards and maintainable code.
- Chain-of-thought style prompting encourages structured
  explanations, implementation steps and test cases.

## Conclusion

Different prompting techniques are suitable for different
software development requirements. Clear instructions,
relevant examples and structured requirements can improve
the usefulness of AI-generated responses.

Generated code must be reviewed and tested before use.
