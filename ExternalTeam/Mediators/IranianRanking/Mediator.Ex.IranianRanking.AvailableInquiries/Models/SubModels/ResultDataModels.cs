namespace Mediator.Ex.IranianRanking.AvailableInquiries.Models.SubModels
{
    public class ResultData
    {
        public AvailableInquiry AvailableInquiry { get; set; }
        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;
            return new ResultData
            {
                AvailableInquiry = AvailableInquiry.Create(response)
            };
        }
    }
}
