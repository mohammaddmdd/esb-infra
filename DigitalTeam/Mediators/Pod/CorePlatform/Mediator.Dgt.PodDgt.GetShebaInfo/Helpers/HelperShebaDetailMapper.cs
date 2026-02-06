using Mediator.Dgt.PodDgt.GetShebaInfo.Models;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.GetShebaInfo.Helpers
{
    public class HelperShebaDetailMapper
    {
        public static string MapStatus(Response data, List<string> errorCodes)
        {
            string status;
            if (data.HasError.GetValueOrDefault(true))
            {
                if (errorCodes.Contains(data.ErrorCode))                
                    status = "07";                
                else                
                    status = "06";                
            }
            else
            {
                status = data.Result.AccountStatusCode switch
                {
                    "ACCOUNT_ACTIVE" => "02",
                    "ACCOUNT_BLOCKED" => "04",
                    "ACCOUNT_WITHDRAW_BLOCKED" => "03",
                    _ => "06",
                };
            }
            return status;
        }

        public static string MapStatusCode(Response data, List<string> errorCodes)
        {
            string statusCode = string.Empty;

            if (data.HasError.GetValueOrDefault(true))
            {
                //errorCodes if 226  means  sheba NotFound
                if (errorCodes.Contains(data.ErrorCode))                
                    statusCode = "SHEBA_NOT_EXISTS";                
                else                
                    statusCode = "INTERNAL_ERROR";                
            }
            return statusCode;
        }
    }
}
