using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.Ex.Edgham.BilanProxy.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Ip { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Bilan> Bilans { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DateBilan { get; set; }

        internal void Validate(List<int> bankcodes)
        {
            var errorList = new List<ErrorItem>();
            var isDateValid = Regex.IsMatch(DateBilan, @"\d{4}([-\/])\d{2}\1\d{2}");

            if (!Bilans.Any())
                errorList.Add(new ErrorItem { Code = 3064, ParamName = "Bilans", ParamPath = "Bilans" });
            else
            {
                for (var i = 0; i < Bilans.Count; i++)
                    Bilans[i].Validate(i, bankcodes, errorList);
            }

            if (!isDateValid || !PersianDateTimeHelper.TryParse(DateBilan, out _))
                errorList.Add(new ErrorItem { Code = 1207, ParamName = "DateBilan", ParamPath = "DateBilan" });

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }

    public class Bilan
    {
        [JsonProperty(Required = Required.Always)]
        public int BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BilanCode { get; set; }

        public string Amount { get; set; }

        public string Arz { get; set; }

        internal void Validate(int index, List<int> bankCodes, List<ErrorItem> errorList)
        {
            if (!bankCodes.Contains(BankCode))
                errorList.Add(new ErrorItem { Code = 2125, ParamName = "BankCode", ParamPath = $"Bilans[{index}].BankCode" });
        }
    }
}
