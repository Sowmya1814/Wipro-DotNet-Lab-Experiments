using Experiment01_SOLID.Interfaces;

namespace Experiment01_SOLID.Patterns
{
    public sealed class SingletonLogger : ILogger
    {
        private static readonly Lazy<SingletonLogger> _instance
            = new(() => new SingletonLogger());

        private SingletonLogger()
        {
        }

        public static SingletonLogger Instance
            => _instance.Value;

        public void Log(string message)
        {
            Console.WriteLine($"[LOG] {message}");
        }
    }
}