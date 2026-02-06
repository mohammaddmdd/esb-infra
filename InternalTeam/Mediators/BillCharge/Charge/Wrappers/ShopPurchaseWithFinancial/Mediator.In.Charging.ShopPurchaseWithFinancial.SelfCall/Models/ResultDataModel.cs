using Newtonsoft.Json;

namespace Mediator.In.Charging.ShopPurchaseWithFinancial.SelfCall.Models
{
    public class ResultDataModel
    {
        public string TransactionId { get; set; }
        public string ClientGuid { get; set; }
        public string TransactionDate { get; set; }
        public string TerminalType { get; set; }
        public string ChargeType { get; set; }
        public string Amount { get; set; }
        public string MobileNumber { get; set; }
        public string NationalCode { get; set; }
        public string PAN { get; set; }
        public string EchargeId { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }

        public static ResultDataModel Create(ShopTopUpChargePurchaseResponseModel responseModel, string transactionCode, string documentNumber)
        {
            if (responseModel == null || responseModel.ResultData == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionId = responseModel.ResultData.TransactionId,
                ClientGuid = responseModel.ResultData.ClientGuid,
                TransactionDate = responseModel.ResultData.TransactionDate,
                TerminalType = responseModel.ResultData.TerminalType,
                ChargeType = responseModel.ResultData.ChargeType,
                Amount = responseModel.ResultData.Amount,
                MobileNumber = responseModel.ResultData.MobileNumber,
                NationalCode = responseModel.ResultData.NationalCode,
                PAN = responseModel.ResultData.PAN,
                EchargeId = responseModel.ResultData.EchargeId,
                TraceNo = responseModel.ResultData.TraceNo,
                ReferenceNo = responseModel.ResultData.ReferenceNo,
                TransactionCode = transactionCode,
                DocumentNumber = documentNumber
            };
        }

        public static ResultDataModel Create(InquiryTransactionsDetailsResponseModel responseModel, string transactionCode, string documentNumber,
            string transactionId, string chargeType, string mobileNumber, string nationalCode)
        {
            if (responseModel == null || responseModel.ResultData == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionId = transactionId,
                ClientGuid = responseModel.ResultData.Guid,
                TransactionDate = responseModel.ResultData.ReceivedDt,
                TerminalType = responseModel.ResultData.TerminalType,
                ChargeType = chargeType,
                Amount = responseModel.ResultData.Amount,
                MobileNumber = mobileNumber,
                NationalCode = string.IsNullOrWhiteSpace(nationalCode) ? null : nationalCode,
                PAN = responseModel.ResultData.PAN,
                TraceNo = responseModel.ResultData.TraceNo,
                ReferenceNo = responseModel.ResultData.ReferenceNo,
                TransactionCode = transactionCode,
                DocumentNumber = documentNumber
            };
        }
    }
}
