namespace Mediator.In.Core.CheckNationalCodeByService.Models
{
    public class ResultDataModel
    {
        public string ValidationMessage { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                ValidationMessage = response.Message
            };
        }
    }
}
