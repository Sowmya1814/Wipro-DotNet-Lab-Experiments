# File Handling in Python

import json
from pathlib import Path

data_folder = Path(__file__).resolve().parent.parent / "Data"
data_folder.mkdir(exist_ok=True)

text_file = data_folder / "employees.txt"
json_file = data_folder / "employees.json"

# Write operation

with open(text_file, "w", encoding="utf-8") as file:
    file.write("101, Sowmya, IT\n")
    file.write("102, Kavin, HR\n")

print("File created successfully.")

# Append operation

with open(text_file, "a", encoding="utf-8") as file:
    file.write("103, Arun, Finance\n")

print("Employee appended successfully.")

# Read operation

print("\n===== File Contents =====")

with open(text_file, "r", encoding="utf-8") as file:
    print(file.read())

# JSON file handling

employees = [
    {"id": 101, "name": "Sowmya"},
    {"id": 102, "name": "Kavin"},
    {"id": 103, "name": "Arun"}
]

with open(json_file, "w", encoding="utf-8") as file:
    json.dump(employees, file, indent=4)

print("JSON file created successfully.")

with open(json_file, "r", encoding="utf-8") as file:
    data = json.load(file)

print("\n===== JSON Data =====")

for employee in data:
    print(employee["id"], employee["name"])