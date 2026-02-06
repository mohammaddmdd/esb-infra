using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.In.Edgham.OpenContractsInquiry.Models
{
    public class RequestModel : CoreEdghamRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(REAL,LEGAL,FOREIGNERS);NonEmptyString=>2941")]
        public string CustomerType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(SEPAH,ANSAR,KOWSAR,MEHR_E_EGHTESAD,GHAVAMIN,HEKMAT_E_IRANIAN,SEPAH_DOTIN);NonEmptyString=>2941")]
        public string BankName { get; set; }
        internal static string Set(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            return new
            {
                uid = requestModel.UID,
                nationalCode = requestModel.NationalCode,
                customerType = requestModel.CustomerType,
                bankName = requestModel.BankName,
                userName = dispatcherMessage.ApiOptions["EdghamUserName"],
                personnelCode = dispatcherMessage.ApiOptions["EdghamPersonnelCode"],
                userBankName = dispatcherMessage.ApiOptions["EdghamUserBankName"],
                branchCode = dispatcherMessage.ApiOptions["EdghamBranchCode"],
                ipAddress = dispatcherMessage.ApiOptions["EdghamIpAddress"],

            }.ToJson();
        }
    }
}
