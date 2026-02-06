using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels
{
    public class TransferInputRequest
    {
        [Description("شناسه صیاد چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [Description("مشخصات صاحب چک")]
        [JsonProperty(Required = Required.Always)]
        public HolderInputRequest Holder { get; set; }

        [Description("لیست دریافت کنندگان چک")]
        public List<ReceiverInputRequest> Receivers { get; set; }

        [Description("لیست امضاکنندگان چک")]
        [JsonProperty(Required = Required.Always)]
        public List<ChequeSignerInputRequest> Signers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AcceptTransfer { get; set; }

        [Description("شرح انتقال چک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:250)=>1114")]
        public string Description { get; set; }

        public int? GiveBack { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(4:4)=>1114")]
        public string Reason { get; set; }

        [Description("شماره شبا حساب مقصد")]
        [JsonConverter(typeof(ESBJsonConverter), "Length(26:26)=>1114")]
        public string ToIban { get; set; }
    }

    public class TransferOutputRequest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("holder")]
        public HolderOutputRequest Holder { get; set; }

        [JsonProperty("receivers")]
        public List<ReceiverOutputRequest> Receivers { get; set; }

        [JsonProperty("signers")]
        public List<ChequeSignerOutputRequest> Signers { get; set; }

        [JsonProperty("acceptTransfer")]
        public int AcceptTransfer { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("giveBack")]
        public int? GiveBack { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("toIban")]
        public string ToIban { get; set; }

        public static TransferOutputRequest Create(TransferInputRequest transfer, List<ReceiverOutputRequest> receivers, List<ChequeSignerOutputRequest> signers)
        {
            if (transfer == null)
                return null;
            return new TransferOutputRequest
            {
                AcceptTransfer = transfer.AcceptTransfer,
                Description = transfer.Description,
                GiveBack = transfer.GiveBack,
                Holder = HolderOutputRequest.Create(transfer.Holder),
                Receivers = receivers,
                Reason = transfer.Reason,
                SayadId = transfer.SayadId,
                Signers = signers,
                ToIban = transfer.ToIban
            };
        }
    }
}
