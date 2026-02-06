using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetLastStatusOfBouncedCheque.Models.SubModels
{
    public class DataInput
    {        
        [JsonProperty("ChequeId")]
        public long? ChequeId { get; set; }
       
        [JsonProperty("Amount")]
        public decimal? Amount { get; set; }
        
        [JsonProperty("BouncedDate")]
        public string BouncedDate { get; set; }
        
        [JsonProperty("OrganizationId")]
        public long? OrganizationId { get; set; }

        [JsonProperty("OrganizationName")]
        public string OrganizationName { get; set; }
        
        [JsonProperty("ClearedDate")]
        public string ClearedDate { get; set; }
        
        [JsonProperty("DeadLineDate")]
        public string DeadLineDate { get; set; }
        
        [JsonProperty("AccountingDate")]
        public string AccountingDate { get; set; }
    }

    public class DataOutput
    {
        public long? ChequeId { get; set; }

        public decimal? Amount { get; set; }

        public string BouncedDate { get; set; }

        public long? OrganizationId { get; set; }

        public string OrganizationName { get; set; }

        public string ClearedDate { get; set; }

        public string DeadLineDate { get; set; }

        public string AccountingDate { get; set; }

        public static DataOutput Create(DataInput response)
        {
            if (response == null) return null;

            return new DataOutput
            {
                AccountingDate = response.AccountingDate,
                Amount = response.Amount,
                BouncedDate = response.BouncedDate,
                ChequeId = response.ChequeId,
                OrganizationId = response.OrganizationId,
                ClearedDate = response.ClearedDate,
                DeadLineDate = response.DeadLineDate,
                OrganizationName = response.OrganizationName                
            };
        }
    }
}
