using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Pichak.ChequeRevoke
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(:16)=>1114")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>1194;Length(14:14)=>1114")]
        public string RevokeDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Revoker Revoker { get; set; }

        public RevokerAgent RevokerAgent { get; set; }

        internal void ValidateRequest()
        {
            if (!PersianDateTimeHelper.TryParse(RevokeDate.PadRight(17, '0'), out _))
                throw new MediatorException("RequestInvalid", 1038, new List<ErrorItem>() { new ErrorItem { Code = 1194, ParamName = "RevokeDate", ParamPath = "RevokeDate" } });
        }

        internal PichakRequestModel SetPichakRequest()
        {
            return new PichakRequestModel
            {
                sayadId = SayadId,
                revokeDate = RevokeDate,
                revoker = Revoker?.SetPichakRequest(),
                revokerAgent = RevokerAgent?.SetPichakRequest()
            };
        }
    }

    #region Revoker

    public abstract class RevokerBase
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313;Length(16:16)=>1114")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1313")]
        public string IdCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int IdType { get; set; }       
    }

    public class Revoker : RevokerBase
    {
        internal PichakRevoker SetPichakRequest()
        {
            return new PichakRevoker
            {
                shahabId = ShahabId,
                idCode = IdCode,
                idType = IdType,
            };
        }
    }

    public class RevokerAgent : RevokerBase
    {
        internal PichakRevokerAgent SetPichakRequest()
        {
            return new PichakRevokerAgent
            {
                shahabId = ShahabId,
                idCode = IdCode,
                idType = IdType,
            };
        }
    }

    #endregion
}
