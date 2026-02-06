using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;

namespace Mediator.Pichak.LockCheque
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

        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string HolderIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(0,1)=>1194")]        
        public int BounceCheque { get; set; }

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
        public List<Beneficiary> Holders { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Beneficiary ChequeCarrier { get; set; }

        internal void ValidateRequest()
        {
            var errorList = new List<ErrorItem>();

            if (!PersianDateTimeHelper.TryParse(RequestDate.PadRight(17, '0'), out _))
                errorList.Add(new ErrorItem { Code = 1194, ParamName = "RequestDate", ParamPath = "RequestDate" });

            if (!Holders.Any())
                errorList.Add(new ErrorItem { Code = 1313, ParamName = "Holders", ParamPath = "Holders" });

            //if (CashingAmount >= dispatcherMessage.ApiOptions["PichakIbanRequiredAmount"]?.Replace(",", "").ToSafeLong() &&
            //    string.IsNullOrWhiteSpace(HolderIban))
            //    errorList.Add(new ErrorItem { Code = 1313, ParamName = "HolderIban", ParamPath = "HolderIban" });

            if (errorList.Any())
                throw new MediatorException("RequestInvalid", 1038, errorList);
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
                holderIban = HolderIban,
                bounceCheque = BounceCheque,
                requestDate = RequestDate,
                cashierBankCode = CashierBankCode,
                cashierBranchCode = CashierBranchCode,
                holders = Holders.Select(h => new
                {
                    shahabId = h.ShahabId,
                    idCode = h.IdCode,
                    idType = h.IdType
                }),
                chequeCarrier = new
                {
                    shahabId = ChequeCarrier.ShahabId,
                    idCode = ChequeCarrier.IdCode,
                    idType = ChequeCarrier.IdType
                }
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
    }
}
