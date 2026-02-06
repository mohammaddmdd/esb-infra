namespace Mediator.Ex.Sinap.InwayDelete.Models.SubModels
{
    public class ResultData
    {
        public string TrackingCode { get; set; }

        public static ResultData Set(InwayDeleteResponse response)
        {
            if (response is null || string.IsNullOrWhiteSpace(response.InwayDeleteResult))
                return null;

            return new ResultData
            {
                TrackingCode = response.InwayDeleteResult
            };
        }
    }
}
