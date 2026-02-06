using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Linq;

namespace Mediator.Pichak.CashingInquiry
{
    public class PichakResponse
    {
        [JsonProperty("resultCashing")]
        public bool ResultCashing { get; set; }
        [JsonProperty("conflictList")]
        public List<Conflict> ConflictList { get; set; }

        internal async Task<string> CreateResponseAsync(IRequestManager requestManager, Message message, string traceId)
        {
            return new
            {
                message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ErrorList = (object)null,
                ResultData = new
                {
                    ResultCashing,
                    RequestTraceId = traceId,
                    ConflictList = (ConflictList == null || !ConflictList.Any()) ? null : await Task.WhenAll(ConflictList.Select(c => c.MapToEsbAsync(requestManager)))
                }
            }.ToJson();
        }
    }

    public class Conflict
    {
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        internal async Task<Conflict> MapToEsbAsync(IRequestManager requestManager)
        {
            var message = await requestManager.GetThirdPartyResultMessages("Pichak", ErrorCode);
            return new Conflict
            {
                ErrorCode = message.RsCode.ToString(),
                ErrorMessage = message.FaMessage
            };
        }
    }
}
