namespace Mediator.In.Core.AddToIssueGuaranteeFile.Models
{
    public class ResultDataModel
    {
        public string GuaranteeFileNumber { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                GuaranteeFileNumber = response.GuaranteeFileNumber
            };
        }
    }

    
}
