namespace Mediator.Ex.IranianRanking.ContractAndPersonStats.Models.SubModels
{
    public class ResultData
    {
        public ContractAndPersonStatsInquiryResult ContractAndPersonStatsInquiry { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.Data is null) return null;

            return new ResultData
            {
                ContractAndPersonStatsInquiry = ContractAndPersonStatsInquiryResult.Set(response.Data),
            };
        }
    }
}
