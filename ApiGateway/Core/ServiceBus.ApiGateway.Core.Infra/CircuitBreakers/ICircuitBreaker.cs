namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public interface ICircuitBreaker
    {
        string Id { get; }
        ICircuitState CircuitState { get; }
        void Gaurd(Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore runningSemaphore = null);
        void Succed();
        void Trip(string brokenMediator = "");
        string GetSummary();
        string BrokenMediator { get; }
        public string ReqId { get; set; }
        string FailureCode { get; set; }
        string FailureContent { get; set; }
        bool UseConnectionPool { get; set; }
        int LogState { get; set; }
        CircuitBreakerStateChanger CircuitBreakerStateChanger { get; }
        void SetStateAsClosedManually(string userId);
    }
}

