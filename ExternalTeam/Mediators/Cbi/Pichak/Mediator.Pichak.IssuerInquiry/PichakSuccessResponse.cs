using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Linq;

namespace Mediator.Pichak.IssuerInquiry
{
    public class PichakIssuerInquiryResult
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }
        [JsonProperty("serialNo")]
        public string SerialNo { get; set; }
        [JsonProperty("seriesNo")]
        public string SeriesNo { get; set; }
        [JsonProperty("fromIban")]
        public string FromIban { get; set; }
        [JsonProperty("reason")]
        public string Reason { get; set; }
        [JsonProperty("amount")]
        public string Amount { get; set; }
        [JsonProperty("dueDate")]
        public string DueDate { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("bankCode")]
        public string BankCode { get; set; }
        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }
        [JsonProperty("currency")]
        public string Currency { get; set; }
        [JsonProperty("chequeType")]
        public int ChequeType { get; set; }
        [JsonProperty("chequeMedia")]
        public int ChequeMedia { get; set; }
        [JsonProperty("chequeStatus")]
        public int ChequeStatus { get; set; }
        [JsonProperty("guaranteeStatus")]
        public int GuaranteeStatus { get; set; }
        [JsonProperty("blockStatus")]
        public int BlockStatus { get; set; }
        [JsonProperty("locked")]
        public int Locked { get; set; }
        [JsonProperty("issueDate")]
        public string IssueDate { get; set; }
        [JsonProperty("receivers")]
        public List<Receiver> Receivers { get; set; }

        internal string CreateResponse(Message message, string traceId)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ErrorList = (object)null,
                ResultData = new
                {
                    SayadId,
                    SerialNo,
                    SeriesNo,
                    FromIban,
                    Reason,
                    Amount,
                    DueDate,
                    Description,
                    BankCode,
                    BranchCode,
                    Currency,
                    ChequeType,
                    ChequeMedia,
                    ChequeStatus,
                    GuaranteeStatus,
                    BlockStatus,
                    Locked,
                    Receivers = Receivers?.Select(r => new
                    {
                        r.Name,
                        r.ShahabId,
                        r.IdCode,
                        r.IdType
                    }),
                    IssueDate,
                    RequestTraceId = traceId
                }
            }.ToJson();
        }
    }

    public class Receiver
    {
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }
        [JsonProperty("idCode")]
        public string IdCode { get; set; }
        [JsonProperty("idType")]
        public int IdType { get; set; }
    }
}
