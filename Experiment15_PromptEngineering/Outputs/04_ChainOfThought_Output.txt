using System;

namespace EmployeePayrollSystem
{
    class Program
    {
        // Define payroll percentage constants
        private const decimal HraRate = 0.20m;
        private const decimal DaRate = 0.10m;
        private const decimal PfRate = 0.12m;

        static void Main(string[] args)
        {
            Console.WriteLine("===== Employee Payroll System =====");
            Console.Write("Enter Basic Salary: ");

            // Validate salary input
            if (!decimal.TryParse(Console.ReadLine(), out decimal basicSalary)
                || basicSalary <= 0
                || basicSalary > decimal.MaxValue / 2)
            {
                Console.WriteLine("Invalid salary input.");
                return;
            }

            CalculatePayroll(basicSalary);
        }

        // Calculate employee payroll components
        private static void CalculatePayroll(decimal basicSalary)
        {
            decimal hra = basicSalary * HraRate;
            decimal da = basicSalary * DaRate;
            decimal pf = basicSalary * PfRate;

            decimal grossSalary = basicSalary + hra + da;
            decimal netSalary = grossSalary - pf;

            DisplayPayroll(basicSalary, hra, da, pf,
                           grossSalary, netSalary);
        }

        // Display calculated payroll details
        private static void DisplayPayroll(
            decimal basicSalary,
            decimal hra,
            decimal da,
            decimal pf,
            decimal grossSalary,
            decimal netSalary)
        {
            Console.WriteLine("\n===== Payroll Details =====");
            Console.WriteLine($"Basic Salary : {basicSalary:F2}");
            Console.WriteLine($"HRA (20%)    : {hra:F2}");
            Console.WriteLine($"DA (10%)     : {da:F2}");
            Console.WriteLine($"Gross Salary : {grossSalary:F2}");
            Console.WriteLine($"PF (12%)     : {pf:F2}");
            Console.WriteLine($"Net Salary   : {netSalary:F2}");
        }
    }
}