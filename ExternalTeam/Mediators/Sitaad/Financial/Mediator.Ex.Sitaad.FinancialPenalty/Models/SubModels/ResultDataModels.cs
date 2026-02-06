using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.FinancialPenalty.Models.SubModels
{
    public class ResultData
    {
        public string Name { get; set; }

        public string Family { get; set; }

        public string NationalCode { get; set; }

        public int? SexType { get; set; }

        public long? Amount { get; set; }

        public long? ExecuteCount { get; set; }

        public long? NotExecuteCount { get; set; }

        public long? ExecuteSumPenalty { get; set; }

        public long? NotExecuteSumPenalty { get; set; }

        public long? SSAAExecuteCount { get; set; }

        public long? NotSSAAExecuteCount { get; set; }

        public long? SSAAExecuteSumPenalty { get; set; }

        public long? SSAANotExecuteSumPenalty { get; set; }

        public long? InsolvencyCount { get; set; }

        public long? InsolvencySumPenalty { get; set; }

        public long? BunkruptcyCount { get; set; }

        public long? BunkruptcySumPenalty { get; set; }

        public long? JudInsolvencyJudgePriceCount { get; set; }

        public long? JudInsolvencyMahkomCount { get; set; }

        public long? JudInsolvencyJudgePriceSumPenalty { get; set; }

        public long? JudInsolvencyMahkomSumPenalty { get; set; }

        public static ResultData Create(ResultValue response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                Name = response.Name,
                Family = response.Family,
                SexType = response.SexType,
                NationalCode = response.NationalCode,
                Amount = response.Amount,
                ExecuteCount = response.ExecuteCount,
                NotExecuteCount = response.NotExecuteCount,
                NotExecuteSumPenalty = response.NotExecuteSumPenalty,
                SSAAExecuteCount = response.SSAAExecuteCount,
                NotSSAAExecuteCount = response.NotSSAAExecuteCount,
                SSAAExecuteSumPenalty = response.SSAAExecuteSumPenalty,
                SSAANotExecuteSumPenalty= response.SSAANotExecuteSumPenalty,
                InsolvencyCount = response.InsolvencyCount,
                InsolvencySumPenalty = response.InsolvencySumPenalty,
                BunkruptcyCount = response.BunkruptcyCount, 
                BunkruptcySumPenalty = response.BunkruptcySumPenalty,
                ExecuteSumPenalty = response.ExecuteSumPenalty,
                JudInsolvencyJudgePriceCount = response.JudInsolvencyJudgePriceCount,
                JudInsolvencyJudgePriceSumPenalty =response.JudInsolvencyJudgePriceSumPenalty,
                JudInsolvencyMahkomSumPenalty = response.JudInsolvencyMahkomSumPenalty,
                JudInsolvencyMahkomCount = response.JudInsolvencyMahkomCount
            };
        }
    }
}
