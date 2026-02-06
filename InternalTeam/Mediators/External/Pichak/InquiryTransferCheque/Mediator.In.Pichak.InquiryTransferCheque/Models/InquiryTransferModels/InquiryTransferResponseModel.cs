using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Pichak.InquiryTransferCheque.Models.InquiryTransferModels
{
    internal class InquiryTransferResponseModel
    {
        public class SuccessResultModel
        {
            public int RsCode { get; set; }
            public bool IsSuccess { get; set; }
            public string Message { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public List<ErrorItem> ErrorList { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public SuccessResultData ResultData { get; set; }
        }

        public class UnSuccessResultModel
        {
            public int RsCode { get; set; }
            public bool IsSuccess { get; set; }
            public string Message { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public List<ErrorItem> ErrorList { get; set; }
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public UnSuccessResultData ResultData { get; set; }

        }
        public class UnSuccessResultData
        {
            public string RequestTraceId { get; set; }
        }

        public class SuccessResultData
        {
            public string RequestTraceId { get; set; }
            public string SayadId { get; set; }
            public string BranchCode { get; set; }
            public string BankCode { get; set; }
            public int BlockStatus { get; set; }
            public long Amount { get; set; }
            public string DueDate { get; set; }
            public string Description { get; set; }
            public string SerialNo { get; set; }
            public string SeriesNo { get; set; }
            public string FromIban { get; set; }
            public string Reason { get; set; }
            public int Currency { get; set; }
            public int ChequeStatus { get; set; }
            public int ChequeType { get; set; }
            public int ChequeMedia { get; set; }
            public int GuaranteeStatus { get; set; }
            public int Locked { get; set; }
            public string GiveBack { get; set; }
            public string CurTransferDescription { get; set; }
            public string CurTransferReason { get; set; }
            public List<EsbHolder> Holders { get; set; }
            public List<EsbReceiver> Receivers { get; set; }
        }

        public class EsbHolder
        {
            public string Name { get; set; }
            public string IdCode { get; set; }
            public int IdType { get; set; }
            public int AcceptTransfer { get; set; }
            public string LastActionDate { get; set; }
        }

        public class EsbReceiver
        {
            public string Name { get; set; }
            public string IdCode { get; set; }
            public int IdType { get; set; }
            public string ShahabId { get; set; }
        }
    }
}
