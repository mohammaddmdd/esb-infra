using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultDebtorProfile
    {
        public string Description { get; set; }

        public long? DisableCycleCount { get; set; }

        public long? DisableCycleType { get; set; }

        public long? BlockCycleCount { get; set; }

        public long? BlockCycleType { get; set; }

        public bool? Reactivation { get; set; }

        public long? MaxBlockCount { get; set; }

        public long? UserReactivationType { get; set; }

        public long? AuthUnblockCycleCount { get; set; }

        public long? AuthUnblockCycleType { get; set; }

        public long? AuthSettledCycleCount { get; set; }

        public long? AuthSettledCycleType { get; set; }

        public bool? ImmediateUnblock { get; set; }

        public long? Code { get; set; }

        public string DebtLimitFormula { get; set; }

        public static ResultDebtorProfile Create(ResponseDebtorProfile data)
        {
            if (data is null)
                return null;

            return new ResultDebtorProfile()
            {
                AuthSettledCycleCount = data.AuthSettledCycleCount,
                AuthSettledCycleType = data.AuthSettledCycleType,
                AuthUnblockCycleCount = data.AuthUnblockCycleCount,
                AuthUnblockCycleType = data.AuthUnblockCycleType,
                BlockCycleCount = data.BlockCycleCount,
                BlockCycleType = data.BlockCycleType,
                Code = data.Code,
                DebtLimitFormula = data.DebtLimitFormulaStr,
                Description = data.Desc,
                DisableCycleCount = data.DisableCycleCount,
                DisableCycleType = data.DisableCycleType,
                ImmediateUnblock = data.ImmediateUnblock,
                MaxBlockCount = data.MaxBlockCount,
                Reactivation = data.Reactivation,
                UserReactivationType = data.UserReactivationType
            };
        }
    }
}
