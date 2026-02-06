using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.GetEstelamRI.Models.SubModels
{
    public class EstelamResult3T
    {
        [JsonProperty("estelam3TPersonInfoResult")]
        public Estelam3TPersonInfoResult Estelam3TPersonInfoResult { get; set; }

        [JsonProperty("serviceStatus")]
        public List<EstelamServiceStatus> ServiceStatus { get; set; }
    }

    public class EstelamResult3TResult
    {
        public Estelam3TPersonInfo Estelam3TPersonInfoResult { get; set; }

        public static EstelamResult3TResult Set(EstelamResult3T result3T)
        {
            if (result3T is null)
                return null;

            return new EstelamResult3TResult
            {
                Estelam3TPersonInfoResult = Estelam3TPersonInfo.Set(result3T.Estelam3TPersonInfoResult)
            };
        }
    }
}
