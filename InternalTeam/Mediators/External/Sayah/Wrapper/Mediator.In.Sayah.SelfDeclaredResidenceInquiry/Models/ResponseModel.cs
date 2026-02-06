using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Sayah.SelfDeclaredResidenceInquiry.Models
{
    public class ResultData
    {
        public ResidentVerificationResult ResidentVerification { get; set; }
    }

    public class ResidentVerificationResult
    {
        public bool? IsVerified { get; set; }
    }


    public class ResponseModel
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public ResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

    }
}
