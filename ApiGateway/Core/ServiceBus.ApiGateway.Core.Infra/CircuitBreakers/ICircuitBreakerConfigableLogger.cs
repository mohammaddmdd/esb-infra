namespace Infrastructures.CircuitBreaker.Infra.Configs
{
    public interface ICircuitBreakerConfigableLogger
    {

        void LogTrace(string content);
    }
    
    public interface ICircuitBreakerConfigableLogger<T> : ICircuitBreakerConfigableLogger
    { }

}
