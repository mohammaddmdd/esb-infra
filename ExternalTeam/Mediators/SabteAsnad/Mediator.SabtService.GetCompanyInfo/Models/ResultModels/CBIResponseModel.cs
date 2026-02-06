using Mediator.SabtService.GetCompanyInfo.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.SabtService.GetCompanyInfo.Models.ResultModels
{
    public class ResultCBIResponse
    {
        public string AccessNo { get; set; }

        internal static ResultCBIResponse Set(ResponseCBIResponse response)
        {
            if (response == null)
                return null;

            return new ResultCBIResponse()
            {
                AccessNo = response.AccessNo                
            };
        }
    }
}
