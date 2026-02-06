namespace Mediator.Ex.Wallet.AccountBalance.Models.SubModels
{
    public class ResultData
    {
        public ulong? ActualBalance { get; set; }
        public ulong? HoldBalance { get; set; }
        public ulong? QuarterBalance { get; set; }
        public ulong? TotalAmount { get; set; }
        public int? AccountType { get; set; }
        public string AccountTitle { get; set; }
        public string AccountNo { get; set; }
        public long? AvailableBalance { get; set; }

        public static ResultData Create(MessageResponse response)
        {
            if (response?.Data?.ResultSet?.Output is null)
                return null;

            var outputResponse = response.Data.ResultSet.Output;
            return new ResultData
            {
                AccountNo = outputResponse.AccountNo,
                AccountTitle = outputResponse.AccountTitle,
                AccountType = outputResponse.AccountType,
                ActualBalance = outputResponse.Actualbalance,
                AvailableBalance = outputResponse.AvailableBalance,
                HoldBalance = outputResponse.HoldBalance,
                QuarterBalance = outputResponse.QuarterBalance,
                TotalAmount = outputResponse.TotalAmount
            };
        }
    }
}
