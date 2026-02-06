using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SearchNewProof.Models
{
    public class CustomerInformationResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string CustomerNumber { get; set; }

    }
}
