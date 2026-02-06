namespace Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Models.SubModels
{
    public class ResultData
    {
        public string MultiSignedPdf { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response?.Info is null) return null;

            return new ResultData
            {
                MultiSignedPdf = !string.IsNullOrWhiteSpace(response.Info.MultiSignedPdf) ? response.Info.MultiSignedPdf : null
            };
        }
    }
}
