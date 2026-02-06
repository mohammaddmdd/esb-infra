using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.GetChequeBeneficiaries.Models
{
    public class ResultDataModel
    {
        public List<ChequeBeneficiary> ChequeBeneficiaries { get; set; }

        public static ResultDataModel Set(ResponseModel response)
        {
            return response == null ? null : new ResultDataModel()
            {
                ChequeBeneficiaries = response.ChequeBeneficiaries?.Select(x => new ChequeBeneficiary()
                {
                    NationalCode = x.NationalCode,
                    CustomerType = x.CustomerType,
                    FirstName = x.Name,
                    LastName = x.LastName
                }).ToList()
            };
        }
    }

    public class ChequeBeneficiary
    {
        public string NationalCode { get; set; }
        public string CustomerType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}


