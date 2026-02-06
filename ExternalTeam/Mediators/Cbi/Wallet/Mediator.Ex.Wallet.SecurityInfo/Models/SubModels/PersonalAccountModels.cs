using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.SecurityInfo.Models.SubModels
{
    public class PersonalAccountResponse
    {
        [JsonProperty("accountNo")]
        public string AccountNo { get; set; }

        [JsonProperty("accountTitle")]
        public string AccountTitle { get; set; }

        [JsonProperty("accountType")]
        public int? AccountType { get; set; }

        [JsonProperty("accountTypeName")]
        public string AccountTypeName { get; set; }
        
        [JsonProperty("status")]
        public int? Status { get; set; }
    }
    public class PersonalAccountResult
    {
        public string AccountNo { get; set; }
        public string AccountTitle { get; set; }
        public int? AccountType { get; set; }
        public string AccountTypeName { get; set; }
        public int? Status { get; set; }

        public static PersonalAccountResult Create(PersonalAccountResponse personalAccount)
        {
            if (personalAccount is null)
                return null;
            return new PersonalAccountResult
            {
                AccountNo = personalAccount.AccountNo,
                AccountTitle = personalAccount.AccountTitle,
                AccountType = personalAccount.AccountType,
                AccountTypeName = personalAccount.AccountTypeName,
                Status = personalAccount.Status,
            };
        }
    }
}
