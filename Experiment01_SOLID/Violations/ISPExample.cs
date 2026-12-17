namespace Experiment01_SOLID.Violations.ISP
{
    // VIOLATION: Unnecessary methods
    public interface IBadEmployee
    {
        void Work();
        void ManageTeam();
    }

    public class BadContractEmployee : IBadEmployee
    {
        public void Work()
        {
            Console.WriteLine("Working");
        }

        public void ManageTeam()
        {
            throw new NotSupportedException();
        }
    }

    // FIX: Smaller interfaces
    public interface IWorker
    {
        void Work();
    }

    public interface IManager
    {
        void ManageTeam();
    }

    public class GoodContractEmployee : IWorker
    {
        public void Work()
        {
            Console.WriteLine("Working");
        }
    }

    public class TeamManager : IWorker, IManager
    {
        public void Work()
        {
            Console.WriteLine("Working");
        }

        public void ManageTeam()
        {
            Console.WriteLine("Managing team");
        }
    }
}