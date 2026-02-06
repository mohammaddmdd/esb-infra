using Mediator.Afra.GetLastConscriptStatusV3.Shared;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Globalization;

namespace Mediator.Afra.GetLastConscriptStatusV3.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:10)=>1114")]
        public string NationalCode { get; set; }
                
        public string BirthDate { get; set; }

        internal void Validate()
        {
            var errorItems = new List<ErrorItem>();
            
             if (!DateTime.TryParseExact(BirthDate, "yyyy/MM/dd", new CultureInfo("fa-IR"), DateTimeStyles.None, out var dueDate))
                errorItems.Add(new ErrorItem { Code = (int)RsCodeType.InvalidValue, ParamName = nameof(BirthDate), ParamPath = nameof(BirthDate) });

            if (errorItems.Any())
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, errorItems);

        }
    }
}
