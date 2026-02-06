using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models.SubModels
{
    public class ResultDataTest
    {
        public long? ActualBalance { get; set; }
        public long? HoldBalance { get; set; }
        public long? QuarterBalance { get; set; }
        public long? TotalAmount { get; set; }
        public int? AccountType { get; set; }
        public string AccountTitle { get; set; }
        public string AccountNo { get; set; }
        public static ResultDataTest Create(MessageTest response)
        {
            if (response?.Data?.ResultSet?.Output == null)
                return null;

            var outputResponse = response.Data.ResultSet.Output;
            return new ResultDataTest
            {
                AccountNo = outputResponse.AccountNo,
                AccountTitle = outputResponse.AccountTitle,
                AccountType = outputResponse.AccountType,
                ActualBalance = outputResponse.Actualbalance,
                HoldBalance = outputResponse.HoldBalance,
                QuarterBalance = outputResponse.QuarterBalance,
                TotalAmount = outputResponse.TotalAmount
            };
        }
    }
}
