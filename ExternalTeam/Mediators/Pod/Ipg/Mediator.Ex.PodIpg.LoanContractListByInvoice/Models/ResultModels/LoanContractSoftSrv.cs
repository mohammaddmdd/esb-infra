using Mediator.Ex.PodIpg.LoanContractListByInvoice.Extentions;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResultModels
{
    public class LoanContractSoftSrv
    {
        public long? Id { get; set; }
        public string Guarantor { get; set; }
        public string Name { get; set; }
        public LoanContractSoftLoanGrantorSrv Grantor { get; set; }
        public decimal? LoanGrantorCeiling { get; set; }
        public string CreationDate { get; set; }
        public string EndDate { get; set; }
        public bool? Active { get; set; }
        public string VersionNumber { get; set; }
        public decimal? CommissionRate { get; set; }
    }

    public class ParentLoanContractSoftSrv : LoanContractSoftSrv
    {
        public static ParentLoanContractSoftSrv Set(ResponseResultModels.ParentLoanContractSoftSrv parentLoan)
        {
            if (parentLoan == null)
                return null;

            return new ParentLoanContractSoftSrv()
            {
                Id = parentLoan.Id,
                Name = parentLoan.Name,
                Active = parentLoan.Active,
                CreationDate = parentLoan.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                CommissionRate = parentLoan.CommissionRate,
                EndDate = parentLoan.EndDate.ToSafeStringDateTimeWithoutDefault(),
                Grantor = LoanContractSoftLoanGrantorSrv.Set(parentLoan.Grantor),
                Guarantor = parentLoan.Guarantor,
                LoanGrantorCeiling = parentLoan.LoanGrantorCeiling,
                VersionNumber = parentLoan.VersionNumber
            };
        }
    }

    public class SubLoanContractSoftSrv : LoanContractSoftSrv
    {
        public static SubLoanContractSoftSrv Set(ResponseResultModels.SubLoanContractSoftSrv parentLoan)
        {
            if (parentLoan == null)
                return null;

            return new SubLoanContractSoftSrv()
            {
                Id = parentLoan.Id,
                Name = parentLoan.Name,
                Active = parentLoan.Active,
                CreationDate = parentLoan.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                CommissionRate = parentLoan.CommissionRate,
                EndDate = parentLoan.EndDate.ToSafeStringDateTimeWithoutDefault(),
                Grantor = LoanContractSoftLoanGrantorSrv.Set(parentLoan.Grantor),
                Guarantor = parentLoan.Guarantor,
                LoanGrantorCeiling = parentLoan.LoanGrantorCeiling,
                VersionNumber = parentLoan.VersionNumber
            };
        }
    }
}