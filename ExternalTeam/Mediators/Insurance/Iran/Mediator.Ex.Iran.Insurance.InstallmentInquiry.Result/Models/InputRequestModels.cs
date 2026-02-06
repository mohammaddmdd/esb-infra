using Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Models.SubModels;

namespace Mediator.Ex.Iran.Insurance.InstallmentInquiry.Result.Models
{
    public class InputRequest
    {
        public string ControlCode { get; set; }

        public string AccountNumber { get; set; }

        public string Rrn { get; set; }        

        public string GatewayTypeCode { get; set; }

        public string TransactionId { get; set; }

        public List<SystemMetaDataModel> DebtorSystemMetaData { get; set; }

        public List<SystemMetaDataModel> CreditorSystemMetaData { get; set; }
    }

    public class InstallmentInquiryInputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public InstallmentInquiryResultData ResultData { get; set; }
    }
}
