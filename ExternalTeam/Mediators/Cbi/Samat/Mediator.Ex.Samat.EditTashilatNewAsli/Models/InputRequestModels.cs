using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Samat.EditTashilatNewAsli.Models
{    
    public class InputRequest
    {
        public string BankCode { get; set; }

        public string ShobeCode { get; set; }

        public string RequestNum { get; set; }

        public string FieldName { get; set; }

        public string FieldNewValue1 { get; set; }

        public string FieldNewValue2 { get; set; }

        public string FieldNewValue3 { get; set; }
    }    
}
