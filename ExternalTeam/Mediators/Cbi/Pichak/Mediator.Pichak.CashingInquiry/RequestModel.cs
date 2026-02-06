using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.CashingInquiry
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:20)=>1114")]
        public string SerialNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(26:26)=>1114")]
        public string FromIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:16)=>1194")]
        public long CashingAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1194")]
        public string CashingDueDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int ChequeType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(1:1)=>1194")]
        public int ChequeMedia { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(14:14)=>1114")]
        public string RequestDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(2:2)=>1114")]
        public string CashierBankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(7:7)=>1114")]
        public string CashierBranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Holder> Holders { get; set; }

        internal void ValidateRequest()
        {
            var errorList = new List<ErrorItem>();

            if (!PersianDateTimeHelper.TryParse(RequestDate.PadRight(17, '0'), out _))
                errorList.Add(new ErrorItem() { Code = 1194, ParamName = "RequestDate", ParamPath = "RequestDate" });

            if (!Holders.Any())
                errorList.Add(new ErrorItem() { Code = 1313, ParamName = "Holders", ParamPath = "Holders" });

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }

        internal string SetPichakRequest()
        {
            return new
            {
                sayadId = SayadId,
                serialNo = SerialNo,
                fromIban = FromIban,
                cashingAmount = CashingAmount,
                cashingDueDate = CashingDueDate,
                chequeType = ChequeType,
                chequeMedia = ChequeMedia,
                requestDate = RequestDate,
                cashierBankCode = CashierBankCode,
                cashierBranchCode = CashierBranchCode,
                holders = Holders.Select(h => new
                {
                    shahabId = h.ShahabId,
                    idCode = h.IdCode,
                    idType = h.IdType
                }),
            }.ToJson();
        }
    }
    public class Holder
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }
    }
}
