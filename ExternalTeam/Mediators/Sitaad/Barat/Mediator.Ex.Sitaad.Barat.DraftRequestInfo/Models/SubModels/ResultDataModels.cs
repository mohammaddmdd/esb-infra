namespace Mediator.Ex.Sitaad.Barat.DraftRequestInfo.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public string RequestType { get; set; }

        public string RequestNationalNumber { get; set; }

        public static ResultData Create(Info response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                RequestId = response.RequestId,
                RequestType = response.RequestType,
                UnSignedPdf = response.UnSignedPdf,
                RequestNationalNumber = response.RequestNationalNumber,
            };
        }
    }
}
