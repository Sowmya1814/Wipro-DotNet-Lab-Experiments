using Experiment01_SOLID.Interfaces;
using Experiment01_SOLID.Patterns;
using Experiment01_SOLID.Repositories;
using Experiment01_SOLID.Services;

Console.WriteLine("EMPLOYEE PAYROLL SYSTEM");
Console.WriteLine("==============================");

ILogger logger = SingletonLogger.Instance;

IEmployeeRepository repository = new EmployeeRepository();

repository.Add(
    EmployeeFactory.CreateEmployee(
        "fulltime", 101, "Arun", 50000));

repository.Add(
    EmployeeFactory.CreateEmployee(
        "parttime", 102, "Priya", 500, 80));

repository.Add(
    EmployeeFactory.CreateEmployee(
        "contract", 103, "Kavin", 35000));

PayrollService payrollService =
    new PayrollService(repository, logger);

payrollService.ProcessPayroll();

Console.WriteLine(
    $"\nSingleton Verified: " +
    $"{ReferenceEquals(logger, SingletonLogger.Instance)}");