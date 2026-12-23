# Functions in Python

def calculate_bonus(salary, percentage=10):
    return salary * percentage / 100


def calculate_annual_salary(monthly_salary):
    return monthly_salary * 12


def display_employee(name, salary):
    bonus = calculate_bonus(salary)

    print("Employee Name:", name)
    print("Monthly Salary:", salary)
    print("Bonus:", bonus)
    print("Salary with Bonus:", salary + bonus)
    print("Annual Base Salary:",
          calculate_annual_salary(salary))


print("===== Employee Payroll =====")

display_employee("Sowmya", 35000)

print("\n===== Custom Bonus =====")

print("15% Bonus:", calculate_bonus(35000, 15))