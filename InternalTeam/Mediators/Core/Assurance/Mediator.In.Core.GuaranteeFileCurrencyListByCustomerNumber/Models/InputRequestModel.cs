using Newtonsoft.Json;

namespace Mediator.In.Core.GuaranteeFileCurrencyListByCustomerNumber.Models
{
    public interface IRequestBody { }

    public class InputRequestModel: IRequestBody
    {
        public string CustomerNumber { get; set; }

    }
}

