using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    #region Response
  
    public class ResponseResultData
    {
        public string No { get; set; }
        public CompanyResult TheCCompany { get; set; }
    }

    //public class ResponseUnSuccessResultData 
    //{
    //    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    //    public string No { get; set; }

    //}
    #endregion

    #region Result
   
    public class SuccessResultData 
    {
        public string TraceId { get; set; }
        public string No { get; set; }
        public CompanyResult TheCCompany { get; set; }

        public static SuccessResultData Create(ResponseResultData response)
        {
            if(response is null)
                return null;

            return new SuccessResultData
            {
                TraceId = null,
                No = response.No,
                TheCCompany = response.TheCCompany,
            };
        }

    }

    public class UnSuccessResultData 
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string No { get; set; }
        public string TraceId { get; set; }

        public static UnSuccessResultData Create(ResponseResultData response)
        {
            if (response is null)
                return null;

            return new UnSuccessResultData
            {
                TraceId = null,
                No = response.No,
            };
        }
    }
    #endregion
}
