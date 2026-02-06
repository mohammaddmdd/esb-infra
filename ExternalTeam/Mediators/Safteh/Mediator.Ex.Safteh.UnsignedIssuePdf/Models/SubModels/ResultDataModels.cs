namespace Mediator.Ex.Safteh.UnsignedIssuePdf.Models.SubModels
{
    public class ResultData
    {
        public string UnsignedIssuePdf { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                UnsignedIssuePdf = response.UnsignedIssuePdf
            };
        }
    }
}
