using Mediator.SabtService.GetCompanyInfo.Models.ResultModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models
{
    public class ResultData
    {
        public ResultCBIResponse CBIResponse { get; set; }

        public ResultSSAAResponse SSAAResponse { get; set; }

        internal static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {
                CBIResponse = ResultCBIResponse.Set(response.CBIResponse),
                SSAAResponse = ResultSSAAResponse.Set(response.SSAAResponse)
            };
        }
    }
}
