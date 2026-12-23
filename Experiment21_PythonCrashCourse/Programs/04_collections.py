# Lists and Dictionaries

employees = [
    "Sowmya",
    "Kavin",
    "Priya"
]

print("===== Employee List =====")
print(employees)

employees.append("Arun")
employees.remove("Priya")

print("Updated List:", employees)

print("\n===== Employee Dictionary =====")

employee = {
    "id": 101,
    "name": "Sowmya",
    "department": "IT",
    "salary": 35000
}

for key, value in employee.items():
    print(key, ":", value)

employee["salary"] = 40000

print("\nUpdated Salary:", employee["salary"])

print("\n===== List of Dictionaries =====")

staff = [
    {"name": "Sowmya", "salary": 40000},
    {"name": "Kavin", "salary": 30000},
    {"name": "Arun", "salary": 45000}
]

total_salary = sum(e["salary"] for e in staff)

highest_paid = max(staff, key=lambda e: e["salary"])

print("Total Salary:", total_salary)
print("Average Salary:", total_salary / len(staff))
print("Highest Paid Employee:", highest_paid["name"])