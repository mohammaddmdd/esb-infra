using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies
{
    public interface IRunningStrategy
    {
        Task RunAsync(ToProcess toProcess);
    }
}
