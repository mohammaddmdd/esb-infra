using System.Collections.Generic;
using System.Linq;
using Mediator.Ex.Cms.Sahand.Idv.Enums;
using Mediator.Ex.Cms.Sahand.Idv.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Cms.Sahand.Idv.Models
{
    public class SuccessResultData
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("tokenUniqueReference")]
        public string TokenUniqueReference { get; set; }

        //[JsonProperty("correlationId")]
        //public string CorrelationId { get; set; }

        [JsonProperty("serviceCode", NullValueHandling = NullValueHandling.Ignore)]
        public long? ServiceCode { get; set; }

        [JsonProperty("expireDate")]
        public long ExpireDate { get; set; }

        //[JsonProperty("encCvv")]
        //public string EncCvv { get; set; }

        [JsonProperty("activationMethods")]
        public List<ActivationMethodResult> ActivationMethods { get; set; }

        public static SuccessResultData Set(Response response)
        {
            if (response is null)
                return null;

            //return new SuccessResultData
            //{
            //    Trace = response.Trace,
            //    TokenRequestorId = response.TokenRequestorId,
            //    TokenUniqueReference = response.TokenUniqueReference,
            //    ServiceCode = response.ServiceCode,
            //    ExpireDate = response.ExpireDate.ToSafeInt(),
            //    ActivationMethods = response.ActivationMethods.Select(ActivationMethodResult.Set).ToList()
            //};
            return new SuccessResultData
            {
                Trace = response.Trace,
                TokenRequestorId = response.Identifier,
                TokenUniqueReference = response.UniqueReference,
                ServiceCode = response.ServiceCode,
                ExpireDate = response.ExpireDate,
                ActivationMethods = response.ActivationMethods.Select(ActivationMethodResult.Set).ToList()
            };
        }
    }

    public class FailedResultData
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        public static FailedResultData Set(string rsCode, string description, string propertyName, object value = null)
        {
            return new FailedResultData
            {
                Code = rsCode,
                Description = description,
                Param = propertyName,
                Values = value == null ? null : new List<object> { value }
            };
        }

        public static FailedResultData Set(ErrorCode errorCode, string propertyName, object value = null)
        {
            return new FailedResultData
            {
                Code = errorCode.ToString(),
                Description = errorCode.ToString(),
                Param = propertyName,
                Values = value == null ? null : new List<object> { value }
            };
        }
    }
}