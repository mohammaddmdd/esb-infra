using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text;
using System;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels
{
    public class ResultData
    {
        public string ResultMessage { get; set; }

        public string No { get; set; }

        public TheCCompanyResult TheCCompany { get; set; }

        public static ResultData Create(TheCCompanyResponse company, string resultMessage = null, string number = null)
        {
            if (company is null && string.IsNullOrWhiteSpace(number))
                return null;

            return new ResultData
            {
                ResultMessage = resultMessage,
                No = number,
                TheCCompany = TheCCompanyResult.Set(company)
            };

        }
    }
}
