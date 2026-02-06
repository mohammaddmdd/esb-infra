using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.BillCharge.TransactionDetails.Models
{
    public class ResultDataModel
    {
        public string Guid { get; set; }
        public string OrigRSCode { get; set; }
        public string ReverseState { get; set; }
        public string TraceNo { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PAN { get; set; }
        public string TransactionState { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TerminalType { get; set; }
        public string OrigGuid { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Amount { get; set; }
        public string ReceivedDt { get; set; }
        public string ReferenceNo { get; set; }
        public string FeeAmount { get; set; }

        public static async Task<ResultDataModel> Create(ResponseModel response, IRequestManager requestManager)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                Guid = response.Guid,
                Amount = response.Amount,
                PAN = response.CardPan,
                ReceivedDt = response.ReceivedDt,
                ReferenceNo = response.RRN,
                OrigGuid = response.OrigGuid,
                OrigRSCode = (await requestManager.GetThirdPartyResultMessages("BillCharge", response.OrigRSCode)).RsCode.ToSafeString(),
                ReverseState = response.ReverseState,
                TraceNo = response.SAN,
                TerminalType = response.TerminalType,
                TransactionState = response.TransactionState,
                FeeAmount = response.FeeAmount.DoubleToNonExponential().ToString()
            };
        }
    }
}