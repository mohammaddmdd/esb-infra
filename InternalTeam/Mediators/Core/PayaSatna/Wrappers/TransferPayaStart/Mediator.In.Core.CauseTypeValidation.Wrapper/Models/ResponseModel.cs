using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.In.Core.CauseTypeValidation.Wrapper.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public ResultDataModel ResultData { get; set; }
    }
    public class ResultDataModel
    {
        public string CauseType { get; set; }
        public SameCustomerItemInfoModel SameCustomerItemInfo { get; set; }
        public List<string> SourceSharedDepositNumberOrIban { get; set; }
        public List<string> DestSharedDepositNumberOrIban { get; set; }

    }

    public class SameCustomerItemInfoModel
    {
        public string DebtorItem { get; set; }
        public string CreditorItem { get; set; }
        public string NationalCode { get; set; }
    }

}
