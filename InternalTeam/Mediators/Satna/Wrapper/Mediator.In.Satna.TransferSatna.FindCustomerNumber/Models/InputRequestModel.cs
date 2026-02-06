using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.In.Satna.TransferSatna.FindCustomerNumber.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {

        public string SenderNameOrCompanyType { get; set; }
        public string SenderFamilyNameOrCompanyName { get; set; }
        public string SenderShahabCode { get; set; }
        public string SenderPostalCode { get; set; }
        public string SenderNationalCode { get; set; }
        public string SenderCustomerNumber { get; set; } = "";
        public string SourceDepNum { get; set; }
        public string SenderReturnDepositNumber { get; set; } = "";
    }

    public class GetCustomerDepositInfoLight
    {
        public string DepositNumOrIban { get; set; }
    }
}
