using Mediator.Dgt.Pod.Medad.InquiryContract.Helpers;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Medad.InquiryContract.Models
{
    public class OutputRequest
    {
        public static Dictionary<string, string> Create(InputRequest inputRequest, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            var queryString = new Dictionary<string, string>(); 

            CommonHelper.AddOnNotNull(queryString, "customType", inputRequest.CustomType);
            CommonHelper.AddOnNotNull(queryString, "pageNumber", inputRequest.PageNumber);
            CommonHelper.AddOnNotNull(queryString, "validateAt", inputRequest.ValidateTime.ConvertPDateToGregorianDate(logger).ConvertDateTimeToMilliseconds(logger));

            return queryString;
        }
    }
}