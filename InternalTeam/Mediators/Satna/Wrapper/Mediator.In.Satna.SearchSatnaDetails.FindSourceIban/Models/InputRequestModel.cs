using Newtonsoft.Json;

namespace Mediator.In.Satna.SearchSatnaDetails.FindSourceIban.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public string SourceDepositNumberOrIban { get; set; }
    }

    public class GetIbanByDepositNumberInputRequestModel
    {
        public string DepositNumber { get; set; }
    }
}

