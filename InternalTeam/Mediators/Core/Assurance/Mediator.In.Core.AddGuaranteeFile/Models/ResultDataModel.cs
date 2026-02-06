namespace Mediator.In.Core.AddGuaranteeFileService.Models
{

    public class ResultDataModel
    {
        public string GuaranteeFileNumber { get; set; }
        public static ResultDataModel Create(GuaranteeFileBasicInfoExternalVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel()
            {
                GuaranteeFileNumber = responseModel.GuaranteeFileNumber,
            };
        }
    }
}


