using System.Data;
using System.Threading.Tasks;

namespace Simulator.Shared.Interfaces
{
    public interface IDapperHandler
    {
        Task<object> RunAsync(IDbConnection connection, IDbRequestModel requestDb);
    }
}
