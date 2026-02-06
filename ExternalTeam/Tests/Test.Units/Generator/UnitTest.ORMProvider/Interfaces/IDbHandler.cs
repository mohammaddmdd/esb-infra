using System.Threading.Tasks;

namespace UnitTest.Interfaces
{
    public interface IDbHandler
    {
        Task<object> ProcessAsync(IDbRequestModel requestDb);
    }
}
