namespace Mediator.Ex.SaftehV3Hovita.EndorsementFinalize.Models.SubModels
{
    public class ResultData
    {
        public string MultiSignedPdf { get; set; }

        public static ResultData Create(Response response)
        {
            if (response?.Info is null)
                return null;

            return new ResultData
            {
                MultiSignedPdf =  !string.IsNullOrWhiteSpace(response.Info.MultiSignedPdf) ? response.Info.MultiSignedPdf : null
            };
        }
    }
}
