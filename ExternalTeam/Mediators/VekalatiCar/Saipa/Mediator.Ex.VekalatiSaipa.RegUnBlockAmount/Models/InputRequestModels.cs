using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.VekalatiSaipa.RegUnBlockAmount.Models
{
    public class InputRequest
    {        
        public string NationalId { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (string.IsNullOrEmpty(NationalId))
                errorList.Add(new ErrorItem { Code = 3064, ParamName = "NationalId", ParamPath = "NationalId" });          

            if (errorList.Any())
                throw new MediatorException("Invalid Input", 1038, errorList);
        }
    }
}
