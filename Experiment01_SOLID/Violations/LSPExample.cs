namespace Experiment01_SOLID.Violations.LSP
{
    // VIOLATION
    public class BadEmployee
    {
        public virtual decimal CalculateSalary()
        {
            return 50000;
        }
    }

    public class BadContractEmployee : BadEmployee
    {
        public override decimal CalculateSalary()
        {
            throw new NotSupportedException(
                "Contract salary not supported");
        }
    }

    // FIX
    public abstract class GoodEmployee
    {
        public abstract decimal CalculateSalary();
    }

    public class GoodFullTimeEmployee : GoodEmployee
    {
        public override decimal CalculateSalary()
        {
            return 50000;
        }
    }

    public class GoodContractEmployee : GoodEmployee
    {
        public override decimal CalculateSalary()
        {
            return 35000;
        }
    }
}