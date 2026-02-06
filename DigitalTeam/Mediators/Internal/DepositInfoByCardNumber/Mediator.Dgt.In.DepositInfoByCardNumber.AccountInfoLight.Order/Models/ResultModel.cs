using Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Order.Models.ResultModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.In.DepositInfoByCardNumber.AccountInfoLight.Order.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }
        
        public string Message { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerFullName { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CardState { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MainAccountNumber { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string AccountType { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string NationalCode { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Address { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Mobile { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string CardType { get; set; }
        
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultSubAccountNumber> SubAccountNumbers { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }
    }
}
