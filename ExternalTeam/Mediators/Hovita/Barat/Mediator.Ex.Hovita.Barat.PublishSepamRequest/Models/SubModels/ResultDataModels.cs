namespace Mediator.Ex.Hovita.Barat.PublishSepamRequest.Models.SubModels
{
    public class ResultData
    {
        public string UnSignedPdf { get; set; }

        public string RequestId { get; set; }

        public string State { get; set; }

        public string DraftId { get; set; }

        public static ResultData Create(Info response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                UnSignedPdf = response.UnSignedPdf,
                RequestId = response.RequestId,
                DraftId = response.DraftId,
                State = response.State,
            };
        }
    }
}
