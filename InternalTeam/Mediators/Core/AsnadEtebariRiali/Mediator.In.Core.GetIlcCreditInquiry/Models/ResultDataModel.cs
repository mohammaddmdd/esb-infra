using System.Xml.Serialization;

namespace Mediator.In.Core.GetIlcCreditInquiry.Models
{

    public class ResultDataModel
    {
        public string CreateBranchCode { get; set; }
        public string CreateBranchName { get; set; }
        public string ReceiveBranchName { get; set; }
        public string TotalWorth { get; set; }
        public string StartDate { get; set; }
        public string ExpiryDate { get; set; }
        public string CreditTypeName { get; set; }
        public string BeneficiaryName { get; set; }
        public string CustomerName { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                CreateBranchCode = responseModel.InquiryIlcCreditVOs?.CreateBranchCode,
                CreateBranchName = responseModel.InquiryIlcCreditVOs?.CreateBranchName,
                ReceiveBranchName = responseModel.InquiryIlcCreditVOs?.ReceiveBranchName,
                TotalWorth = responseModel.InquiryIlcCreditVOs?.TotalWorth,
                StartDate = responseModel.InquiryIlcCreditVOs?.StartDate,
                ExpiryDate = responseModel.InquiryIlcCreditVOs?.ExpiryDate,
                CreditTypeName = responseModel.InquiryIlcCreditVOs?.CreditTypeName,
                BeneficiaryName = responseModel.InquiryIlcCreditVOs?.BeneficiaryName,
                CustomerName = responseModel.InquiryIlcCreditVOs?.CustomerName
            };
        }
    }

}


