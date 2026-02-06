using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Models.SubModels
{
    public class DetailResponse
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("cd")]
        public string CreateDate { get; set; }

        [JsonProperty("st")]
        public string State { get; set; }

        public string TransactionCode { get; set; }

        public string DocumentNumber { get; set; }

        public long IdentityNumber { get; set; }

        [JsonProperty("msg")]
        public List<MessageResponse> Message { get; set; }
    }

    public class DetailResult
    {
        public long Id { get; set; }
        public long IdentityNumber { get; set; }

        public string CreateDate { get; set; }

        public string State { get; set; }

        public string TransactionCode { get; set; }

        public string DocumentNumber { get; set; }

        public List<MessageResult> Message { get; set; }        

        public static DetailResult Create(DetailResponse detailResponse)
        {
            if (detailResponse is null)
                return null;
            return new DetailResult
            {
                CreateDate = detailResponse.CreateDate,
                Id = detailResponse.Id,
                IdentityNumber = detailResponse.Id,
                State = detailResponse.State,
                TransactionCode = detailResponse.TransactionCode,
                DocumentNumber = detailResponse.DocumentNumber,
                Message = detailResponse.Message != null && detailResponse.Message.Any() ? detailResponse.Message.Select(MessageResult.Create).ToList() : null                
            };
        }
    }
}
