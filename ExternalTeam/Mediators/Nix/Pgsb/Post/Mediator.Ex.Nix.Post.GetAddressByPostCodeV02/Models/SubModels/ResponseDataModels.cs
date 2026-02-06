using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Models.SubModels
{
    public class ResponseData
    {
        [JsonProperty("ClientRowID")]
        public long ClientRowID { get; set; }

        [JsonProperty("Postcode")]
        public string Postcode { get; set; }

        [JsonProperty("Succ")]
        public bool IsSuccess { get; set; }

        [JsonProperty("Result")]
        public ResponseResultData Result { get; set; }

        [JsonProperty("Errors")]
        public List<ResponseError> Errors { get; set; }        

        public string TraceId { get; set; }
    }

    public class EsbResponseData
    {
        public long ClientRowID { get; set; }

        public string Postcode { get; set; }

        [JsonProperty("Succ")]
        public bool IsSuccess { get; set; }

        public ResponseResultData Result { get; set; }

        public List<ResponseError> Errors { get; set; }

        public string TraceId { get; set; }

        public static EsbResponseData Create(InputRequestPostCode inputRequest, Message message, string traceId = null)
        {
            return new EsbResponseData
            {
                ClientRowID = inputRequest.ClientRowID,
                Postcode = inputRequest.PostCode,
                IsSuccess = false,
                Errors = new List<ResponseError>()
                {
                     new ResponseError()
                     {
                          ErrorCode = message.RsCode,
                          ErrorMessage = message.FaMessage
                     }
                },
                TraceId = traceId
            };
        }
    }

    public class ResponseError
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
    }
}
