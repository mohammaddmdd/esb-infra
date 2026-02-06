using System.Linq;
using System.Collections.Generic;
using Mediator.Post.GetAddessByPostCodeVer02.Models.SubModels;

namespace Mediator.Post.GetAddessByPostCodeVer02.Models
{
    public class OutputRequest
    {
        public int ClientBatchID { get; set; }

        public List<OutputRequestPostCode> PostCodes { get; set; }

        public string Signature { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest()
            {
                ClientBatchID = inputRequest.ClientBatchID,
                PostCodes = inputRequest.PostCodes == null || !inputRequest.PostCodes.Any() ? null : inputRequest.PostCodes.Select(OutputRequestPostCode.Set).ToList(),
                Signature = string.Empty
            };
        }
    }
}
