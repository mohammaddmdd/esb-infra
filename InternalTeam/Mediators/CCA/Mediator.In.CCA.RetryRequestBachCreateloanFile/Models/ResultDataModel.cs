using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.CCA.RetryRequestBachCreateloanFile.Models
{
    public class ResultDataModel
    {
        public List<string> ErrorMessages { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null && response.Errors != null && response.Errors.Any())
                return new ResultDataModel
                {
                    ErrorMessages = response.Errors
                };
            else return null;
        }
    }
}
