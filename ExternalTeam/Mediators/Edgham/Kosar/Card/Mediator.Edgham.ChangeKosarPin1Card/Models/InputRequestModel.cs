using Newtonsoft.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Edgham.ChangeKosarPin1Card.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter),
            "NonEmptyNumericString=>3064;Length(16:16)=>1114")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OldPin { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NewPin { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        internal async Task Validate(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var (success, rsCode) = await requestManager.CheckTransactionIdFormat(TransactionId,
                dispatcherMessage.Client);
            
            if (!success)
                throw new MediatorException("Invalid Request!.", (int) ResultCodeType.WrongInputParam,
                    new List<ErrorItem>
                    {
                        new ErrorItem
                        {
                            Code = rsCode,
                            ParamName = KosarConst.TransactionId,
                            ParamPath = KosarConst.TransactionId
                        }
                    });
        }
    }
}