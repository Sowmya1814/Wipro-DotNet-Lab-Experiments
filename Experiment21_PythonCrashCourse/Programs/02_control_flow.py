# Conditional Statements and Loops

salary = 35000

print("===== Salary Classification =====")

if salary >= 50000:
    print("High Salary")
elif salary >= 30000:
    print("Medium Salary")
else:
    print("Entry Level Salary")

print("\n===== For Loop =====")

for employee_id in range(101, 106):
    print("Employee ID:", employee_id)

print("\n===== While Loop =====")

count = 1

while count <= 5:
    print("Employee Number:", count)
    count += 1

print("\n===== Break and Continue =====")

for number in range(1, 11):
    if number == 3:
        continue

    if number == 8:
        break

    print(number)