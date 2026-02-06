
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models.SubModels
{
    public class ResultData
    {
        public string RequestDateTime { get; set; }

        public string RequestInfo { get; set; }

        public bool? ReturnValue { get; set; }

        public BlockedAccountsResult BlockedAccounts { get; set; }

        public static ResultData Set(GetBlockedAccountsByIdChequeResult response)
        {
            if (response == null) return null;

            return new ResultData
            {
                RequestDateTime = new PersianDateTimeHelper(response.RequestDateTime).ToString("yyyy/MM/dd HH:mm:ss.fff"),
                RequestInfo = response.RequestInfo,
                ReturnValue = response.ReturnValue,
                BlockedAccounts = BlockedAccountsResult.Set(response.BlockedAccounts),
            };
        }
    }
}
