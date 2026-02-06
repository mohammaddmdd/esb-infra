using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IDataBaseEngineHandler
    {
        Task<object> ComputeAsync(IDbRequestModel requestDb);
    }
}
