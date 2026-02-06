namespace Mediator.In.Core.AddPromissoryNoteAssurance.Models
{
    public class ResultDataModel
    {
        public string AssuranceSerial { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                AssuranceSerial = responseModel.AssuranceSerial
            };
        }
    }
}
