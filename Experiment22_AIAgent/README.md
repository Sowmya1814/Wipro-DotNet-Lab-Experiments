
# Experiment 22 – AI Agent Development

## Aim

To develop a domain-specific HR Assistant AI Agent
with custom instructions, file search, calculation
tools and automated tool execution.

## Technologies Used

- Python
- Ollama
- Llama 3.2 3B
- Streamlit
- Requests
- Abstract Syntax Tree (AST)
- JSON

## Features

- Custom AI agent instructions
- HR policy document search
- Natural language question answering
- AI-based tool selection
- Restricted arithmetic calculation
- Multiple tool execution
- Source identification
- Tool execution history
- Policy-based calculation validation

## Knowledge Base

- Leave Policy
- Employee Benefits
- Travel Reimbursement Policy
- Work From Home Policy

## Implementation

1. Configure the local Llama model using Ollama.
2. Define custom instructions for the HR agent.
3. Implement file search and calculation tools.
4. Integrate tools with the AI agent.
5. Implement automated tool selection and execution.
6. Retrieve policy documents before policy-based calculations.
7. Validate travel reimbursement using retrieved policy rates.
8. Develop an interactive Streamlit interface.
9. Display agent responses and tool execution history.
10. Test domain-specific questions and calculations.

## Execution

Install dependencies:

    pip install -r requirements.txt

Download the AI model if not already available:

    ollama pull llama3.2:3b

Run the application:

    python -m streamlit run app.py

## Test Results

| Test | Expected Result | Status |
|---|---|---|
| Annual leave policy | 18 days | Passed |
| Calculate 10% of 500000 | 50000 | Passed |
| Travel reimbursement for 120 km | INR 960 | Passed |
| Travel policy source identification | Travel_Reimbursement.txt | Passed |

## Implementation Approach

This experiment uses Ollama as a local alternative
to Microsoft Foundry, with Python-based file search
and restricted calculation tools.

## Conclusion

Successfully developed a local HR Assistant AI Agent
with custom instructions, document retrieval,
calculation tools and multiple tool execution.
The application demonstrates domain-specific
question answering and policy-based calculations
through an interactive Streamlit interface.
