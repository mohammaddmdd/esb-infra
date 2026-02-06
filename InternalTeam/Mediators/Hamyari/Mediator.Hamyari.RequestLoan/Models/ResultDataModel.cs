
namespace Mediator.Hamyari.RequestLoan.Models
{
    public class ResultDataModel
    {
        public string RequestVersion { get; set; }
        public string SerialNumber { get; set; }
        public static ResultDataModel Set(ResponseModel responseModel)
        {
            return new ResultDataModel()
            {
                RequestVersion = responseModel.RequestVersion,
                SerialNumber = responseModel.SerialNumber
            };
        }
    }
}
