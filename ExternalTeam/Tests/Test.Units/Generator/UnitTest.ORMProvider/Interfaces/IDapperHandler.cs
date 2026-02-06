using System.Data;
using System.Threading.Tasks;

namespace UnitTest.Interfaces
{
    public interface IDapperHandler
    {
        Task<object> RunAsync(IDbConnection connection, IDbRequestModel requestDb);
    }
}
