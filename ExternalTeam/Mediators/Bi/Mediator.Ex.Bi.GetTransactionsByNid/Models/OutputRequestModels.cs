using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.Ex.Bi.GetTransactionsByNid.Models
{
    public class OutputRequest
    {        
        public static Dictionary<string, string> Set(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { "V_FromDate" , inputRequest.FromDate },
                { "V_ToDate" , inputRequest.ToDate },
                { "V_Input" , inputRequest.NationalCode },
            };

            return dictionary;
        }

        public static Dictionary<string, string> SetWithPagination(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            var dictionary = new Dictionary<string, string>()
            {
                { "V_FromDate" , inputRequest.FromDate },
                { "V_ToDate" , inputRequest.ToDate },
                { "V_Input" , inputRequest.NationalCode },
                { "V_PageSize" , inputRequest.PageSize.ToSafeString() },
                { "V_PageIndex" , inputRequest.PageIndex.ToSafeString() },
            };

            return dictionary;
        }
    }
}
