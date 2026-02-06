using System.Threading.Tasks;

namespace UnitTest.Interfaces
{
    public interface IDataBaseEngineHandler
    {
        Task<object> ComputeAsync(IDbRequestModel requestDb);
    }
}
