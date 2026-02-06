using Mediator.SabtService.GetCompanyInfo.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models.ResultModels
{
    public class ResultSSAAResponse
    {
        public string AccessNo { get; set; }

        public string FinalAcceptanceDate { get; set; }

        public string Name { get; set; }

        public ResultTheReceiveUnit TheReceiveUnit { get; set; }

        public ResultTheCICompanyType TheCICompanyType { get; set; }

        internal static ResultSSAAResponse Set(ResponseSSAAResponse response)
        {
            if (response == null)
                return null;

            return new ResultSSAAResponse()
            {
                AccessNo = response.AccessNo,
                FinalAcceptanceDate = response.FinalAcceptanceDate,
                Name = response.Name,
                TheCICompanyType = ResultTheCICompanyType.Set(response.TheCICompanyType),
                TheReceiveUnit = ResultTheReceiveUnit.Set(response.TheReceiveUnit)
            };
        }
    }
}
