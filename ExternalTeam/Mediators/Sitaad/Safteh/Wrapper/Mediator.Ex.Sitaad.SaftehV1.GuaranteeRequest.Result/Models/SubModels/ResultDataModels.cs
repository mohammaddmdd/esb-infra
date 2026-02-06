namespace Mediator.Ex.Sitaad.SaftehV1.GuaranteeRequest.Result.Models.SubModels
{
    public class GuaranteeRequestResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }
    }

    public class ResultData
    {
        public string RequestId { get; set; }

        public string UnSignedPdf { get; set; }

        public string ClientName { get; set; }

        public string EnClientName { get; set; }

        public string RequestType { get; set; }

        public static ResultData Create(GuaranteeRequestResultData inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new ResultData
            {
                RequestId = inputRequest.RequestId,
                UnSignedPdf = !string.IsNullOrEmpty(inputRequest.UnSignedPdf) ? inputRequest.UnSignedPdf : null,
                RequestType = null,
                ClientName = null,
                EnClientName = null,
            };
        }
    }
}
