using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.InternalServices.CustomerSignatureChange.SelfCall.Models
{
    public class SearchSignatureForCustomerByNumberResponseModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public SearchSignatureForCustomerByNumberResultDataModel ResultData { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
    }

    public class SearchSignatureForCustomerByNumberResultDataModel
    {
        public string CustomerNumber { get; set; }
        public string Index { get; set; }
        public string IdentificationCount { get; set; }
        public List<IdentificationDocInfo> IdentificationDocInfo { get; set; }
    }

    public class IdentificationDocInfo
    {
        public string Signature { get; set; }
        public string IdentificationId { get; set; }
        public string Description { get; set; }
    }
}
