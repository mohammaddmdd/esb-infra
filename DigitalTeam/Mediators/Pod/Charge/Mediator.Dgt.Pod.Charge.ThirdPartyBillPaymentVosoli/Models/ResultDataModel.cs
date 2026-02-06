namespace Mediator.Dgt.Pod.Charge.ThirdPartyBillPaymentVosoli.Models
{
    public class ResultData
    {
        public string ReferenceNumber { get; set; }

        public static ResultData Create(Response data)
        {
            if (data == null)
                return null;

            return new ResultData
            {
                ReferenceNumber = data.ReferenceId
            };
        }
    }
}
