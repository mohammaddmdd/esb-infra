using Mediator.In.Core.IssuableChequeIssuance.Models.InputRequestModel;
using Newtonsoft.Json;

namespace Mediator.In.Core.IssuableChequeIssuance.Models.OutputRequestModel
{
    internal class OutputAcquireInfo
    {
        [JsonProperty(PropertyName = "real")]
        public bool Real { get; set; }

        [JsonProperty(PropertyName = "nationalityCode")]
        public string NationalityCode { get; set; }

        [JsonProperty(PropertyName = "firstName")]
        public string FirstName { get; set; }

        [JsonProperty(PropertyName = "lastName")]
        public string LastName { get; set; }

        [JsonProperty(PropertyName = "identifier")]
        public string Identifier { get; set; }

        [JsonProperty(PropertyName = "shahabServiceCode")]
        public string ShahabServiceCode { get; set; }

        public static OutputAcquireInfo Create(InputAcquireInfo data)
        {
            if (data == null)
                return null;

            return new OutputAcquireInfo()
            {
                Real = data.RealCustomer,
                FirstName = data.FirstName,
                LastName = data.LastName,
                Identifier = data.NationalCode,
                NationalityCode = data.NationalityCode,
                ShahabServiceCode = data.ShahabCode
            };
        }
    }
}
