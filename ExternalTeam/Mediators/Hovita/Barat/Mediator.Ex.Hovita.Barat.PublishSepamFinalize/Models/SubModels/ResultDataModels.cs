namespace Mediator.Ex.Hovita.Barat.PublishSepamFinalize.Models.SubModels
{
    public class ResultData
    {        
        public string DraftId { get; set; }

        public string MultiSignedPdf { get; set; }

        public string State { get; set; }

        public bool? IsSuccessfullyInformed { get; set; }

        public static ResultData Create(Info response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                State = response.State,
                DraftId = response.DraftId,
                MultiSignedPdf = response.MultiSignedPdf,
                IsSuccessfullyInformed = response.IsSuccessfullyInformed,
            };
        }
    }
}
