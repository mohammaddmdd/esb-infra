namespace Mediator.In.Core.AddContractAssurance.Models
{
    public class ResultDataModel
    {
        public string AssuranceSerial { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                AssuranceSerial=response.AssuranceSerial
            };
        }
    }

}
