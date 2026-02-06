namespace Mediator.In.Core.InquiryAssurance.Models
{
    public class ResultDataModel
    {
        public string Serial { get; set; }
        internal static ResultDataModel Create(AssuranceDetailsVO assuranceDetails)
        {
            if (assuranceDetails == null)
            {
                return null;
            }

            return new ResultDataModel()
            {
                Serial = assuranceDetails.Serial
            };
        }
    }
}