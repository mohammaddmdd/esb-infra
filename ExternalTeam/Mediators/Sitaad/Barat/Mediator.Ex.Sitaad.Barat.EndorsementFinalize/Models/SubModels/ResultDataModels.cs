namespace Mediator.Ex.Sitaad.Barat.EndorsementFinalize.Models.SubModels
{
    public class ResultData
    {
        public string MultiSignedPdf { get; set; }

        public static ResultData Create(Info response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                MultiSignedPdf = response.MultiSignedPdf,
            };
        }
    }
}
