using Newtonsoft.Json;

namespace Mediator.Ex.Edgham.SepahBilan.Models
{
    public class InputBilan
    {
        public string BilanCode { get; set; }

        public string Amount { get; set; }

        public string Arz { get; set; }
    }

    public class OutputBilan
    {
        [JsonProperty("bilanCode")]
        public string BilanCode { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("arz")]
        public string Arz { get; set; }

        internal static OutputBilan Set(InputBilan model)
        {
            if (model == null)
                return null;

            return new OutputBilan
            {
                BilanCode = model.BilanCode,
                Amount = model.Amount,
                Arz = model.Arz
            };
        }
    }

    public class ResponseBilan
    {
        [JsonProperty("bilanCode")]
        public long BilanCode { get; set; }

        [JsonProperty("amount")]
        public long Amount { get; set; }

        [JsonProperty("arz")]
        public string Arz { get; set; }
    }

    public class BilanResult
    {
        public int BankCode { get; set; }
        public string BilanCode { get; set; }
        public string Amount { get; set; }
        public string Arz { get; set; }

        internal static BilanResult Set(ResponseBilan responseBilan, int bankCode)
        {
            if (responseBilan == null)
                return null;

            return new BilanResult
            {
                BankCode = bankCode,
                BilanCode = responseBilan.BilanCode.ToString(),
                Amount = responseBilan.Amount.ToString(),
                Arz = responseBilan.Arz
            };
        }
    }
}
