using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeBlock.Models.SubModels;
using Mediator.Ex.Chakad.ChequeBlock.Shares;
using System;

namespace Mediator.Ex.Chakad.ChequeBlock.Models
{
    public class OutputRequest
    {
        [JsonProperty("blockCheque")]
        public BlockChequeOutputRequest BlockCheque { get; set; }

        [JsonProperty("sign")]
        public SignOutputRequest Sign { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null)
                return null;

            return new OutputRequest
            {
                BlockCheque = BlockChequeOutputRequest.Create(inputRequest.BlockCheque),
                Sign = SignOutputRequest.Create(inputRequest.Sign)
            };
        }

    }
}