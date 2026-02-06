using System.Threading.Tasks;

namespace Mediator.IPG.Models.Interfaces
{
    public interface ISwitchActionStrategy
    {
        Task<string> CreateRequest(string strInputRequest);
        Task<string> CreateResponse(string strResponse);
    }

    public interface IRequestBody { }

    public interface IResponseBody
    {
        bool IsSuccess { get; set; }

        int RsCode { get; set; }

        string Message { get; set; }
    }
}
