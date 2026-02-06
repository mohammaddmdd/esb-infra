using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models
{
    public class OutputRequest
    {
        [JsonProperty("transfer")]
        public TransferOutputRequest Transfer { get; set; }        

        internal static OutputRequest Create(InputRequest inputRequest, List<ReceiverOutputRequest> receivers, List<ChequeSignerOutputRequest> signers)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                Transfer = TransferOutputRequest.Create(inputRequest.Transfer, receivers, signers),
            };
        }
    }
}
