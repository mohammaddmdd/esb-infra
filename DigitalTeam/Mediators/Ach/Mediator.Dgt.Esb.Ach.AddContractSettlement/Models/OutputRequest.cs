using Mediator.Dgt.Esb.Ach.AddContractSettlement.Models.OutputRequestModels;
using Microsoft.Extensions.Logging;

namespace Mediator.Dgt.Esb.Ach.AddContractSettlement.Models
{
    public class OutputRequest
    {
        public string RequestId { get; set; }

        public OutputData Data { get; set; }

        public OperationType OperationType { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string reqId, ILogger logger)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Data = OutputData.Create(inputRequest, logger),
                OperationType = OperationType.Insert,
                RequestId = reqId
            };
        }
    }
}