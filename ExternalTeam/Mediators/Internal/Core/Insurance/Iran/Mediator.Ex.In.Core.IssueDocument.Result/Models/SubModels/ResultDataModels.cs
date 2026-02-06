namespace Mediator.Ex.In.Core.IssueDocument.Result.Models.SubModels
{
    public class ResultData
    {
        public string Amount { get; set; }

        public string Banks { get; set; }

        public string ControlCodeResult { get; set; }

        public string Description { get; set; }

        public string InstallmentDate { get; set; }

        public string InsuredName { get; set; }

        public string MobilePhoneNo { get; set; }

        public string PaymentStatus { get; set; }

        public string PolicyNumber { get; set; }

        public decimal? ReferenceId { get; set; }
    }

    public class EsbResultData
    {
        public decimal? ReferenceId { get; set; }

        public string ControlCode { get; set; }

        public string Amount { get; set; }

        public string TrDate { get; set; }

        public string TrTime { get; set; }

        public string Rrn { get; set; }

        public string BankCode { get; set; }

        public string GatewayTypeCode { get; set; }

        public string PaymentStatus { get; set; }

        public string Banks { get; set; }

        public string ControlCodeResult { get; set; }

        public string Description { get; set; }

        public string InstallmentDate { get; set; }

        public string InsuredName { get; set; }

        public string MobilePhoneNo { get; set; }

        public string PolicyNumber { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionId { get; set; }

        public string TransactionCode { get; set; }

        public string DocumentNumber { get; set; }

        public static EsbResultData Create(InstallmentInquiryInputRequest inquiryResponse, InputRequest inputRequest, IssueDocumentInputRequest issueDocument, string bankCode)
        {
            if (inquiryResponse?.ResultData is null || inputRequest is null)
                return null;

            return new EsbResultData
            {
                BankCode = bankCode,
                ControlCode = inputRequest.ControlCode,
                GatewayTypeCode = inputRequest.GatewayTypeCode,
                Banks = inquiryResponse.ResultData.Banks,
                Amount = inquiryResponse.ResultData.Amount,
                Description = inquiryResponse.ResultData.Description,
                ReferenceId = inquiryResponse.ResultData.ReferenceId,
                InsuredName = inquiryResponse.ResultData.InsuredName,
                PolicyNumber = inquiryResponse.ResultData.PolicyNumber,
                PaymentStatus = inquiryResponse.ResultData.PaymentStatus,
                MobilePhoneNo = inquiryResponse.ResultData.MobilePhoneNo,
                InstallmentDate = inquiryResponse.ResultData.InstallmentDate,
                ControlCodeResult = inquiryResponse.ResultData.ControlCodeResult,
                Rrn = issueDocument.DocumentNumber,
                TransactionId = issueDocument.TransactionId,
                TransactionCode = issueDocument.TransactionCode,
                TransactionDate = issueDocument.Transactiondate,
                DocumentNumber = issueDocument.DocumentNumber
            };
        }
    }
}
