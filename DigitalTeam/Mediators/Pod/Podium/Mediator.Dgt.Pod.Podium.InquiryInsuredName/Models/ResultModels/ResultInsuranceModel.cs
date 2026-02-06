using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResultModels
{
    internal class ResultInsurance
    {
        public string PolicyNumber { get; set; }

        public string InsuredNameFamily { get; set; }

        public string HolderNameFamily { get; set; }

        public string InstallmentDueDate { get; set; }

        public long? InstallmentNo { get; set; }

        public decimal? InstallmentAmount { get; set; }

        public static ResultInsurance Create(ResponseInsurance data)
        {
            if (data == null)
                return null;

            return new ResultInsurance()
            {
                PolicyNumber = data.PolicyNumber,
                InstallmentAmount = data.AmountGhest,
                InstallmentDueDate = data.DueDateGhest,
                InstallmentNo = data.GhestNo,
                HolderNameFamily = data.HolderNameFamily,
                InsuredNameFamily = data.InsuredNameFamily
            };
        }
    }
}
