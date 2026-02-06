using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IDbHandler
    {
        Task<object> ProcessAsync(IDbRequestModel requestDb);
    }
}
