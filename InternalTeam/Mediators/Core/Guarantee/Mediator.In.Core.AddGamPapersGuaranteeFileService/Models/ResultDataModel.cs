namespace Mediator.In.Core.AddGamPapersGuaranteeFileService.Models
{
    public class ResultDataModel
    {
        public string GuaranteeFileNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                GuaranteeFileNumber = responseModel.GuaranteeFileNumber
            };
        }
    }
}
