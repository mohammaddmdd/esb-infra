using Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultInquiryPodAccountModels;

namespace Mediator.Ex.Pod.InquiryPodAccount.Result.Models.ResultModels
{
    public class ResultCustomerAmount
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public ResultBusinessSoftImageInfo ImageInfo { get; set; }

        public string Image { get; set; }

        public long? NumOfProducts { get; set; }

        public ResultRate Rate { get; set; }

        public string Sheba { get; set; }

        public string Phone { get; set; }

        public string ServiceCallName { get; set; }

        public string SsoId { get; set; }

        public static ResultCustomerAmount Create(ResultInquiryAccount data)
        {
            if (data == null)
                return null;

            return new ResultCustomerAmount() { };
        }
    }
}