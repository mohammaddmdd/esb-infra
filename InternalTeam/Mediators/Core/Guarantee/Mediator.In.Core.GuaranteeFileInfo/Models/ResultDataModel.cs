namespace Mediator.In.Core.GuaranteeFileInfo.Models
{
    public class ResultDataModel
    {
        public string GuaranteeTypeTitle { get; set; }
        public string Interest { get; set; }
        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                GuaranteeTypeTitle = response.GuaranteeTypeTitle,
                Interest = response.Interest,
            };
        }
    }
}
