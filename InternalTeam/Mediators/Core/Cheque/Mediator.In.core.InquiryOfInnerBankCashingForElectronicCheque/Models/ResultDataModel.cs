namespace Mediator.In.core.InquiryOfInnerBankCashingForElectronicCheque.Models
{
    public class ResultDataModel
    {
        public string RequestStatus { get; set; }
        public string RejectReason { get; set; }

        public static ResultDataModel Create(ChakadInnerBankCashingInquiryResponseVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                RequestStatus = responseModel.Status,
                RejectReason = responseModel.RejectReason
            };
        }
    }
}