using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.GetCardPANsOfAccountNumbers.Models
{
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.CardPANsOfAccountNumbers?
                .Select(item => new ResultData
                {
                    CardNumbers = item.CardPANs,
                    MainAccountNumber = item.MainAccountNumber,
                    IbanNumber = item.IbanNumber
                })
                .ToList()
            };
        }
    }

    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<string> CardNumbers { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MainAccountNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IbanNumber { get; set; }
    }
}