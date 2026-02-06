using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Mediator.Ex.Edgham.KosarBilan.Interface;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Edgham.KosarBilan.Models
{
    public class InputRequest : IRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Ip { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<InputBilan> Bilans { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DateBilan { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();
            var isDateValid = Regex.IsMatch(DateBilan, @"\d{4}([-\/])\d{2}\1\d{2}");

            if (!Bilans.Any())
                errorList.Add(new ErrorItem { Code = 3064, ParamName = "Bilans", ParamPath = "Bilans" });
            else
            {
                if (Bilans.Any(a => string.IsNullOrWhiteSpace(a.BilanCode)))
                    errorList.Add(new ErrorItem { Code = 3064, ParamName = "BilanCode", ParamPath = "Bilans.BilanCode" });
            }

            if (!isDateValid || !PersianDateTimeHelper.TryParse(DateBilan, out _))
                errorList.Add(new ErrorItem { Code = 1207, ParamName = "DateBilan", ParamPath = "DateBilan" });

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }
}
