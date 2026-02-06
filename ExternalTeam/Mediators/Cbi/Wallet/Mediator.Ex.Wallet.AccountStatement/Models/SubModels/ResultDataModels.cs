using System.Linq;
using System.Collections.Generic;

namespace Mediator.Ex.Wallet.AccountStatement.Models.SubModels
{
    public class ResultData
    {
        public int? RecordCount { get; set; }

        public List<AccountTransInfoResult> AccountTransInfoList { get; set; }
        
        public static ResultData Set(Response response)
        { 
            if(response?.Message?.Data?.ResultSet?.Output is null) return null;

            return new ResultData
            {
                RecordCount = response.Message.Data.ResultSet.Output.RecordCount,
                AccountTransInfoList = response.Message.Data.ResultSet.Output.AccountTransInfoList?.Select(AccountTransInfoResult.Set).ToList()
            };
        }
    }
}
