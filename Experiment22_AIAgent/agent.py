
import requests
import json
import re
from agent_tools import search_documents, calculate

OLLAMA_URL = "http://localhost:11434/api/chat"
MODEL_NAME = "llama3.2:3b"

SYSTEM_PROMPT = """
You are a professional HR Assistant AI Agent.

MANDATORY RULES:
- Use HR policy documents for company-specific questions.
- Search documents before performing policy-based calculations.
- Use the calculation tool for arithmetic operations.
- Use only numerical values found in the policy documents.
- Use INR for company-related monetary values.
- Cite the exact source filename.
- Never invent policies, rates, or source names.
- If information is unavailable, clearly state it.
- Provide concise and professional answers.
"""

TOOLS = [
    {
        "type": "function",
        "function": {
            "name": "search_documents",
            "description": "Search HR policy documents",
            "parameters": {
                "type": "object",
                "properties": {
                    "query": {"type": "string"}
                },
                "required": ["query"]
            }
        }
    },
    {
        "type": "function",
        "function": {
            "name": "calculate",
            "description": "Evaluate an arithmetic expression",
            "parameters": {
                "type": "object",
                "properties": {
                    "expression": {"type": "string"}
                },
                "required": ["expression"]
            }
        }
    }
]


def call_model(messages):
    response = requests.post(
        OLLAMA_URL,
        json={
            "model": MODEL_NAME,
            "messages": messages,
            "tools": TOOLS,
            "stream": False,
            "options": {"temperature": 0}
        },
        timeout=300
    )

    response.raise_for_status()
    return response.json()["message"]


def run_agent(question):

    messages = [
        {"role": "system", "content": SYSTEM_PROMPT},
        {"role": "user", "content": question}
    ]

    tool_history = []

    policy_keywords = [
        "policy", "reimbursement", "leave",
        "allowance", "insurance", "bonus",
        "probation", "company", "work from home",
        "wfh", "employee", "benefits", "travel"
    ]

    policy_question = any(
        word in question.lower()
        for word in policy_keywords
    )

    # Mandatory document retrieval
    if policy_question:

        documents = search_documents(question)

        tool_history.append({
            "tool": "search_documents",
            "arguments": {"query": question},
            "result": documents
        })

        if not documents:
            return (
                "Information is unavailable in the HR documents.",
                tool_history
            )

        # Deterministic travel reimbursement calculation
        if "reimbursement" in question.lower():

            distance = re.search(
                r"(\d+(?:\.\d+)?)\s*(?:km|kilometres?|kilometers?)\b",
                question,
                re.IGNORECASE
            )

            travel_doc = next(
                (
                    doc for doc in documents
                    if doc["source"] == "Travel_Reimbursement.txt"
                ),
                None
            )

            if distance and travel_doc:

                rate = re.search(
                    r"INR\s*(\d+(?:\.\d+)?)\s*per kilometre",
                    travel_doc["content"],
                    re.IGNORECASE
                )

                if rate:

                    expression = (
                        f"{distance.group(1)}*{rate.group(1)}"
                    )

                    result = calculate(expression)

                    tool_history.append({
                        "tool": "calculate",
                        "arguments": {
                            "expression": expression
                        },
                        "result": result
                    })

                    if "result" in result:
                        return (
                            f"Estimated travel reimbursement: "
                            f"INR {result['result']:,.2f}.\n\n"
                            f"Calculation: {distance.group(1)} km "
                            f"x INR {rate.group(1)} per km.\n\n"
                            f"Subject to business travel approval.\n\n"
                            f"Source: {travel_doc['source']}",
                            tool_history
                        )

        messages.append({
            "role": "user",
            "content": (
                "Use the following retrieved HR documents "
                "as your only policy reference. "
                "Do not invent missing information.\n\n"
                + json.dumps(documents)
            )
        })

    # AI agent tool execution loop
    for _ in range(5):

        message = call_model(messages)
        messages.append(message)

        tool_calls = message.get("tool_calls", [])

        if not tool_calls:
            return message.get("content", ""), tool_history

        for call in tool_calls:

            function = call["function"]
            name = function["name"]
            arguments = function["arguments"]

            if isinstance(arguments, str):
                arguments = json.loads(arguments)

            if name == "search_documents":
                result = search_documents(
                    arguments.get("query", question)
                )

            elif name == "calculate":
                result = calculate(
                    arguments.get("expression", "")
                )

            else:
                result = {"error": "Unknown tool"}

            tool_history.append({
                "tool": name,
                "arguments": arguments,
                "result": result
            })

            messages.append({
                "role": "tool",
                "tool_name": name,
                "content": json.dumps(result)
            })

    return (
        "Agent reached its tool execution limit.",
        tool_history
    )
