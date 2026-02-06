namespace Mediator.Ex.Safteh.IssuesFinalizedPdf.Models.SubModels
{
    public class ResultData
    {
        public string MultiSignedIssuePdf { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                MultiSignedIssuePdf = response.MultiSignedIssuePdf
            };
        }
    }
}
