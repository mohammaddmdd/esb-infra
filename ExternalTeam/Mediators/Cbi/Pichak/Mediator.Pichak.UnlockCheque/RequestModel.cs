using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Pichak.UnlockCheque
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Beneficiary> Holders { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Beneficiary ChequeCarrier { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(14:14)=>1114")]
        public string RequestDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(2:2)=>1114")]
        public string CashierBankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(7:7)=>1114")]
        public string CashierBranchCode { get; set; }

        internal void ValidateRequest()
        {
            var errorList = new List<ErrorItem>();

            if (!PersianDateTimeHelper.TryParse(RequestDate.PadRight(17, '0'), out _))
                errorList.Add(new ErrorItem() { Code = 1194, ParamName = "RequestDate", ParamPath = "RequestDate" });

            if (!Holders.Any())
                errorList.Add(new ErrorItem() { Code = 1313, ParamName = "Holders", ParamPath = "Holders" });

            if (errorList.Any())
                throw new MediatorException("RequestInvalid", 1038, errorList);
        }

        internal string SetPichakRequest()
        {
            return new
            {
                sayadId = SayadId,
                requestDate = RequestDate,
                cashierBankCode = CashierBankCode,
                cashierBranchCode = CashierBranchCode,
                holders = Holders.Select(h => h.SetPichakModel()),
                chequeCarrier = ChequeCarrier.SetPichakModel()
            }.ToJson();
        }
    }

    public class Beneficiary
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }

        internal dynamic SetPichakModel()
        {
            return new
            {
                shahabId = ShahabId,
                idCode = IdCode,
                idType = IdType
            };
        }
    }
}
