// InputRequest.cs
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS96.Models
{
    public class InputRequest
    {
        public string BankGuaranteeNo { get; set; }

        public double RemainingAmount { get; set; }
    }
}
