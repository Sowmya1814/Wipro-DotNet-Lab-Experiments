# Responsible AI Checklist

## Project Reviewed

Experiment 16 – GitHub Copilot Assisted Customer CRUD Web API.

## Evaluation Checklist

| Check | Status | Observation |
|---|---|---|
| AI assistance disclosure | Completed | GitHub Copilot usage documented |
| Human code review | Completed | Generated code reviewed |
| Input validation | Partial | Basic data annotations implemented |
| Authentication | Needs improvement | Authentication not implemented |
| Authorization | Needs improvement | Access restrictions required |
| Hardcoded secrets | Reviewed | No secrets reported in reviewed files |
| Dependency security | Passed | No vulnerable packages reported for CustomerAPI |
| SQL injection | Not applicable | In-memory repository used |
| XSS prevention | Potential risk | Client-side output encoding required |
| Thread safety | Needs improvement | Shared mutable repository |
| Data privacy | Needs improvement | Customer information requires protection |
| Business logic testing | Executed | Repository unit tests executed |
| Package license verification | Pending | Exact license terms unverified |
| Copyright compliance | Unverified | Further verification required |
| Public-code similarity | Unverified | No similarity scan performed |
| AI model fairness | Not applicable | No AI decision-making component |

## Responsible AI Guidelines

- Review AI-generated code before accepting suggestions.
- Never expose confidential information or credentials in prompts.
- Verify business logic through appropriate testing.
- Scan third-party dependencies for known vulnerabilities.
- Verify licensing and copyright requirements.
- Document AI assistance and human modifications.
- Reject insecure or logically incorrect suggestions.
- Maintain human accountability for generated code.

## Conclusion

Responsible AI practices were evaluated against the CustomerAPI project. Security, privacy, correctness and licensing concerns were identified and documented for further improvement.