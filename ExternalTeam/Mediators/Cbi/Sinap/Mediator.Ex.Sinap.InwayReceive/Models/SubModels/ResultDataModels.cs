namespace Mediator.Ex.Sinap.InwayReceive.Models.SubModels
{
    public class ResultData
    {
        public string TrackingCode { get; set; }

        public static ResultData Set(InwayReceiveResponse response)
        {
            if (response is null || string.IsNullOrWhiteSpace(response.InwayReceiveResult))
                return null;

            return new ResultData
            {
                TrackingCode = response.InwayReceiveResult
            };
        }
    }
}
