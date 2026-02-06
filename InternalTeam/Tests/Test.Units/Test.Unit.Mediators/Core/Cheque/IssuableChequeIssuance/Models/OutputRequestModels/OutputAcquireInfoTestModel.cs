using Newtonsoft.Json;
using Test.Unit.Mediators.Core.Cheque.IssuableChequeIssuance.Models.InputRequestModel;

namespace Test.Unit.Mediators.Core.Cheque.IssuableChequeIssuance.Models.OutputRequestModels
{
    internal class OutputAcquireInfoTest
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

        public static OutputAcquireInfoTest Create(InputAcquireInfoTest data)
        {
            if (data == null)
                return null;

            return new OutputAcquireInfoTest()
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
