using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Rate.GetRates.Shared;
using Newtonsoft.Json;

namespace Mediator.Ex.Rate.GetRates.Models
{
    public class InputRequest
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;DateTime(yyyyMMdd)=>1207")]
        public string Date { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;PDateTime(yyyyMMdd)=>1207")]
        public string PersianDate { get; set; }        

        public void Validate()
        {
            var errorItems = new List<ErrorItem>();
            if (string.IsNullOrWhiteSpace(Date) && string.IsNullOrWhiteSpace(PersianDate))
            {
                errorItems.Add(new ErrorItem { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(Date), ParamPath = nameof(Date) });
                errorItems.Add(new ErrorItem { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(PersianDate), ParamPath = nameof(PersianDate) });
            }
            
            if (errorItems.Any())
                throw new MediatorException("InvalidInput", (int)RsCodeType.WrongInputParameters, errorItems);
        }
    }
}
