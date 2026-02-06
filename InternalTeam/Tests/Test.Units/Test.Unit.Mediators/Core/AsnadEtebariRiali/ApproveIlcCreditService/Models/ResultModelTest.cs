using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.ApproveIlcCreditService.Models
{
    public interface IResponseBody { }

    public class ResultModelTest : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        public static string Create(Message message)
        {
            return new ResultModelTest
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode
            }.ToJson();
        }
    }
}
