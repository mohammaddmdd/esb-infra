using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;

namespace Mediator.In.Ach.TransferPaya.FindCustomerNumber.Models
{
    public interface IRequestBody { }
    public class NewPayaInputRequestModel : IRequestBody
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RecieverFullName { get; set; }

        public string SourceDepNum { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }

        public string Address { get; set; }
        public string CustomerNumber { get; set; } = "";
        public string SenderReturnDepositNumber { get; set; } = "";
        public string ShahabCode { get; set; }
        public string PostalCode { get; set; }
        public bool DepositIsAccount { get; set; } = false;
        public string CommissionDepositNumber { get; set; }
        public string BranchUsername { get; set; }
        public string BranchPassword { get; set; }



    }


    public class GetCustomerDepositInfoLight
    {
        public string DepositNumOrIban { get; set; }
    }
}
