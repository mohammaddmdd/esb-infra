using Newtonsoft.Json;

namespace Mediator.Ex.Bpi.Insurance.GetPremiumInfo.Models
{  
    public class OutputRequest
    {
        [JsonProperty("tarikhVosool")]
        public long TarikhVosool { get; set; }

        [JsonProperty("mablagh")]
        public decimal Mablagh { get; set; }

        [JsonProperty("shenasehGhabz")]
        public string ShenasehGhabz { get; set; }

        [JsonProperty("shenasehPardakht")]
        public string ShenasehPardakht { get; set; }

        [JsonProperty("shomarehPeygiri")]
        public string ShomarehPeygiri { get; set; }

        [JsonProperty("shomarehHesab")]
        public string ShomarehHesab { get; set; }

        [JsonProperty("shomarehTerminal")]
        public string ShomarehTerminal { get; set; }

        [JsonProperty("codeShobeh")]
        public string CodeShobeh { get; set; }

        [JsonProperty("sharh")]
        public string Sharh { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;

            return new OutputRequest
            {
                TarikhVosool=input.ReceivedDate,
                Mablagh=input.Amount,
                CodeShobeh=input.BranchCode,
                Sharh=input.Comment,
                ShenasehGhabz=input.BillId,
                ShenasehPardakht=input.PaymentId,
                ShomarehHesab=input.AccountNumber,
                ShomarehPeygiri=input.TrackingNumber,
                ShomarehTerminal=input.TerminalNumber,               
            };
        }
    }
}
