using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.VekalatiSaipa.RegBlockAmount.Models
{
    public class InputRequest
    {
        public string NationalCode { get; set; }

        public string Price { get; set; }
        public string DateTime { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (string.IsNullOrEmpty(NationalCode))
                errorList.Add(new ErrorItem { Code = 3064, ParamName = "NationalCode", ParamPath = "NationalCode" });
            if (string.IsNullOrEmpty(Price))
                errorList.Add(new ErrorItem { Code = 3064, ParamName = "Price", ParamPath = "Price" });
            if (string.IsNullOrWhiteSpace(DateTime) || !DateTime.Contains("T"))
                errorList.Add(new ErrorItem { Code = 3064, ParamName = "DateTime", ParamPath = "DateTime" });

            if (errorList.Any())
                throw new MediatorException("Invalid Input", 1038, errorList);
        }
    }
}
