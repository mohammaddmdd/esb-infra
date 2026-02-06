using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.ChequeBlock
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(14:14)=>1114")]
        public string RequestDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194")]
        public string ReasonCode { get; set; }

        public string LetterNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1194")]
        public string LetterDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Blocker Blocker { get; set; }

        public BlockerAgent BlockerAgent { get; set; }

        internal void ValidateRequest()
        {
            if (!PersianDateTimeHelper.TryParse(RequestDate.PadRight(17, '0'), out _))
                throw new MediatorException("Invalid Request", 1038, new List<ErrorItem> { new ErrorItem { Code = 1194, ParamName = "RequestDate", ParamPath = "RequestDate" } });
        }

        internal PichakRequestModel SetPichakRequest()
        {
            return new PichakRequestModel()
            {
                sayadId = SayadId,
                requestDate = RequestDate,
                reasonCode = ReasonCode,
                letterNumber = LetterNumber,
                letterDate = LetterDate,
                blocker = Blocker?.SetPichakRequest(),
                blockerAgent = BlockerAgent?.SetPichakRequest()
            };
        }
    }

    #region Blocker

    public abstract class BlockerBase
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }

    }

    public class Blocker : BlockerBase
    {       
        internal PichakBlocker SetPichakRequest()
        {
            return new PichakBlocker()
            {
                shahabId = ShahabId,
                idCode = IdCode,
                idType = IdType
            };
        }
    }

    public class BlockerAgent : BlockerBase
    {        
        internal PichakBlockerAgent SetPichakRequest()
        {
            return new PichakBlockerAgent()
            {
                shahabId = ShahabId,
                idCode = IdCode,
                idType = IdType
            };
        }
    }

    #endregion
}
