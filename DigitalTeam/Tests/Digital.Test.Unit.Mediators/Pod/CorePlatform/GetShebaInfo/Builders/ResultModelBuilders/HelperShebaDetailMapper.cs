using Mediator.Dgt.PodDgt.GetShebaInfo.Models;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.GetShebaInfo.Builders.ResultModelBuilders
{
    public class HelperShebaDetailMapper
    {
        public static string MapStatus(Response data, List<string> errorCodes)
        {
            string status = string.Empty;
            if (data.HasError.GetValueOrDefault(true))
            {
                if (errorCodes.Contains(data.ErrorCode))
                {
                    status = "07";
                }
                else
                {
                    status = "06";
                }
            }
            else
            {
                switch (data.Result.AccountStatusCode)
                {
                    case "ACCOUNT_ACTIVE":
                        status = "02";
                        break;
                    case "ACCOUNT_BLOCKED":
                        status = "04";
                        break;

                    case "ACCOUNT_WITHDRAW_BLOCKED":
                        status = "03";
                        break;

                    default:
                        status = "06";
                        break;
                }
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
                {
                    statusCode = "SHEBA_NOT_EXISTS";
                }
                else
                {
                    statusCode = "INTERNAL_ERROR";
                }
            }
            return statusCode;
        }
    }
}