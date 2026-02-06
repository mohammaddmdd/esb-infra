using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetAllIsicEconomicalSectionsByLoanTypeAndEconomicalSection.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {


        public string LoanTypeCode { get; set; }

        public string EconomicalSectionCode { get; set; }

    }
}
