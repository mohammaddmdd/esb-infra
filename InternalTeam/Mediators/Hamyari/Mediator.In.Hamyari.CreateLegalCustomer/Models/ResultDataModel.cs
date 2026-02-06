namespace Mediator.In.Hamyari.CreateLegalCustomer.Models
{
    public class ResultDataModel
    {
        public string RequestVersion { get; set; }
        public string SerialNumber { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                RequestVersion = response.RequestVersion,
                SerialNumber = response.SerialNumber
            };
        }
    }
}
