using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Hovita.Barat.MyDraftInquiry.Models
{
    public class InputRequest
    {
        [Description("شماره / شناسه ملی فرد مورد نظر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalNumber { get; set; }
                
        [Description("نقش فرد")]
        public string Role { get; set; }

        [Description("شناسه كارگزار")]
        public string TerminalId { get; set; }

        [Description("شماره صفحه")]
        [JsonProperty(Required = Required.Always)]
        public int Page { get; set; }

        [Description("سایز صفحه")]
        [JsonProperty(Required = Required.Always)]
        public int Size { get; set; }

        [Description("رشته ی شامل اطلاعات کارگزار")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();

            if (Page == 0)
                errorList.Add(new ErrorItemWithValue { Code = 4879, ParamName = "Page", ParamPath = "Page", Values = null });

            if (Size == 0)
                errorList.Add(new ErrorItemWithValue { Code = 4880, ParamName = "Size", ParamPath = "Size", Values = null });

            if (errorList.Any())
                throw new MediatorException("RequestInvalid", 1038, errorList);
        }
    }
}
