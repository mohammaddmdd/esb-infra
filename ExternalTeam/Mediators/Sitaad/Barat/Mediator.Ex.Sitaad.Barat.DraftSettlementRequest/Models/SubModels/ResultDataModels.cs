namespace Mediator.Ex.Sitaad.Barat.DraftSettlementRequest.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }
        public string UnSignedPdf { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null) 
                return null;

            return new ResultData
            {
                RequestId = info.RequestId,
                UnSignedPdf = info.UnSignedPdf
            };
        }
    }
}
