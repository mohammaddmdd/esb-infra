using Mediator.SabtService.GetCompanyInfo.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models.ResultModels
{
    public class ResultTheCICompanyType
    {
        public string Code { get; set; }

        public string State { get; set; }

        public string Title { get; set; }

        internal static ResultTheCICompanyType Set(ResponseTheCICompanyType response)
        {
            if (response == null)
                return null;

            return new ResultTheCICompanyType()
            {
                Code = response.Code,
                State = response.State,
                Title = response.Title
            };
        }
    }
}
