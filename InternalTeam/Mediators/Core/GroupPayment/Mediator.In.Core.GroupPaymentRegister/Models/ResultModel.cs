using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.GroupPaymentRegister.Models
{
    public interface IResponseBody { }

    public class ResultModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
      
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static async Task<string> Create(IRequestManager requestManager, int RsCode, List<ErrorItem> fileErrors = null)
        {
            var msg = await requestManager.GetResultMessageByRsCode(RsCode);
            return new ResultModel
            {
                IsSuccess = msg.RsCode == 1,
                Message = msg.FaMessage,
                RsCode = msg.RsCode,
                ErrorList = fileErrors
            }.ToJson();
        }
    }
}
