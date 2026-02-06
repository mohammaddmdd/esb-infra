namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Models.SubModels
{
    public class ResultData
    {
        public string PromissoryId { get; set; }

        public string UnSignedPdf { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Info is null || string.IsNullOrWhiteSpace(response.Info.PromissoryId) || string.IsNullOrWhiteSpace(response.Info.UnSignedPdf) ) 
                return null;

            return new ResultData
            {
                PromissoryId = response.Info.PromissoryId,
                UnSignedPdf = response.Info.UnSignedPdf,
            };
        }
    }
}
