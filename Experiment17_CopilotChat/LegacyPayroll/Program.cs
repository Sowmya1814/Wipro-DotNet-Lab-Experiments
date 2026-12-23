using System;
using System.Globalization;

/// <summary>
/// Entry point for the LegacyPayroll console application.
/// </summary>
class Program
{
    /// <summary>
    /// Runs the payroll application workflow.
    /// </summary>
    static void Main()
    {
        EmployeeInputReader inputReader = new EmployeeInputReader();
        Employee employee = inputReader.ReadEmployee();

        PayrollCalculator payrollCalculator = new PayrollCalculator();
        PayrollResult payroll = payrollCalculator.Calculate(employee);

        PayrollDisplay display = new PayrollDisplay();
        display.Display(employee, payroll);
    }
}

/// <summary>
/// Represents an employee and their basic salary.
/// </summary>
class Employee
{
    /// <summary>
    /// Initializes a new employee with a validated name and basic salary.
    /// </summary>
    /// <param name="name">The employee name.</param>
    /// <param name="basicSalary">The employee's basic salary.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="name"/> is empty or contains only whitespace.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="basicSalary"/> is zero or negative.
    /// </exception>
    public Employee(string name, decimal basicSalary)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Employee name cannot be empty.",
                nameof(name));
        }

        if (basicSalary <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(basicSalary),
                "Basic salary must be greater than zero.");
        }

        Name = name.Trim();
        BasicSalary = basicSalary;
    }

    /// <summary>
    /// Gets the employee name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the employee's basic salary.
    /// </summary>
    public decimal BasicSalary { get; }
}

/// <summary>
/// Calculates employee salary components using fixed payroll percentages.
/// </summary>
class PayrollCalculator
{
    /// <summary>
    /// HRA represents 20% of the basic salary.
    /// </summary>
    private const decimal HraPercentage = 0.20m;

    /// <summary>
    /// DA represents 10% of the basic salary.
    /// </summary>
    private const decimal DaPercentage = 0.10m;

    /// <summary>
    /// PF represents 12% of the basic salary.
    /// </summary>
    private const decimal PfPercentage = 0.12m;

    /// <summary>
    /// Calculates HRA, DA, PF, gross salary, and net salary for an employee.
    /// </summary>
    /// <param name="employee">The employee whose payroll is to be calculated.</param>
    /// <returns>
    /// A <see cref="PayrollResult"/> containing all calculated salary components.
    /// </returns>
    public PayrollResult Calculate(Employee employee)
    {
        // HRA is 20% of the basic salary.
        decimal hra = employee.BasicSalary * HraPercentage;

        // DA is 10% of the basic salary.
        decimal da = employee.BasicSalary * DaPercentage;

        // PF is 12% of the basic salary.
        decimal pf = employee.BasicSalary * PfPercentage;

        // Gross salary includes the basic salary, HRA, and DA.
        decimal grossSalary = employee.BasicSalary + hra + da;

        // Net salary is gross salary minus the PF deduction.
        decimal netSalary = grossSalary - pf;

        return new PayrollResult(
            hra,
            da,
            pf,
            grossSalary,
            netSalary);
    }
}

/// <summary>
/// Contains the calculated salary components for an employee.
/// </summary>
class PayrollResult
{
    /// <summary>
    /// Initializes a payroll result with the calculated salary values.
    /// </summary>
    /// <param name="hra">The House Rent Allowance amount.</param>
    /// <param name="da">The Dearness Allowance amount.</param>
    /// <param name="pf">The Provident Fund deduction amount.</param>
    /// <param name="grossSalary">The gross salary before PF deduction.</param>
    /// <param name="netSalary">The final net salary after PF deduction.</param>
    public PayrollResult(
        decimal hra,
        decimal da,
        decimal pf,
        decimal grossSalary,
        decimal netSalary)
    {
        Hra = hra;
        Da = da;
        Pf = pf;
        GrossSalary = grossSalary;
        NetSalary = netSalary;
    }

    /// <summary>
    /// Gets the House Rent Allowance.
    /// </summary>
    public decimal Hra { get; }

    /// <summary>
    /// Gets the Dearness Allowance.
    /// </summary>
    public decimal Da { get; }

    /// <summary>
    /// Gets the Provident Fund deduction.
    /// </summary>
    public decimal Pf { get; }

    /// <summary>
    /// Gets the gross salary.
    /// </summary>
    public decimal GrossSalary { get; }

    /// <summary>
    /// Gets the net salary.
    /// </summary>
    public decimal NetSalary { get; }
}

/// <summary>
/// Handles employee input and validates console-entered values.
/// </summary>
class EmployeeInputReader
{
    /// <summary>
    /// Reads and validates the employee name and basic salary.
    /// </summary>
    /// <returns>
    /// A validated <see cref="Employee"/> containing the entered name and salary.
    /// </returns>
    public Employee ReadEmployee()
    {
        string employeeName = ReadEmployeeName();
        decimal basicSalary = ReadBasicSalary();

        return new Employee(employeeName, basicSalary);
    }

    /// <summary>
    /// Prompts repeatedly until a valid, non-empty employee name is entered.
    /// </summary>
    /// <returns>The trimmed employee name.</returns>
    private static string ReadEmployeeName()
    {
        while (true)
        {
            Console.Write("Enter employee name: ");
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Employee name cannot be empty.");
        }
    }

    /// <summary>
    /// Prompts repeatedly until a valid, positive basic salary is entered.
    /// </summary>
    /// <returns>The validated basic salary as a decimal value.</returns>
    private static decimal ReadBasicSalary()
    {
        const decimal maximumBasicSalary = decimal.MaxValue / 1.30m;

        while (true)
        {
            Console.Write("Enter basic salary: ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Salary cannot be empty.");
                continue;
            }

            if (!decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal basicSalary))
            {
                Console.WriteLine("Invalid salary. Enter a numeric value.");
                continue;
            }

            if (basicSalary <= 0)
            {
                Console.WriteLine("Salary must be greater than zero.");
                continue;
            }

            if (basicSalary > maximumBasicSalary)
            {
                Console.WriteLine("Salary is too large to calculate.");
                continue;
            }

            return basicSalary;
        }
    }
}

/// <summary>
/// Displays employee and payroll information in the console.
/// </summary>
class PayrollDisplay
{
    /// <summary>
    /// Displays the employee's basic salary and calculated payroll components.
    /// </summary>
    /// <param name="employee">The employee whose information is displayed.</param>
    /// <param name="payroll">The calculated payroll values to display.</param>
    public void Display(Employee employee, PayrollResult payroll)
    {
        Console.WriteLine();
        Console.WriteLine("Employee: " + employee.Name);
        Console.WriteLine(
            "Basic Salary: " +
            FormatCurrency(employee.BasicSalary));
        Console.WriteLine("HRA: " + FormatCurrency(payroll.Hra));
        Console.WriteLine("DA: " + FormatCurrency(payroll.Da));
        Console.WriteLine("PF: " + FormatCurrency(payroll.Pf));
        Console.WriteLine(
            "Gross Salary: " +
            FormatCurrency(payroll.GrossSalary));
        Console.WriteLine(
            "Net Salary: " +
            FormatCurrency(payroll.NetSalary));
    }

    /// <summary>
    /// Formats a decimal amount as a culture-aware currency-style value.
    /// </summary>
    /// <param name="amount">The amount to format.</param>
    /// <returns>The amount formatted with two decimal places.</returns>
    private static string FormatCurrency(decimal amount)
    {
        return amount.ToString("N2", CultureInfo.CurrentCulture);
    }
}