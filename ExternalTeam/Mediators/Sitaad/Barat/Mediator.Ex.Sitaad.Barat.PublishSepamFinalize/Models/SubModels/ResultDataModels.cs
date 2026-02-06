namespace Mediator.Ex.Sitaad.Barat.PublishSepamFinalize.Models.SubModels
{
    public class ResultData
    {        
        public string DraftId { get; set; }

        public string MultiSignedPdf { get; set; }

        public string State { get; set; }

        public static ResultData Create(Info response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                DraftId = response.DraftId,
                MultiSignedPdf = response.MultiSignedPdf,
                State = response.State,
            };
        }
    }
}
