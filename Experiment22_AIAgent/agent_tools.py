
from pathlib import Path
import re
import ast
import operator
import math

DOCUMENT_DIR = Path(__file__).resolve().parent / "Documents"


# Tool 1: File Search
def search_documents(query):
    keywords = set(re.findall(r"\w+", query.lower()))
    results = []

    for file in DOCUMENT_DIR.glob("*.txt"):
        content = file.read_text(encoding="utf-8")
        words = set(re.findall(r"\w+", content.lower()))
        score = len(keywords.intersection(words))

        if score > 0:
            results.append({
                "source": file.name,
                "content": content,
                "score": score
            })

    results.sort(key=lambda x: x["score"], reverse=True)
    return results[:3]


# Tool 2: Safe Calculation
OPERATORS = {
    ast.Add: operator.add,
    ast.Sub: operator.sub,
    ast.Mult: operator.mul,
    ast.Div: operator.truediv,
    ast.USub: operator.neg
}


def calculate(expression):

    def evaluate(node):
        if isinstance(node, ast.Constant):
            if type(node.value) in (int, float):
                return node.value

        if isinstance(node, ast.BinOp):
            operation = OPERATORS.get(type(node.op))
            if operation:
                return operation(
                    evaluate(node.left),
                    evaluate(node.right)
                )

        if isinstance(node, ast.UnaryOp):
            operation = OPERATORS.get(type(node.op))
            if operation:
                return operation(evaluate(node.operand))

        raise ValueError("Unsupported expression")

    try:
        if len(expression) > 200:
            raise ValueError("Expression too long")

        tree = ast.parse(expression, mode="eval")
        result = evaluate(tree.body)

        if not math.isfinite(result):
            raise ValueError("Invalid result")

        return {"result": round(result, 2)}

    except Exception as error:
        return {"error": str(error)}
