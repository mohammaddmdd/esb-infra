using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;
using System.Collections.Generic;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultCmsProductType
    {
        public long? AccountType { get; set; }

        public long? AuthorizationType { get; set; }

        public long? InitialState { get; set; }

        public string Description { get; set; }

        public long? CardNumberGenerationMode { get; set; }

        public string IssuerBankDescription { get; set; }

        public string CardPhysicalProfileDescriptionc { get; set; }

        public string CardPinProfileDescription { get; set; }

        public long? CreditCardAccountType { get; set; }

        public List<long?> ProductCodes { get; set; }

        public bool? HasPhysicalCard { get; set; }

        public long? Code { get; set; }

        public bool? ExpireDateSameCardAcc { get; set; }

        public long? CardType { get; set; }

        public long? CycleCount { get; set; }

        public long? ActiveCardAccountsMaxCount { get; set; }

        public static ResultCmsProductType Create(ResponseCmsProductType data)
        {
            if (data is null)
                return null;

            return new ResultCmsProductType()
            {
                Code = data.Code,
                AccountType = data.AccountType,
                AuthorizationType = data.AuthorizationType,
                ActiveCardAccountsMaxCount = data.ActiveCardAccountsMaxCount,
                CardNumberGenerationMode = data.CardNumberGenerationMode,
                CardPhysicalProfileDescriptionc = data.CardPhysicalProfileDesc,
                CardPinProfileDescription = data.CardPinProfileDesc,
                CardType = data.CardType,
                CreditCardAccountType = data.CreditCardAccountType,
                Description = data.Description,
                ExpireDateSameCardAcc = data.ExpireDateSameCardAcc,
                HasPhysicalCard = data.HasPhysicalCard,
                InitialState = data.InitialState,
                IssuerBankDescription = data.IssuerBankDesc,
                ProductCodes = data.ProductCodes,
                CycleCount = data.CycleCount
            };
        }
    }
}
