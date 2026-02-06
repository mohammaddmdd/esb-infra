namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models.SubModels
{
    public class ResultData
    {
        public string PromissoryId { get; set; }

        public string MultiSignedPdf { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Info is null) return null;

            return new ResultData
            {
                MultiSignedPdf = !string.IsNullOrWhiteSpace(response.Info.MultiSignedPdf) ? response.Info.MultiSignedPdf : null,
                PromissoryId = !string.IsNullOrWhiteSpace(response.Info.PromissoryId) ? response.Info.PromissoryId : null
            };
        }
    }
}
