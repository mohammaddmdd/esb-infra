using Mediator.SabtService.GetCompanyInfo.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models.ResultModels
{
    public class ResultTheReceiveUnit
    {
        public string Code { get; set; }

        public string State { get; set; }

        public string UnitName { get; set; }

        internal static ResultTheReceiveUnit Set(ResponseTheReceiveUnit response)
        {
            if (response == null)
                return null;

            return new ResultTheReceiveUnit()
            {
                Code = response.Code,
                State = response.State,
                UnitName = response.UnitName
            };
        }
    }
}
