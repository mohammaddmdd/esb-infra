using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseCmsProductType
    {
        [JsonProperty("accountType")]
        public long? AccountType { get; set; }

        [JsonProperty("authorizationType")]
        public long? AuthorizationType { get; set; }

        [JsonProperty("initialState")]
        public long? InitialState { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("cardNumberGenerationMode")]
        public long? CardNumberGenerationMode { get; set; }

        [JsonProperty("issuerBankDesc")]
        public string IssuerBankDesc { get; set; }

        [JsonProperty("cardPhysicalProfileDesc")]
        public string CardPhysicalProfileDesc { get; set; }

        [JsonProperty("cardPinProfileDesc")]
        public string CardPinProfileDesc { get; set; }

        [JsonProperty("creditCardAccountType")]
        public long? CreditCardAccountType { get; set; }

        [JsonProperty("productCodes")]
        public List<long?> ProductCodes { get; set; }

        [JsonProperty("hasPhysicalCard")]
        public bool? HasPhysicalCard { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("expireDateSameCardAcc")]
        public bool? ExpireDateSameCardAcc { get; set; }

        [JsonProperty("cardType")]
        public long? CardType { get; set; }

        [JsonProperty("cycleCount")]
        public long? CycleCount { get; set; }

        [JsonProperty("activeCardAccountsMaxCount")]
        public long? ActiveCardAccountsMaxCount { get; set; }
    }
}
