using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.RequestBatchCreateLoanFile.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RequestNumber { get; set; }
        public List<string> ErrorMessages { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null && response.Data !=null)
                return new ResultDataModel
                {
                    RequestNumber = response.Data?.RequestNumber
                };
            else
                if(response!=null && response.Errors != null && response.Errors.Any())
                return new ResultDataModel { ErrorMessages = response.Errors };
            else return null;
        }

    }

    
}
