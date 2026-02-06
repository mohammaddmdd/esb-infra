namespace Mediator.Ex.IranianRanking.GetPersonFinancialPenaltiesData.Models.SubModels
{
    public class ResultData
    {
        public string NationalCode { get; set; }

        public string AccountingDate { get; set; }

        public long? InsolvencyCount { get; set; }

        public long? BunkruptcyCount { get; set; }

        public long? InsolvencySumPenalty { get; set; }

        public long? SumExecuteSumPenaltyAmount { get; set; }

        public long? SumNotExecuteCount { get; set; }

        public long? SumNotExecuteSumPenaltyAmount { get; set; }

        public long? SumExecuteCount { get; set; }

        public string ErrorCode { get; set; }

        public string ErrorDescription { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Data is null)
                return null;

            return new ResultData
            {
                AccountingDate = response.Data.AccountingDate,
                BunkruptcyCount = response.Data.BunkruptcyCount,
                ErrorCode = response.Data.ErrorCode,
                ErrorDescription = response.Data.ErrorDescription,
                InsolvencyCount = response.Data.InsolvencyCount,
                InsolvencySumPenalty = response.Data.InsolvencySumPenalty,
                NationalCode = response.Data.NationalCode,
                SumExecuteCount = response.Data.SumExecuteCount,
                SumExecuteSumPenaltyAmount = response.Data.SumExecuteSumPenaltyAmount,
                SumNotExecuteCount = response.Data.SumNotExecuteCount,
                SumNotExecuteSumPenaltyAmount = response.Data.SumNotExecuteSumPenaltyAmount
            };
        }
    }
}
