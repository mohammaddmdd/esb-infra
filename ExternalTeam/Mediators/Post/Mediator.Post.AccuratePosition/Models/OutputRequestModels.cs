using System.Linq;
using System.Collections.Generic;
using Mediator.Post.AccuratePosition.Models.SubModels;

namespace Mediator.Post.AccuratePosition.Models
{
    public class OutputRequest
    {
        public long? ClientBatchID { get; set; }
        
        public List<OutputPostCode> PostCodes { get; set; }

        public string Signature { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        { 
            if(inputRequest is null) return null;

            return new OutputRequest
            {
                ClientBatchID = inputRequest.ClientBatchID,
                PostCodes = inputRequest.PostCodes == null || !inputRequest.PostCodes.Any() ? null : inputRequest.PostCodes.Select(OutputPostCode.Set).ToList(),
                Signature = inputRequest.Signature
            };
        }
    }
}
