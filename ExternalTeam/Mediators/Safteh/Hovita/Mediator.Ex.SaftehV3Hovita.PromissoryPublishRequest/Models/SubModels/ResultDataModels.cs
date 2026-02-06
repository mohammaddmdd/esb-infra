namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishRequest.Models.SubModels
{
    public interface IResultData { }

    public class ResultData
    {
        public string RequestId { get; set; }

        public string ClientName { get; set; }

        public string EnClientName { get; set; }
    }

    public class ResultDataV2 : ResultData, IResultData
    {
        public static ResultDataV2 Create(Response response)
        {
            if (response?.Info is null)
                return null;

            return new ResultDataV2
            {
                RequestId = !string.IsNullOrWhiteSpace(response.Info.RequestId) ? response.Info.RequestId : null,
                ClientName = !string.IsNullOrWhiteSpace(response.Info.ClientName) ? response.Info.ClientName : null,
                EnClientName = !string.IsNullOrWhiteSpace(response.Info.EnClientName) ? response.Info.EnClientName : null
            };
        }
    }
    
    public class ResultDataV1 : ResultData, IResultData
    {
        public string UnSignedPdf { get; set; }

        public string PromissoryId { get; set; }

        public static ResultDataV1 Create(Response response)
        {
            if (response?.Info is null)
                return null;

            return new ResultDataV1
            {
                RequestId = !string.IsNullOrWhiteSpace(response.Info.RequestId) ? response.Info.RequestId : null,
                ClientName = !string.IsNullOrWhiteSpace(response.Info.ClientName) ? response.Info.ClientName : null,
                EnClientName = !string.IsNullOrWhiteSpace(response.Info.EnClientName) ? response.Info.EnClientName : null,
                UnSignedPdf = !string.IsNullOrWhiteSpace(response.Info.UnSignedPdf) ? response.Info.UnSignedPdf : null,
                PromissoryId = !string.IsNullOrWhiteSpace(response.Info.PromissoryId) ? response.Info.PromissoryId : null
            };
        }
    }
}
