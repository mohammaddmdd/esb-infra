namespace Mediator.Ex.Sinap.InwayInsert.Models.SubModels
{
    public class ResultData
    {
        public string TrackingCode { get; set; }

        public static ResultData Set(InwayInsertResponse response)
        {
            if (response is null || string.IsNullOrWhiteSpace(response.InwayInsertResult))
                return null;

            return new ResultData
            {
                TrackingCode = response.InwayInsertResult
            };
        }
    }
}
