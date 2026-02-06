using Mediator.Ex.PodIpg.LoanPlanList.Extentions;
using Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResultModels
{   
    public class LoanContractSoftSrvResult
    {
        public long? Id { get; set; }

        public string Guarantor { get; set; }

        public string Name { get; set; }

        public LoanGrantorSrvResult Grantor { get; set; }

        public long? LoanGrantorCeiling { get; set; }

        public string CreationDate { get; set; }

        public string EndDate { get; set; }

        public bool? Active { get; set; }

        public string VersionNumber { get; set; }

        public decimal? CommissionRate { get; set; }

        public static LoanContractSoftSrvResult Set(LoanContractSoftSrv response)
        {
            if (response == null)
                return null;

            return new LoanContractSoftSrvResult
            {
                Id = response.Id,
                Guarantor = response.Guarantor,
                Name = response.Name,
                Grantor = LoanGrantorSrvResult.Set(response.Grantor),
                LoanGrantorCeiling = response.LoanGrantorCeiling,
                CreationDate = response.CreationDate.ToSafeStringDateTimeWithoutDefault(),
                EndDate = response.EndDate.ToSafeStringDateTimeWithoutDefault(),
                Active = response.Active,
                VersionNumber = response.VersionNumber,
                CommissionRate = response.CommissionRate
            };
        }
    }
}
