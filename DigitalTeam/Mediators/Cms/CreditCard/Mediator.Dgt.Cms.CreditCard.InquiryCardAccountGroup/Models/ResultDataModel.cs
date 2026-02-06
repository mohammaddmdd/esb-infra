using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models
{
    public class ResultData
    {
        public string Name { get; set; }

        public long? Code { get; set; }

        public long? ParentCardAccountGroupCode { get; set; }

        public long? CardAccCycleStartType { get; set; }

        public bool? IsActive { get; set; }

        public bool? ForRegisterCardAccReqSvc { get; set; }

        public string ContractTypes { get; set; }

        public ResultCmsProductType CmsProductType { get; set; }

        public ResultInterestProfile InterestProfile { get; set; }

        public ResultDebtorProfile DebtorProfile { get; set; }

        public ResultCreditProfile CreditProfile { get; set; }

        public ResultFeeProfile FeeProfile { get; set; }

        public ResultPaymentProfile PaymentProfile { get; set; }

        public ResultSupportDepositProfile SupportDepositProfile { get; set; }

        public static ResultData Create(Response data)
        {
            if (data is null)
                return null;

            return new ResultData()
            {
                Name = data.Name,
                Code = data.Code,
                IsActive = data.IsActive,
                ParentCardAccountGroupCode = data.ParentCardAccountGroupCode,
                ForRegisterCardAccReqSvc = data.ForRegisterCardAccReqSvc,
                CardAccCycleStartType = data.CardAccCycleStartType,
                ContractTypes = data.ContractTypes,
                CmsProductType = ResultCmsProductType.Create(data.CmsProductType),
                CreditProfile = ResultCreditProfile.Create(data.CreditProfile),
                DebtorProfile = ResultDebtorProfile.Create(data.DebtorProfile),
                FeeProfile = ResultFeeProfile.Create(data.FeeProfileValueObject),
                InterestProfile = ResultInterestProfile.Create(data.InterestProfile),
                PaymentProfile = ResultPaymentProfile.Create(data.PaymentProfileValueObject),
                SupportDepositProfile = ResultSupportDepositProfile.Create(data.SupportDepositProfile)
            };
        }
    }
}
