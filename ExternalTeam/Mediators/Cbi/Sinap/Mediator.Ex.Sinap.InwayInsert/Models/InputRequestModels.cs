using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Sinap.InwayInsert.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Ex.Sinap.InwayInsert.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد شعبه / خزانه مبدا	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(7:7)=>1114;")]
        public string SourceBranch { get; set; }

        /// <summary>
        /// کد شعبه / خزانه مقصد		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(7:7)=>1114;")]
        public string DestinationBranch { get; set; }

        /// <summary>
        /// تاریخ ارسال		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string SendingDate { get; set; }

        /// <summary>
        /// نام مامور	
        /// </summary>
        public string TransporterFName { get; set; }

        /// <summary>
        ///  نام خانوادگی مامور	
        /// </summary>
        public string TransporterLName { get; set; }

        /// <summary>
        /// کد ملی مامور	
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(10:10)=>1114;")]
        public string TransporterNationalCode { get; set; }

        /// <summary>
        /// تهدست اسکناس
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Length(:8)=>1114;Range(0::)=>4506")]
        public long? BankNoteTahdast { get; set; }

        /// <summary>
        /// تهدست مسکوک
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "Length(:14)=>1114;Range(0::)=>4507")]
        public long? CoinTahdast { get; set; }

        /// <summary>
        /// فهرست اقالم وجوه در راه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<InwayItem> InwayItemList { get; set; }

        internal void Validate()
        {
            var errors = new List<ErrorItem>();
            if (!InwayItemList.Any())
                errors.Add(new ErrorItem { Code = 1038, ParamName = nameof(InwayItemList), ParamPath = nameof(InwayItemList) });
            else
            {
                foreach (var inwayItem in InwayItemList.Select((x, i) => new { Value = x, Index = i }))
                {
                    if (inwayItem.Value.Amount is null && inwayItem.Value.Packet is null && inwayItem.Value.Piece is null)
                    {
                        errors.Add(new ErrorItem { Code = 4436, ParamName = nameof(inwayItem.Value.Amount), ParamPath = $"{nameof(InwayItemList)}[{inwayItem.Index}].{nameof(inwayItem.Value.Amount)}" });

                        errors.Add(new ErrorItem { Code = 4436, ParamName = nameof(inwayItem.Value.Packet), ParamPath = $"{nameof(InwayItemList)}[{inwayItem.Index}].{nameof(inwayItem.Value.Packet)}" });

                        errors.Add(new ErrorItem { Code = 4436, ParamName = nameof(inwayItem.Value.Piece), ParamPath = $"{nameof(InwayItemList)}[{inwayItem.Index}].{nameof(inwayItem.Value.Piece)}" });
                    }
                }
            }
            if (errors.Any())
                throw new MediatorException("InputRequestNotValid", 1038, errors);
        }
    }
}
