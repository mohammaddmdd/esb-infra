using Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.ValidatePodAccountTransaction.Models.ResultModels
{
    public class ResultMetaData
    {
        public string PaymentBillNumber { get; set; }

        public string UserCode { get; set; }

        public static ResultMetaData Create(ResponseMetaData responseMetaData)
        {
            if (responseMetaData == null)
                return null;


            return new ResultMetaData
            {
                PaymentBillNumber = responseMetaData.PaymentBillNumber,
                UserCode = responseMetaData.UserCode
            };
        }
    }
}
